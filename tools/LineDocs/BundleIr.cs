namespace LineDocs;

internal static class BundleIr
{
    public static (Dictionary<string, object?> Spec, Dictionary<string, object?> Legacy, Dictionary<string, object?> Design)
        BuildIrFromBundle(Dictionary<string, object?> bundle)
    {
        var meta = new Dictionary<string, object?>();
        foreach (var key in BundleSchema.MetaKeys)
        {
            if (bundle.TryGetValue(key, out var v) && v is not null) meta[key] = v;
        }
        if (bundle.TryGetValue("openQuestions", out var oq) && oq is not null)
            meta["openQuestions"] = oq;

        var (designSpec, gen) = BundleSchema.PartitionSpecSection(
            YamlMap.AsDict(bundle.GetValueOrDefault("spec")),
            YamlMap.AsDict(bundle.GetValueOrDefault("gen")));
        var spec = BundleSchema.MergeIrSpec(meta, designSpec, gen);

        var id = bundle.GetValueOrDefault("id");
        var legacy = new Dictionary<string, object?> { ["id"] = id };
        foreach (var (k, v) in YamlMap.AsDict(bundle.GetValueOrDefault("legacy")) ?? new())
            legacy[k] = v;
        var design = new Dictionary<string, object?> { ["id"] = id };
        foreach (var (k, v) in YamlMap.AsDict(bundle.GetValueOrDefault("design")) ?? new())
            design[k] = v;

        return (spec, legacy, design);
    }

    public static void SplitBundleFile(string bundlePath)
    {
        var absolute = Path.GetFullPath(bundlePath);
        var irDir = Path.Combine(Path.GetDirectoryName(absolute)!, "ir");
        var bundle = YamlMap.Load(absolute);
        if (!bundle.ContainsKey("id"))
            throw new InvalidOperationException($"Bundle missing id: {bundlePath}");

        var (spec, legacy, design) = BuildIrFromBundle(bundle);
        var header = $"# Generated from {Path.GetFileName(absolute)} — ./scripts/spec-split\n";
        Directory.CreateDirectory(irDir);
        YamlMap.Save(Path.Combine(irDir, "spec.yaml"), spec, header);
        YamlMap.Save(Path.Combine(irDir, "legacy.yaml"), legacy, header);
        YamlMap.Save(Path.Combine(irDir, "design.yaml"), design, header);
    }

    public static (bool Ok, List<string> Mismatches) CheckSplitBundle(string bundlePath)
    {
        var absolute = Path.GetFullPath(bundlePath);
        var irDir = Path.Combine(Path.GetDirectoryName(absolute)!, "ir");
        var expected = BuildIrFromBundle(YamlMap.Load(absolute));
        var mismatches = new List<string>();
        foreach (var (name, exp) in new[] { ("spec", expected.Spec), ("legacy", expected.Legacy), ("design", expected.Design) })
        {
            var path = Path.Combine(irDir, $"{name}.yaml");
            if (!File.Exists(path))
            {
                mismatches.Add($"{name}.yaml missing");
                continue;
            }
            var act = YamlMap.Load(path);
            if (SerializeComparable(exp) != SerializeComparable(act))
                mismatches.Add($"{name}.yaml out of sync with bundle");
        }
        return (mismatches.Count == 0, mismatches);
    }

    public static void MergeBundleFile(string bundlePath)
    {
        var absolute = Path.GetFullPath(bundlePath);
        var irDir = Path.Combine(Path.GetDirectoryName(absolute)!, "ir");
        var bundle = YamlMap.Load(absolute);
        var specIr = YamlMap.Load(Path.Combine(irDir, "spec.yaml"));
        var legacyIr = YamlMap.Load(Path.Combine(irDir, "legacy.yaml"));
        var designIr = YamlMap.Load(Path.Combine(irDir, "design.yaml"));
        var (meta, designSpec, gen) = BundleSchema.PartitionIrSpec(specIr);

        foreach (var key in BundleSchema.MetaKeys)
        {
            if (meta.TryGetValue(key, out var v) && v is not null) bundle[key] = v;
        }
        if (meta.TryGetValue("openQuestions", out var oq) && oq is not null)
            bundle["openQuestions"] = oq;

        bundle["spec"] = designSpec;
        if (BundleSchema.HasGenContent(gen)) bundle["gen"] = gen;
        else bundle.Remove("gen");

        var legacy = YamlMap.CloneDict(legacyIr);
        legacy.Remove("id");
        bundle["legacy"] = legacy;
        var design = YamlMap.CloneDict(designIr);
        design.Remove("id");
        bundle["design"] = design;

        YamlMap.Save(absolute, bundle);
    }

    private static string SerializeComparable(Dictionary<string, object?> data)
    {
        var tmp = Path.GetTempFileName();
        YamlMap.Save(tmp, data);
        var text = File.ReadAllText(tmp).Trim();
        File.Delete(tmp);
        return text;
    }
}
