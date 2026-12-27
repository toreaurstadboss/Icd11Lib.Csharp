namespace Icd11.Csharp.Api.Icd11.Models.Icd11
{

    public class SearchResultItem
    {

        public string? Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? LongDescription { get; set; }

        public string? FullySpecifiedName { get; set; }

        public List<string> IndexTerms { get; set; } = new List<string>();

        public string? Url { get; set; }

        public string? Chapter { get; set; }

        public string? ChapterTitle { get; set; }

        public string? CodingNote { get; set; }

        public List<string> Inclusions { get; set; } = new List<string>();

        public List<string> Exclusions { get; set; } = new List<string>();

        public bool HasMaternalChapterLink { get; set; }

        public bool HasPerinatalChapterLink { get; set; }

        public bool HasOptionalPostCoordination { get; set; }

        public bool HasMandatoryPostCoordination { get; set; }

        public string? ClassKind { get; set; }

        public double Score { get; set; }

    }

}
