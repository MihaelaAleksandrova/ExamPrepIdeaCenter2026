using System.Text.Json.Serialization;

namespace IdeaCenterExamPrep2026.DTOs
{
    internal class IdeaDTO
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

    }
}
