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

    [Fact]
    public void Workforce_ir_has_clients_line_check_in()
    {
        var specPath = Path.Combine(RepoRoot(), "docs/features/yaml/factory/workforce/ir/spec.yaml");
        Assert.True(File.Exists(specPath), $"missing {specPath}");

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
