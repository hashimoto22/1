using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class CustomerAddDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? CompanyName { get; set; }
        public string? Salutation { get; set; }
        public string? Phone { get; set; }
        public string? AltPhone { get; set; }
        public string? Email { get; set; }
        public string? IsActive { get; set; } // "1" or "0" (or true/false)
        public BillAddressDto? BillAddress { get; set; }
        public string? TermsFullName { get; set; }
        public string? ParentFullName { get; set; }
        public string? JobStatus { get; set; }
        public string? JobStartDate { get; set; }
        public string? JobProjectedEndDate { get; set; }
        public string? JobEndDate { get; set; }
        public string? JobDesc { get; set; }
        public string? AccountNumber { get; set; }
        public decimal? CreditLimit { get; set; }
    }

    public class BillAddressDto
    {
        public string? Addr1 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
    }

    public class CustomerModDto
    {
        [Required]
        public string ListID { get; set; } = string.Empty;
        [Required]
        public string EditSequence { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? CompanyName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? IsActive { get; set; }
    }
}


