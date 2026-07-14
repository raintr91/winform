namespace LineGen;

internal static class YamlMap
{
    private static readonly YamlDotNet.Serialization.IDeserializer Deserializer =
        new YamlDotNet.Serialization.DeserializerBuilder().Build();

    public static Dictionary<string, object?> Load(string path)
    {
        var data = Deserializer.Deserialize<Dictionary<string, object?>>(File.ReadAllText(path))
            ?? throw new InvalidOperationException($"Invalid YAML: {path}");
        return NormalizeDict(data);
    }

    public static Dictionary<string, object?> NormalizeDict(Dictionary<string, object?> source)
    {
        var result = new Dictionary<string, object?>();
        foreach (var (key, value) in source)
            result[key] = NormalizeValue(value);
        return result;
    }

    private static object? NormalizeValue(object? value) => value switch
    {
        Dictionary<string, object?> dict => NormalizeDict(dict),
        Dictionary<object, object?> dict => NormalizeDict(dict.ToDictionary(kv => kv.Key.ToString()!, kv => kv.Value)),
        IDictionary<object, object> dict => NormalizeDict(dict.ToDictionary(kv => kv.Key.ToString()!, kv => kv.Value)),
        IList<object?> list => list.Select(NormalizeValue).ToList(),
        IEnumerable<object> list => list.Select(NormalizeValue).ToList(),
        _ => value,
    };

    public static Dictionary<string, object?>? AsDict(object? value)
        => value switch
        {
            Dictionary<string, object?> d => d,
            Dictionary<object, object?> d => NormalizeDict(d.ToDictionary(kv => kv.Key.ToString()!, kv => kv.Value)),
            IDictionary<object, object> d => NormalizeDict(d.ToDictionary(kv => kv.Key.ToString()!, kv => kv.Value)),
            _ => null,
        };

    public static List<object?>? AsList(object? value) => value switch
    {
        List<object?> list => list,
        IList<object?> list => list.ToList(),
        IEnumerable<object> list => list.Cast<object?>().ToList(),
        _ => null,
    };

    public static string GetString(Dictionary<string, object?> dict, string key, string fallback = "")
        => dict.TryGetValue(key, out var v) && v is string s ? s : fallback;

    public static Dictionary<string, object?> GetDict(Dictionary<string, object?> dict, string key)
        => AsDict(dict.GetValueOrDefault(key)) ?? new Dictionary<string, object?>();
}
