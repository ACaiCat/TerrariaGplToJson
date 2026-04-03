using System.Reflection;
using System.Text.Json;
using TerrariaGplToJson;

// ReSharper disable SimilarAnonymousTypeNearby

var tileNameMap = typeof(Terraria.ID.TileID)
    .GetFields(BindingFlags.Static | BindingFlags.Public)
    .Where(f => f.FieldType == typeof(ushort))
    .Select(f => new { f.Name, Value = (ushort)f.GetValue(0)! })
    .ToList();

var paintNameMap = typeof(Terraria.ID.PaintID)
    .GetFields(BindingFlags.Static | BindingFlags.Public)
    .Where(f => f.FieldType == typeof(byte))
    .Select(f => new { Name = f.Name.Replace("Paint", ""), Value = (byte)f.GetValue(0)! })
    .ToList();

var lines = File.ReadAllLines("origin.gpl")
    .Skip(4);

var tileColors = lines.Select(Parse).ToList();


#pragma warning disable CA1869
var json = JsonSerializer.Serialize(tileColors, new JsonSerializerOptions
#pragma warning restore CA1869
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
});

File.WriteAllText("tile_colors.json", json);

return 0;

TileColor Parse(string line)
{
    var parts = line.Split('\t');

    var color = new Color(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));

    var tile = parts[3].Split(' ');

    var typeName = tile[0];

    var paintName = "";
    if (tile.Length > 1)
    {
        paintName = tile[1]
            .Replace("(", "")
            .Replace(")", "");
    }

    Console.WriteLine($"{typeName} {paintName}");
    var type = int.Parse(tileNameMap.First(t => t.Name == typeName).Value.ToString());
    var paint = 0;

    if (!string.IsNullOrEmpty(paintName))
    {
        paint = paintNameMap.First(p => p.Name == paintName).Value;
    }

    return new TileColor(type, paint, color);
}