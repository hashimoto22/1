using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class PriceLevelPerItemDto
    {
        /// <summary>Item reference ListID</summary>
        public string? ItemRefListID { get; set; }
        
        /// <summary>Item reference FullName</summary>
        public string? ItemRefFullName { get; set; }
        
        /// <summary>Custom price for this item</summary>
        public decimal? CustomPrice { get; set; }
        
        /// <summary>Custom price percentage (e.g., 10.00 for 10% discount)</summary>
        public decimal? CustomPricePercent { get; set; }
    }

    public class PriceLevelAddDto
    {
        /// <summary>Price level name</summary>
        [Required]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>"true" or "false"</summary>
        public string? IsActive { get; set; }
        
        /// <summary>Optional item-specific price modifications</summary>
        public List<PriceLevelPerItemDto>? PriceLevelPerItem { get; set; }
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
    }
}
