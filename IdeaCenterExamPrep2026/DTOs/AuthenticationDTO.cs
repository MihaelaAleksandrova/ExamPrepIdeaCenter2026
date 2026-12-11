using System.Text.Json.Serialization;

namespace IdeaCenterExamPrep2026.DTOs
{
    internal class AuthenticationDTO
    {
        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
    }
}
