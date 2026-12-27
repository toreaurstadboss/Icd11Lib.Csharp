namespace Icd11.Csharp.BlazorWasm.Client.Icd11.Models
{

    public class HierarchicalSearchResultItem
    {

        /// <summary>
        /// LinearizationEntityName Id
        /// </summary>
        public string? Id { get; set; }

        public string? Code { get; set; }

        public string? CodeRange { get; set; }

        public string? Title { get; set; }

        public string? Kind { get; set; }

        public string? ReferenceId { get; set; }

        public string? BrowserUrl { get; set; }

        public string? FoundationReference { get; set; }

        public string? LinearizationReference { get; set; }

        public bool HasChildren { get; set; }

        public HierarchicalSearchResultItem()
        {
            Children = new List<HierarchicalSearchResultItem>();
        }

        /// <summary>
        /// Hierarchical list of Children
        /// </summary>
        public List<HierarchicalSearchResultItem> Children { get; set; }

    }
}
