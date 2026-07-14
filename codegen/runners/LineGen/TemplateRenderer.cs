using Scriban;
using Scriban.Runtime;

namespace LineGen;

internal static class TemplateRenderer
{
    public static string Render(string templateName, object model, string? extraKey = null, object? extraValue = null)
    {
        var baseDir = Path.Combine(AppContext.BaseDirectory, "Templates");
        var path = Path.Combine(baseDir, templateName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Template missing: {templateName}", path);

        var template = Template.Parse(File.ReadAllText(path), path);
        if (template.HasErrors)
            throw new InvalidOperationException(string.Join("; ", template.Messages));

        var scriptObject = new ScriptObject();
        scriptObject.Import(model, renamer: member => member.Name);
        if (extraKey is not null)
            scriptObject[extraKey] = extraValue;

        var context = new TemplateContext();
        context.PushGlobal(scriptObject);
        return template.Render(context).TrimEnd() + Environment.NewLine;
    }
}
