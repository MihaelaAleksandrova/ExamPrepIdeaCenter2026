using System.Text.Json.Serialization;

namespace IdeaCenterExamPrep2026.DTOs
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("ideaId")]
        public string? IdeaId { get; set; }
    }
}
