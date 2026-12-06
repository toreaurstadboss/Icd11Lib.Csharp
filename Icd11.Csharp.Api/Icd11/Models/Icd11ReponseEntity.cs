namespace Icd11.Csharp.Api.Icd11.Models;

public class Icd11ReponseEntity
{
    public List<DestinationEntity> destinationEntities { get; set; }
    public bool error { get; set; }
    public string errorMessage { get; set; }
    public bool resultChopped { get; set; }
    public bool wordSuggestionsChopped { get; set; }
    public int guessType { get; set; }
    public Guid uniqueSearchId { get; set; }
    public List<Word> words { get; set; }
}

