using System.Text.Json;
using DotLiquid;

Template.NamingConvention = new DotLiquid.NamingConventions.CSharpNamingConvention();

string inputPath = args.Length > 0 ? args[0] : "input.json";
if (!File.Exists(inputPath))
{
    if (inputPath == "input.json" && File.Exists("input.sjosn"))
    {
        inputPath = "input.sjosn";
    }
    else if (inputPath == "input.sjosn" && File.Exists("input.json"))
    {
        inputPath = "input.json";
    }
    else
    {
        Console.Error.WriteLine($"Input file not found: {inputPath}");
        return;
    }
}

string templatePath = args.Length > 1 ? args[1] : "DateFilterTest.liquid";

if (!File.Exists(templatePath))
{
    Console.Error.WriteLine($"Liquid template file not found: {templatePath}");
    return;
}

string inputJson = File.ReadAllText(inputPath);
string templateText = File.ReadAllText(templatePath);

using JsonDocument document = JsonDocument.Parse(inputJson);
Hash model = new Hash();
model["content"] = ConvertJsonElement(document.RootElement);

Template template = Template.Parse(templateText);
string output = template.Render(new RenderParameters(System.Globalization.CultureInfo.InvariantCulture)
{
    LocalVariables = model
});

Console.WriteLine(output);
File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "output.json"), output);

static object? ConvertJsonElement(JsonElement element)
{
    return element.ValueKind switch
    {
        JsonValueKind.Object => ConvertObject(element),
        JsonValueKind.Array => ConvertArray(element),
        JsonValueKind.String => element.GetString(),
        JsonValueKind.Number when element.TryGetInt64(out long longValue) => longValue,
        JsonValueKind.Number => element.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        _ => null
    };
}

static Hash ConvertObject(JsonElement element)
{
    Hash hash = new Hash();
    foreach (var property in element.EnumerateObject())
    {
        hash[property.Name] = ConvertJsonElement(property.Value);
    }

    return hash;
}

static List<object?> ConvertArray(JsonElement element)
{
    List<object?> list = new();
    foreach (var item in element.EnumerateArray())
    {
        list.Add(ConvertJsonElement(item));
    }

    return list;
}
