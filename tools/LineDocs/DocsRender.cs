namespace LineDocs;

internal static class DocsRender
{
    public static int Render(string repoRoot, string yamlRoot, string mdRoot)
    {
        var docsDir = Path.GetFullPath(Path.Combine(repoRoot, "docs"));
        var yRoot = Path.GetFullPath(yamlRoot);
        var mRoot = Path.GetFullPath(mdRoot);
        var bundles = Directory.Exists(yRoot)
            ? Directory.GetFiles(yRoot, "*.bundle.yaml", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles(yRoot, "*.bundle.yml", SearchOption.AllDirectories))
                .OrderBy(p => p, StringComparer.Ordinal)
                .ToList()
            : [];

        var links = new List<string>();
        var testcaseCount = 0;

        foreach (var bundleFile in bundles)
        {
            testcaseCount += RenderBundle(bundleFile, docsDir, yRoot, mRoot, out var title, out var mdRel);
            links.Add($"- [{title}](../{mdRel})");
        }

        var indexDir = Path.Combine(docsDir, "common-ui");
        Directory.CreateDirectory(indexDir);
        var indexBody = "# Tài liệu tính năng đã render\n\n"
            + (links.Count > 0 ? string.Join("\n", links) : "_None_")
            + "\n";
        File.WriteAllText(Path.Combine(indexDir, "generated.md"), indexBody);

        Console.WriteLine($"docs:render: {bundles.Count} bundle(s) → {testcaseCount} testcase(s)");
        return 0;
    }

    private static int RenderBundle(string bundleFile, string docsDir, string yamlRoot, string mdRoot, out string title, out string mdRel)
    {
        var bundle = YamlMap.Load(bundleFile);
        title = bundle.GetValueOrDefault("title")?.ToString()
            ?? Path.GetFileName(bundleFile).Replace(".bundle.yaml", "").Replace(".bundle.yml", "");
        var slug = Path.GetFileName(bundleFile).Replace(".bundle.yaml", "").Replace(".bundle.yml", "");
        var rel = Path.GetRelativePath(yamlRoot, bundleFile);
        var mdPath = Path.Combine(mdRoot, Path.GetDirectoryName(rel) ?? "", $"{slug}.md");
        mdRel = Path.GetRelativePath(docsDir, mdPath).Replace('\\', '/');

        var featureDir = Path.GetDirectoryName(bundleFile)!;
        var testcases = ListTestcases(featureDir, slug);
        var mdTestDir = Path.Combine(Path.GetDirectoryName(mdPath)!, "testcases");
        Directory.CreateDirectory(mdTestDir);

        var tcLinks = new List<string>();
        foreach (var tcFile in testcases)
        {
            var tc = YamlMap.Load(tcFile);
            var tcTitle = tc.GetValueOrDefault("title")?.ToString() ?? Path.GetFileNameWithoutExtension(tcFile);
            var tcMdName = Path.GetFileNameWithoutExtension(tcFile)
                .Replace(".test", "")
                .Replace(".api-test", "") + ".md";
            // keep stem clean
            tcMdName = Path.GetFileName(tcFile);
            foreach (var s in new[] { ".test.yaml", ".test.yml", ".yaml", ".yml" })
            {
                if (tcMdName.EndsWith(s)) { tcMdName = tcMdName[..^s.Length] + ".md"; break; }
            }
            File.WriteAllText(Path.Combine(mdTestDir, tcMdName), RenderTestcaseMd(tc, title));
            tcLinks.Add($"[{tcTitle}](./testcases/{tcMdName})");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(mdPath)!);
        File.WriteAllText(mdPath, RenderBundleMd(bundle, title, tcLinks));
        return testcases.Count;
    }

    private static List<string> ListTestcases(string featureDir, string slug)
    {
        var files = new List<string>();
        foreach (var name in new[] { $"{slug}.test.yaml", $"{slug}.test.yml" })
        {
            var p = Path.Combine(featureDir, name);
            if (File.Exists(p)) files.Add(p);
        }
        var tcDir = Path.Combine(featureDir, "testcases");
        if (Directory.Exists(tcDir))
        {
            files.AddRange(Directory.GetFiles(tcDir, "*.yaml"));
            files.AddRange(Directory.GetFiles(tcDir, "*.yml"));
        }
        return files.Distinct().OrderBy(f => f).ToList();
    }

    private static string RenderBundleMd(Dictionary<string, object?> bundle, string title, List<string> tcLinks)
    {
        var lines = new List<string>
        {
            $"# {title}",
            "",
            $"- **Testcase:** {(tcLinks.Count > 0 ? string.Join(" · ", tcLinks) : "_None_")}",
            "",
        };
        if (bundle.GetValueOrDefault("summary") is string summary)
            lines.AddRange([summary, ""]);

        var spec = YamlMap.AsDict(bundle.GetValueOrDefault("spec")) ?? new();
        if (YamlMap.AsDict(spec.GetValueOrDefault("api")) is { } api
            && YamlMap.AsList(api.GetValueOrDefault("endpoints")) is { Count: > 0 } endpoints)
        {
            lines.AddRange(["## api", "", "| ID | Method | Path |", "| --- | --- | --- |"]);
            foreach (var epObj in endpoints)
            {
                if (YamlMap.AsDict(epObj) is not { } ep) continue;
                lines.Add($"| {ep.GetValueOrDefault("id")} | {ep.GetValueOrDefault("method")} | {ep.GetValueOrDefault("path")} |");
            }
            lines.Add("");
        }

        if (YamlMap.AsDict(spec.GetValueOrDefault("clients")) is { } clients
            && clients.ContainsKey("line"))
        {
            lines.AddRange(["## clients.line", "", "```yaml"]);
            var tmp = Path.GetTempFileName();
            YamlMap.Save(tmp, YamlMap.AsDict(clients["line"])!);
            lines.Add(File.ReadAllText(tmp).Trim());
            File.Delete(tmp);
            lines.AddRange(["```", ""]);
        }

        if (YamlMap.AsDict(bundle.GetValueOrDefault("design")) is { Count: > 0 } design)
        {
            lines.AddRange(["## Design intent", ""]);
            if (YamlMap.AsDict(design.GetValueOrDefault("shell"))?.GetValueOrDefault("tag") is string tag)
                lines.AddRange([$"**Shell:** {tag}", ""]);
        }

        return string.Join("\n", lines).TrimEnd() + "\n";
    }

    private static string RenderTestcaseMd(Dictionary<string, object?> tc, string featureTitle)
    {
        var title = tc.GetValueOrDefault("title")?.ToString() ?? tc.GetValueOrDefault("id")?.ToString() ?? "testcase";
        return $"# {title}\n\nFeature: {featureTitle}\n\n## Assertions\n\n```yaml\n{Dump(tc.GetValueOrDefault("assertions"))}\n```\n";
    }

    private static string Dump(object? value)
    {
        if (value is null) return "{}";
        if (value is Dictionary<string, object?> d)
        {
            var tmp = Path.GetTempFileName();
            YamlMap.Save(tmp, d);
            var text = File.ReadAllText(tmp).Trim();
            File.Delete(tmp);
            return text;
        }
        return value.ToString() ?? "{}";
    }
}
