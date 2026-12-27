using System.Text.Json.Serialization;

namespace Icd11.Csharp.BlazorWasm.Client.Icd11.Models
{

    /// <summary>
    /// This POCO reflects the C# class 'SearchResultItem' in the API. Note the casing of Json props (camelCase)
    /// </summary>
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

        [JsonPropertyName("hasPerinatalChapterLink")]
        public bool HasPerinatalChapterLink { get; set; }

        [JsonPropertyName("score")]
        public double Score { get; set; }

        [JsonPropertyName("indexTerms")]
        public List<string> IndexTerms { get; set; } = new List<string>();

        [JsonPropertyName("exclusions")]
        public List<string> Exclusions { get; set; } = new List<string>();

        [JsonPropertyName("inclusions")]
        public List<string> Inclusions { get; set; } = new List<string>();

        [JsonPropertyName("fullySpecifiedName")]
        public string? FullySpecifiedName { get; set; }

        [JsonPropertyName("hasOptionalPostCoordination")]
        public bool HasOptionalPostCoordination { get; set; }

        [JsonPropertyName("hasMandatoryPostCoordination")]
        public bool HasMandatoryPostCoordination { get; set; }

        [JsonPropertyName("classKind")]
        public string? ClassKind { get; set; }

        [JsonPropertyName("codingnote")]
        public string? CodingNote { get; set; }

    }

}
