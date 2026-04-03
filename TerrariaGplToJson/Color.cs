using System.Text.Json.Serialization;

namespace TerrariaGplToJson;

[Serializable]
public struct Color(int r, int g, int b)
{
    [JsonInclude]
    public int R = r;

    [JsonInclude]
    public int G = g;

    [JsonInclude]
    public int B = b;
}