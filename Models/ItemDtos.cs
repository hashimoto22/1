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

        // Accounts (FullName)
        /// <summary>Inventory only: Income account FullName</summary>
        public string? IncomeAccountFullName { get; set; }
        /// <summary>Inventory only: COGS account FullName</summary>
        public string? CogsAccountFullName { get; set; }
        /// <summary>Inventory only: Asset account FullName</summary>
        public string? AssetAccountFullName { get; set; }
        /// <summary>Service only: SalesOrPurchase.AccountRef FullName</summary>
        public string? AccountRefFullName { get; set; }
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

        // Accounts (optional on mod)
        public string? IncomeAccountFullName { get; set; }
        public string? CogsAccountFullName { get; set; }
        public string? AssetAccountFullName { get; set; }
        public string? AccountRefFullName { get; set; }
    }
}


