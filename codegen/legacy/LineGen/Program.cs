using System.Text.Json;
using LineGen;
using Scriban;
using Scriban.Runtime;

static string RepoRoot()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null)
    {
        if (File.Exists(Path.Combine(dir.FullName, "Line.sln")))
            return dir.FullName;
        dir = dir.Parent;
    }
    throw new InvalidOperationException("Line.sln not found above LineGen output");
}

static (Dictionary<string, object?> spec, string specPath, string featureDir) ReadSpec(string specArg)
{
    var specPath = Path.GetFullPath(specArg);
    var spec = YamlMap.Load(specPath);
    var clients = YamlMap.GetDict(spec, "clients");
    if (!clients.ContainsKey("line"))
        throw new ArgumentException("spec missing clients.line block");

    var featureDir = specPath.Contains($"{Path.DirectorySeparatorChar}ir{Path.DirectorySeparatorChar}")
        ? Path.GetDirectoryName(Path.GetDirectoryName(specPath))!
        : Path.GetDirectoryName(specPath)!;
    return (spec, specPath, featureDir);
}

static List<(string RelativePath, string Template)> BuildPlan(LineContext ctx)
{
    var screen = ctx.ScreenPascal;
    var basePath = $"src/Line.App/Generated/{screen}";
    return
    [
        ($"{basePath}/I{screen}Service.cs", "service_interface.cs.scriban"),
        ($"{basePath}/{screen}Service.gen.cs", "service.cs.scriban"),
        ($"{basePath}/{screen}ViewModel.gen.cs", "view_model.cs.scriban"),
        ($"tests/Line.App.Tests/Generated/{screen}ViewModelTests.gen.cs", "view_model_test.cs.scriban"),
    ];
}

static int Registry()
{
    var path = Path.Combine(RepoRoot(), "registries", "codegen.registry.json");
    Console.WriteLine(File.ReadAllText(path));
    return 0;
}

static int Run(string command, string specArg, bool force)
{
    var dryRun = command == "dry";
    var (spec, specPath, featureDir) = ReadSpec(specArg);
    var ctx = LineContext.FromSpec(spec);
    var model = ctx.ToTemplateModel();
    var written = new List<string>();

    Console.WriteLine($"line-gen: screen={ctx.ScreenPascal} profile={ctx.Profile}");
    Console.WriteLine($"  spec: {specPath}");

    foreach (var (rel, template) in BuildPlan(ctx))
    {
        var dest = Path.Combine(RepoRoot(), rel);
        if (File.Exists(dest) && !force)
        {
            Console.WriteLine($"  skip: {rel} (exists)");
            continue;
        }

        var content = TemplateRenderer.Render(template, model);
        if (dryRun)
        {
            Console.WriteLine($"  [dry]: {rel}");
        }
        else
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            File.WriteAllText(dest, content);
            Console.WriteLine($"  write: {rel}");
        }
        written.Add(rel);
    }

    var genDir = Path.Combine(featureDir, "generated");
    var manifestPath = Path.Combine(genDir, "line.manifest.json");
    var handoffPath = Path.Combine(genDir, "LINE-HANDOFF.md");

    if (!dryRun)
    {
        Directory.CreateDirectory(genDir);
        var manifest = new
        {
            generatedAt = DateTime.UtcNow.ToString("o"),
            spec = Path.GetRelativePath(RepoRoot(), specPath).Replace('\\', '/'),
            profile = ctx.Profile,
            screen = ctx.ScreenPascal,
            files = written,
        };
        File.WriteAllText(manifestPath, JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));
        var handoffModel = new ScriptObject();
        handoffModel.Import(ctx.ToTemplateModel(), renamer: m => m.Name);
        handoffModel["spec_path"] = specPath;
        handoffModel["files"] = written;
        var handoffCtx = new TemplateContext();
        handoffCtx.PushGlobal(handoffModel);
        var handoffTpl = Template.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Templates", "handoff.md.scriban")));
        File.WriteAllText(handoffPath, handoffTpl.Render(handoffCtx));
        Console.WriteLine($"  manifest: {manifestPath}");
    }

    return 0;
}

if (args.Length == 0)
{
    Console.Error.WriteLine("Usage: LineGen registry | dry --spec <path> | write --spec <path> [--force]");
    return 1;
}

var force = args.Contains("--force");
var specIdx = Array.IndexOf(args, "--spec");
var specPath = specIdx >= 0 && specIdx + 1 < args.Length ? args[specIdx + 1] : null;

return args[0] switch
{
    "registry" => Registry(),
    "dry" or "write" when specPath is not null => Run(args[0], specPath, force),
    _ => 1,
};
