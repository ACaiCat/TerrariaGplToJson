using System.Text.Json.Serialization;

namespace TerrariaGplToJson;

[Serializable]
public struct TileColor(int type, int paint, Color color)
{
    [JsonInclude]
    public int Type = type;

    [JsonInclude]
    public int Paint = paint;

    [JsonInclude]
    public Color Color = color;
}