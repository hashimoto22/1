using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class PriceLevelPerItemDto
    {
        /// <summary>Item reference ListID</summary>
        public string? ItemRefListID { get; set; }
        
        /// <summary>Item reference FullName</summary>
        public string? ItemRefFullName { get; set; }
        
        /// <summary>Custom price for this item (mutually exclusive with CustomPricePercent and AdjustPercentage)</summary>
        public decimal? CustomPrice { get; set; }
        
        /// <summary>Custom price percentage (e.g., -10.00 for 10% discount) (mutually exclusive with CustomPrice and AdjustPercentage)</summary>
        public decimal? CustomPricePercent { get; set; }
        
        /// <summary>Adjustment percentage (mutually exclusive with CustomPrice and CustomPricePercent)</summary>
        public decimal? AdjustPercentage { get; set; }
        
        /// <summary>Adjust relative to: StandardPrice, Cost, CurrentCustomPrice (required when using AdjustPercentage)</summary>
        public string? AdjustRelativeTo { get; set; }
    }

    public class PriceLevelAddDto
    {
        /// <summary>Price level name</summary>
        [Required]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>"true" or "false"</summary>
        public string? IsActive { get; set; }
        
        /// <summary>Fixed percentage pricing (mutually exclusive with PriceLevelPerItem + CurrencyRef)</summary>
        public decimal? PriceLevelFixedPercentage { get; set; } // e.g., -5.00 for 5% discount
        
        /// <summary>Item-specific price modifications (requires CurrencyRef when used)</summary>
        public List<PriceLevelPerItemDto>? PriceLevelPerItem { get; set; }
        
        /// <summary>Currency reference ListID (required when using PriceLevelPerItem)</summary>
        public string? CurrencyListID { get; set; }
        
        /// <summary>Currency reference FullName (required when using PriceLevelPerItem)</summary>
        public string? CurrencyFullName { get; set; }
    }

    public class PriceLevelModDto
    {
        /// <summary>Price level ListID</summary>
        [Required]
        public string ListID { get; set; } = string.Empty;
        
        /// <summary>Edit sequence</summary>
        [Required]
        public string EditSequence { get; set; } = string.Empty;
        
        /// <summary>Price level name</summary>
        public string? Name { get; set; }
        
        /// <summary>"true" or "false"</summary>
        public string? IsActive { get; set; }
        
        /// <summary>Fixed percentage pricing (mutually exclusive with PriceLevelPerItem + CurrencyRef)</summary>
        public decimal? PriceLevelFixedPercentage { get; set; }
        
        /// <summary>Item-specific price modifications (requires CurrencyRef when used)</summary>
        public List<PriceLevelPerItemDto>? PriceLevelPerItem { get; set; }
        
        /// <summary>Currency reference ListID (required when using PriceLevelPerItem)</summary>
        public string? CurrencyListID { get; set; }
        
        /// <summary>Currency reference FullName (required when using PriceLevelPerItem)</summary>
        public string? CurrencyFullName { get; set; }
    }
}
