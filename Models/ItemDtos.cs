using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class ItemAddDto
    {
        /// <summary>Inventory or Service</summary>
        public string ItemType { get; set; } = "Inventory";
        [Required]
        public string Name { get; set; } = string.Empty;
        /// <summary>Optional description (Inventory: SalesDesc/PurchaseDesc derived; Service: SalesOrPurchase.Desc)</summary>
        public string? Description { get; set; }
        /// <summary>"true" or "false"</summary>
        public string? IsActive { get; set; }
        /// <summary>Inventory only</summary>
        public decimal? PurchaseCost { get; set; }
        /// <summary>Inventory only</summary>
        public decimal? SalesPrice { get; set; }
        /// <summary>Inventory only</summary>
        public decimal? QuantityOnHand { get; set; }
        /// <summary>Service only (Rate)</summary>
        public decimal? Rate { get; set; }
    }

    public class ItemModDto
    {
        /// <summary>Inventory or Service</summary>
        public string ItemType { get; set; } = "Inventory";
        [Required]
        public string ListID { get; set; } = string.Empty;
        [Required]
        public string EditSequence { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? IsActive { get; set; }
        /// <summary>Inventory only</summary>
        public decimal? PurchaseCost { get; set; }
        /// <summary>Inventory only</summary>
        public decimal? SalesPrice { get; set; }
        /// <summary>Service only (Rate)</summary>
        public decimal? Rate { get; set; }
    }
}


