using System.Text.Json.Serialization;

namespace SimpsonsApp.Models;

public class CharactersResponse
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("prev")]
    public string? Prev { get; set; }

    [JsonPropertyName("pages")]
    public int Pages { get; set; }

    [JsonPropertyName("results")]
    public List<Character> Results { get; set; } = new();
}
