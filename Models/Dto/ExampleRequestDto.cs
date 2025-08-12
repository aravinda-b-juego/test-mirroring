using System.Text.Json.Serialization;

namespace API.Models.Dto
{
    public class ExampleRequestDto
    {
        [JsonPropertyName("username")]
        public required string Username { get; set; }
    }
}
