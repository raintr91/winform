using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace LineDocs;

internal static class YamlMap
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder().Build();
    private static readonly ISerializer Serializer = new SerializerBuilder()
        .ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitNull)
        .DisableAliases()
        .Build();

    public static Dictionary<string, object?> Load(string path)
    {
        var text = File.ReadAllText(path);
        var data = Deserializer.Deserialize<Dictionary<object, object?>>(text)
            ?? throw new InvalidOperationException($"Invalid YAML: {path}");
        return NormalizeDict(data.ToDictionary(kv => kv.Key.ToString()!, kv => kv.Value));
    }

    public static void Save(string path, Dictionary<string, object?> data, string? header = null)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var body = Serializer.Serialize(data);
        File.WriteAllText(path, header is null ? body : header + body);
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
        IDictionary<object, object> dict => NormalizeDict(dict.ToDictionary(kv => kv.Key.ToString()!, kv => (object?)kv.Value)),
        IList<object?> list => list.Select(NormalizeValue).ToList(),
        IEnumerable<object> list when value is not string => list.Select(NormalizeValue).Cast<object?>().ToList(),
        _ => value,
    };

    public static Dictionary<string, object?>? AsDict(object? value) => value switch
    {
        Dictionary<string, object?> d => d,
        Dictionary<object, object?> d => NormalizeDict(d.ToDictionary(kv => kv.Key.ToString()!, kv => kv.Value)),
        IDictionary<object, object> d => NormalizeDict(d.ToDictionary(kv => kv.Key.ToString()!, kv => (object?)kv.Value)),
        _ => null,
    };

    public static List<object?>? AsList(object? value) => value switch
    {
        List<object?> list => list,
        IList<object?> list => list.ToList(),
        IEnumerable<object> list when value is not string => list.Cast<object?>().ToList(),
        _ => null,
    };

    public static Dictionary<string, object?> CloneDict(Dictionary<string, object?> source)
        => NormalizeDict(source.ToDictionary(kv => kv.Key, kv => kv.Value));
}
