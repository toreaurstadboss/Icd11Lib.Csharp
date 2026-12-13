using System.Text.Json.Serialization;

namespace Icd11.Csharp.Api.Icd11.Models;

public class Word
{
    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("dontChangeResult")]
    public bool DontChangeResult { get; set; }
}

