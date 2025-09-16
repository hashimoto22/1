using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace MyWebApp.Models
{
    /// <summary>
    /// One invoice line to be added to an invoice
    /// </summary>
    public class InvoiceLineDto
    {
        /// <summary>Item reference ListID</summary>
        [Required]
        public string ItemListID { get; set; } = string.Empty;

        /// <summary>Optional description for the line</summary>
        public string? Desc { get; set; }

        /// <summary>Quantity for this line</summary>
        [Range(0, double.MaxValue)]
        public decimal? Quantity { get; set; }

        /// <summary>Rate/price per unit</summary>
        [Range(0, double.MaxValue)]
        public decimal? Rate { get; set; }

        /// <summary>Total amount for this line (alternative to Quantity/Rate)</summary>
        [Range(0, double.MaxValue)]
        public decimal? Amount { get; set; }
    }

    /// <summary>
    /// Payload to create a new invoice
    /// </summary>
    public class InvoiceAddDto
    {
        /// <summary>Customer reference ListID</summary>
        [Required]
        public string CustomerListID { get; set; } = string.Empty;

        /// <summary>Alternatively, set the Customer FullName instead of ListID</summary>
        public string? CustomerFullName { get; set; }

        /// <summary>Optional transaction date (yyyy-MM-dd)</summary>
        public string? TxnDate { get; set; }

        /// <summary>Optional reference/number</summary>
        public string? RefNumber { get; set; }

        /// <summary>Optional purchase order number</summary>
        public string? PONumber { get; set; }

        /// <summary>Optional memo</summary>
        public string? Memo { get; set; }

        /// <summary>Optional terms reference ListID</summary>
        public string? TermsListID { get; set; }


        /// <summary>Mark invoice to be printed</summary>
        public bool? IsToBePrinted { get; set; }

        /// <summary>Mark invoice to be emailed</summary>
        public bool? IsToBeEmailed { get; set; }

        /// <summary>Invoice lines</summary>
        [MinLength(1)]
        public List<InvoiceLineDto>? Line { get; set; }
    }

   
    /// <summary>
    /// Payload to modify an existing invoice
    /// </summary>
    public class InvoiceModDto
    {
        /// <summary>Invoice TxnID (required)</summary>
        [Required]
        public string TxnID { get; set; } = string.Empty;

        /// <summary>EditSequence from the latest read (required)</summary>
        [Required]
        public string EditSequence { get; set; } = string.Empty;

        /// <summary>Optional transaction date (yyyy-MM-dd)</summary>
        public string? TxnDate { get; set; }

        /// <summary>Optional reference/number</summary>
        public string? RefNumber { get; set; }

        /// <summary>Optional purchase order number</summary>
        public string? PONumber { get; set; }

        /// <summary>Optional memo</summary>
        public string? Memo { get; set; }
    }
}



