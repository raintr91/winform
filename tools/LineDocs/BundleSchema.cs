namespace LineDocs;

internal static class BundleSchema
{
    public static readonly string[] MetaKeys =
        ["id", "title", "status", "owner", "summary", "specOrigin", "grillStatus"];

    public static readonly string[] GenTopKeys = ["codegen", "tags"];
    public static readonly string[] GenUiKeys = ["filters", "columns", "composition", "testIds"];

    public static (Dictionary<string, object?> DesignSpec, Dictionary<string, object?> Gen)
        PartitionSpecSection(Dictionary<string, object?>? specSection, Dictionary<string, object?>? bundleGen)
    {
        var designSpec = YamlMap.CloneDict(specSection ?? new());
        var gen = YamlMap.CloneDict(bundleGen ?? new());

        foreach (var key in GenTopKeys)
        {
            if (designSpec.TryGetValue(key, out var v) && v is not null && !gen.ContainsKey(key))
                gen[key] = v;
            designSpec.Remove(key);
        }

        if (YamlMap.AsDict(designSpec.GetValueOrDefault("ui")) is { } ui)
        {
            var genUi = YamlMap.AsDict(gen.GetValueOrDefault("ui")) ?? new Dictionary<string, object?>();
            var uiCopy = YamlMap.CloneDict(ui);
            foreach (var key in GenUiKeys)
            {
                if (uiCopy.TryGetValue(key, out var uv) && uv is not null && !genUi.ContainsKey(key))
                    genUi[key] = uv;
                uiCopy.Remove(key);
            }
            designSpec["ui"] = uiCopy;
            if (genUi.Count > 0) gen["ui"] = genUi;
        }

        return (designSpec, PruneGen(gen));
    }

    public static Dictionary<string, object?> MergeIrSpec(
        Dictionary<string, object?> meta,
        Dictionary<string, object?>? designSpec,
        Dictionary<string, object?>? gen)
    {
        var ir = new Dictionary<string, object?>();
        foreach (var (k, v) in meta) ir[k] = v;
        foreach (var (k, v) in designSpec ?? new()) ir[k] = v;
        gen ??= new();
        foreach (var key in GenTopKeys)
        {
            if (gen.TryGetValue(key, out var v) && v is not null) ir[key] = v;
        }
        if (YamlMap.AsDict(gen.GetValueOrDefault("ui")) is { } genUi)
        {
            var irUi = YamlMap.AsDict(ir.GetValueOrDefault("ui")) ?? new Dictionary<string, object?>();
            foreach (var key in GenUiKeys)
            {
                if (genUi.TryGetValue(key, out var v) && v is not null) irUi[key] = v;
            }
            if (irUi.Count > 0) ir["ui"] = irUi;
        }
        return ir;
    }

    public static (Dictionary<string, object?> Meta, Dictionary<string, object?> DesignSpec, Dictionary<string, object?> Gen)
        PartitionIrSpec(Dictionary<string, object?>? irSpec)
    {
        irSpec ??= new();
        var meta = new Dictionary<string, object?>();
        foreach (var key in MetaKeys)
        {
            if (irSpec.TryGetValue(key, out var v) && v is not null) meta[key] = v;
        }
        if (irSpec.TryGetValue("openQuestions", out var oq) && oq is not null)
            meta["openQuestions"] = oq;

        var body = YamlMap.CloneDict(irSpec);
        foreach (var key in MetaKeys.Append("openQuestions")) body.Remove(key);
        var (designSpec, gen) = PartitionSpecSection(body, new());
        return (meta, designSpec, gen);
    }

    public static bool HasGenContent(Dictionary<string, object?>? gen)
    {
        gen ??= new();
        if (GenTopKeys.Any(k => gen.TryGetValue(k, out var v) && v is not null)) return true;
        if (YamlMap.AsDict(gen.GetValueOrDefault("ui")) is { } ui
            && GenUiKeys.Any(k => ui.TryGetValue(k, out var v) && v is not null))
            return true;
        return false;
    }

    private static Dictionary<string, object?> PruneGen(Dictionary<string, object?> gen)
    {
        if (YamlMap.AsDict(gen.GetValueOrDefault("ui")) is { Count: 0 })
            gen.Remove("ui");
        return gen.Count == 0 ? new() : gen;
    }
}
