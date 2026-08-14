using System.Text.Json.Serialization;

namespace RAGUtils.Models;

internal class RawChunk
{
    [JsonPropertyName("section")]
    public string Section { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}
