using System.Text.Json.Serialization;

namespace Icd11.Csharp.Api.Icd11.Models;

public class Icd11ReponseEntity
{
    [JsonPropertyName("destinationEntities")]
    public List<DestinationEntity>? DestinationEntities { get; set; }

    [JsonPropertyName("error")]
    public bool Error { get; set; }

    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; set; }

    [JsonPropertyName("resultChopped")]
    public bool ResultChopped { get; set; }

    [JsonPropertyName("wordSuggestionsChopped")]
    public bool WordSuggestionsChopped { get; set; }

    [JsonPropertyName("guessType")]
    public int GuessType { get; set; }

    [JsonPropertyName("uniqueSearchId")]
    public Guid UniqueSearchId { get; set; }

    [JsonPropertyName("words")]
    public List<Word>? Words { get; set; }
}

