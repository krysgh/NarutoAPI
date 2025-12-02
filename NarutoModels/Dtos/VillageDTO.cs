using System.Text.Json.Serialization;

namespace NarutoAPI.Models.Dtos
{
    public class VillageDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; init; }

        [JsonPropertyName("name")]
        public string Name { get; init; }

        [JsonPropertyName("characters")]
        public List<int> Characters { get; init; }
    }
}
