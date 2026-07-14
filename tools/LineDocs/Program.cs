using LineDocs;

static string RepoRoot()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null)
    {
        if (File.Exists(Path.Combine(dir.FullName, "Line.sln")))
            return dir.FullName;
        dir = dir.Parent;
    }
    throw new InvalidOperationException("Line.sln not found");
}

static int Split(string[] paths, bool check)
{
    var failed = 0;
    foreach (var p in paths)
    {
        try
        {
            if (check)
            {
                var (ok, mismatches) = BundleIr.CheckSplitBundle(p);
                if (!ok)
                {
                    failed++;
                    foreach (var m in mismatches) Console.Error.WriteLine($"  - {m}");
                }
                else Console.WriteLine($"spec:split:check OK {p}");
            }
            else
            {
                BundleIr.SplitBundleFile(p);
                Console.WriteLine($"spec:split: {p} → ir/");
            }
        }
        catch (Exception ex)
        {
            failed++;
            Console.Error.WriteLine($"spec:split: FAIL {p}: {ex.Message}");
        }
    }
    return failed == 0 ? 0 : 1;
}

static int SplitAll(string root, bool check)
{
    if (!Directory.Exists(root))
    {
        Console.Error.WriteLine($"No root: {root}");
        return 1;
    }
    var bundles = Directory.GetFiles(root, "*.bundle.yaml", SearchOption.AllDirectories);
    if (bundles.Length == 0)
    {
        Console.Error.WriteLine($"No bundles under {root}");
        return 1;
    }
    return Split(bundles, check);
}

static int Merge(string[] paths)
{
    var failed = 0;
    foreach (var p in paths)
    {
        try
        {
            BundleIr.MergeBundleFile(p);
            Console.WriteLine($"spec:merge: {p}");
        }
        catch (Exception ex)
        {
            failed++;
            Console.Error.WriteLine($"spec:merge: FAIL {p}: {ex.Message}");
        }
    }
    return failed == 0 ? 0 : 1;
}

if (args.Length == 0)
{
    Console.Error.WriteLine("Usage: LineDocs split|split-all|merge|render [...]");
    return 1;
}

var root = RepoRoot();
var check = args.Contains("--check");
var positional = args.Skip(1).Where(a => !a.StartsWith('-')).ToArray();

return args[0] switch
{
    "split" => Split(positional, check),
    "split-all" => SplitAll(
        Flag(args, "--root") ?? Path.Combine(root, "docs", "features", "yaml"),
        check),
    "merge" => Merge(positional),
    "render" => DocsRender.Render(
        root,
        Flag(args, "--yaml-root") ?? Path.Combine(root, "docs", "features", "yaml"),
        Flag(args, "--md-root") ?? Path.Combine(root, "docs", "features", "md")),
    _ => 1,
};

static string? Flag(string[] args, string name)
{
    var i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
}
