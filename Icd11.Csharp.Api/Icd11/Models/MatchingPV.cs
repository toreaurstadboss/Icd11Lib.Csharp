namespace Icd11.Csharp.Api.Icd11.Models;

public class MatchingPV
{
    public string propertyId { get; set; }
    public string label { get; set; }
    public double? score { get; set; }
    public bool important { get; set; }
    public string foundationUri { get; set; }
    public int propertyValueType { get; set; }
}

