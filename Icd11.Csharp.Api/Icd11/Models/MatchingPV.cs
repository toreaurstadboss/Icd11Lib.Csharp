using System.Text.Json.Serialization;

namespace Icd11.Csharp.Api.Icd11.Models;

public class MatchingPV
{
    [JsonPropertyName("propertyId")]
    public string? PropertyId { get; set; }

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("score")]
    public double? Score { get; set; }

    [JsonPropertyName("important")]
    public bool Important { get; set; }

    [JsonPropertyName("foundationUri")]
    public string? FoundationUri { get; set; }

    [JsonPropertyName("propertyValueType")]
    public int PropertyValueType { get; set; }
}

