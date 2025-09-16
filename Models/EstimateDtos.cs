using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace MyWebApp.Models
{
    public class EstimateLineDto
    {
        [Required]
        public string ItemListID { get; set; } = string.Empty;
        public string? Desc { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Rate { get; set; }
    }

    public class EstimateAddDto
    {
        [Required]
        public string CustomerListID { get; set; } = string.Empty;
        public string? TxnDate { get; set; }
        public string? RefNumber { get; set; }
        public string? PONumber { get; set; }
        public string? Memo { get; set; }
        public string? TermsListID { get; set; }
        public List<EstimateLineDto>? Line { get; set; }
    }

    public class EstimateModDto
    {
        [Required]
        public string TxnID { get; set; } = string.Empty;
        [Required]
        public string EditSequence { get; set; } = string.Empty;
        public string? TxnDate { get; set; }
        public string? RefNumber { get; set; }
        public string? PONumber { get; set; }
        public string? Memo { get; set; }
    }
}


