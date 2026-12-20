using System.Text.Json.Serialization;

namespace Icd11.Csharp.BlazorWasm.Client
{
    public class SearchResult
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("longdescription")]
        public string? LongDescription { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("chapter")]
        public string? Chapter { get; set; }

        [JsonPropertyName("chaptertitle")]
        public string? ChapterTitle { get; set; }

        [JsonPropertyName("hasMaternalChapterLink")]
        public bool HasMaternalChapterLink { get; set; }

        [JsonPropertyName("score")]
        public double Score { get; set; }

    }

}
