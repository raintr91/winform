using YamlDotNet.Serialization;
using Xunit;

namespace Line.App.Tests.Spec;

public class WorkforceLineSpecTests
{
    private static string RepoRoot()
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

    private static string? ResolveWorkforceSpec()
    {
        var relative = Path.Combine("docs", "features", "yaml", "factory", "workforce", "ir", "spec.yaml");
        var candidates = new List<string>
        {
            Path.Combine(RepoRoot(), relative),
        };

        foreach (var envName in new[] { "CODEGENKIT_DOCS_ROOT", "DOCS_HUB_ROOT" })
        {
            var docsRoot = Environment.GetEnvironmentVariable(envName);
            if (!string.IsNullOrWhiteSpace(docsRoot))
            {
                candidates.Add(Path.Combine(docsRoot, relative));
                candidates.Add(Path.Combine(docsRoot, "product", relative));
            }
        }

        // Common sibling checkout layout: ~/workspace/base-docs next to ~/workspace/line
        candidates.Add(Path.GetFullPath(Path.Combine(RepoRoot(), "..", "base-docs", relative)));

        return candidates.FirstOrDefault(File.Exists);
    }

    [Fact]
    public void Workforce_ir_has_clients_line_check_in()
    {
        var specPath = ResolveWorkforceSpec();
        if (specPath is null)
        {
            // IR lives on the docs hub, not in the product checkout after codegen move.
            return;
        }

        var data = new DeserializerBuilder().Build()
            .Deserialize<Dictionary<object, object?>>(File.ReadAllText(specPath))!;
        var clients = (Dictionary<object, object?>)data["clients"]!;
        var line = (Dictionary<object, object?>)clients["line"]!;
        var screens = (List<object>)line["screens"]!;
        var first = (Dictionary<object, object?>)screens[0]!;
        Assert.Equal("check-in", first["id"]?.ToString());

        var api = (Dictionary<object, object?>)line["api"]!;
        var endpoints = (Dictionary<object, object?>)api["endpoints"]!;
        var checkIn = (Dictionary<object, object?>)endpoints["checkIn"]!;
        Assert.Equal("/workforce/check-in", checkIn["path"]?.ToString());
    }
}
