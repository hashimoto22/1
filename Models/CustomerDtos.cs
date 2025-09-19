using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class CustomerAddDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? IsActive { get; set; } // "true" or "false"
        
        // Class and Parent references
        public string? ClassListID { get; set; }
        public string? ClassFullName { get; set; }
        public string? ParentListID { get; set; }
        public string? ParentFullName { get; set; }
        
        // Company and personal info
        public string? CompanyName { get; set; }
        public string? Salutation { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Suffix { get; set; }
        public string? JobTitle { get; set; }
        
        // Addresses
        public CustomerAddressDto? BillAddress { get; set; }
        public CustomerAddressDto? ShipAddress { get; set; }
        public List<ShipToAddressDto>? ShipToAddress { get; set; }
        
        // Contact info
        public string? PrintAs { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? Pager { get; set; }
        public string? AltPhone { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
        public string? Cc { get; set; }
        public string? Contact { get; set; }
        public string? AltContact { get; set; }
        public List<AdditionalContactDto>? AdditionalContactRef { get; set; }
        public List<ContactDto>? Contacts { get; set; }
        
        // References
        public string? CustomerTypeListID { get; set; }
        public string? CustomerTypeFullName { get; set; }
        public string? TermsListID { get; set; }
        public string? TermsFullName { get; set; }
        public string? SalesRepListID { get; set; }
        public string? SalesRepFullName { get; set; }
        public string? PriceLevelListID { get; set; }
        public string? PriceLevelFullName { get; set; }
        
        // Financial info
        public decimal? OpenBalance { get; set; }
        public string? OpenBalanceDate { get; set; }
        public string? SalesTaxCodeListID { get; set; }
        public string? SalesTaxCodeFullName { get; set; }
        public string? ItemSalesTaxListID { get; set; }
        public string? ItemSalesTaxFullName { get; set; }
        public string? SalesTaxCountry { get; set; } // Australia, Canada, UK, US
        public string? ResaleNumber { get; set; }
        public string? AccountNumber { get; set; }
        public decimal? CreditLimit { get; set; }
        
        // Payment info
        public string? PreferredPaymentMethodListID { get; set; }
        public string? PreferredPaymentMethodFullName { get; set; }
        public CreditCardInfoDto? CreditCardInfo { get; set; }
        
        // Job info
        public string? JobStatus { get; set; } // Awarded, Closed, InProgress, None, NotAwarded, Pending
        public string? JobStartDate { get; set; }
        public string? JobProjectedEndDate { get; set; }
        public string? JobEndDate { get; set; }
        public string? JobDesc { get; set; }
        public string? JobTypeListID { get; set; }
        public string? JobTypeFullName { get; set; }
        
        // Notes
        public string? Notes { get; set; }
        public List<AdditionalNoteDto>? AdditionalNotes { get; set; }
        
        // Delivery
        public string? IsStatementWithParent { get; set; }
        public string? DeliveryMethod { get; set; } // Email, Fax, Print
        public string? PreferredDeliveryMethod { get; set; } // None, Email, Fax
        
        // Additional
        public string? ExternalGUID { get; set; }
        public string? TaxRegistrationNumber { get; set; }
        public string? CurrencyListID { get; set; }
        public string? CurrencyFullName { get; set; }
    }

    public class CustomerAddressDto
    {
        public string? Addr1 { get; set; }
        public string? Addr2 { get; set; }
        public string? Addr3 { get; set; }
        public string? Addr4 { get; set; }
        public string? Addr5 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? Note { get; set; }
    }

    public class ShipToAddressDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Addr1 { get; set; }
        public string? Addr2 { get; set; }
        public string? Addr3 { get; set; }
        public string? Addr4 { get; set; }
        public string? Addr5 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? Note { get; set; }
        public string? DefaultShipTo { get; set; } // "true" or "false"
    }

    public class AdditionalContactDto
    {
        public string ContactName { get; set; } = string.Empty;
        public string ContactValue { get; set; } = string.Empty;
    }

    public class ContactDto
    {
        public string? Salutation { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? JobTitle { get; set; }
        public List<AdditionalContactDto>? AdditionalContactRef { get; set; }
    }

    public class CreditCardInfoDto
    {
        public string? CreditCardNumber { get; set; }
        public int? ExpirationMonth { get; set; }
        public int? ExpirationYear { get; set; }
        public string? NameOnCard { get; set; }
        public string? CreditCardAddress { get; set; }
        public string? CreditCardPostalCode { get; set; }
    }

    public class AdditionalNoteDto
    {
        public string Note { get; set; } = string.Empty;
    }

    public class CustomerModDto
    {
        [Required]
        public string ListID { get; set; } = string.Empty;
        [Required]
        public string EditSequence { get; set; } = string.Empty;
        
        // Basic info
        public string? Name { get; set; }
        public string? IsActive { get; set; } // "true" or "false"
        
        // Class and Parent references
        public string? ClassListID { get; set; }
        public string? ClassFullName { get; set; }
        public string? ParentListID { get; set; }
        public string? ParentFullName { get; set; }
        
        // Company and personal info
        public string? CompanyName { get; set; }
        public string? Salutation { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Suffix { get; set; }
        public string? JobTitle { get; set; }
        
        // Addresses
        public CustomerAddressDto? BillAddress { get; set; }
        public CustomerAddressDto? ShipAddress { get; set; }
        public List<ShipToAddressDto>? ShipToAddress { get; set; }
        
        // Contact info
        public string? PrintAs { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? Pager { get; set; }
        public string? AltPhone { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
        public string? Cc { get; set; }
        public string? Contact { get; set; }
        public string? AltContact { get; set; }
        public List<AdditionalContactDto>? AdditionalContactRef { get; set; }
        public List<ContactModDto>? ContactsMod { get; set; }
        
        // References
        public string? CustomerTypeListID { get; set; }
        public string? CustomerTypeFullName { get; set; }
        public string? TermsListID { get; set; }
        public string? TermsFullName { get; set; }
        public string? SalesRepListID { get; set; }
        public string? SalesRepFullName { get; set; }
        public string? PriceLevelListID { get; set; }
        public string? PriceLevelFullName { get; set; }
        
        // Financial info
        public string? SalesTaxCodeListID { get; set; }
        public string? SalesTaxCodeFullName { get; set; }
        public string? ItemSalesTaxListID { get; set; }
        public string? ItemSalesTaxFullName { get; set; }
        public string? SalesTaxCountry { get; set; } // Australia, Canada, UK, US
        public string? ResaleNumber { get; set; }
        public string? AccountNumber { get; set; }
        public decimal? CreditLimit { get; set; }
        
        // Payment info
        public string? PreferredPaymentMethodListID { get; set; }
        public string? PreferredPaymentMethodFullName { get; set; }
        public CreditCardInfoDto? CreditCardInfo { get; set; }
        
        // Job info
        public string? JobStatus { get; set; } // Awarded, Closed, InProgress, None, NotAwarded, Pending
        public string? JobStartDate { get; set; }
        public string? JobProjectedEndDate { get; set; }
        public string? JobEndDate { get; set; }
        public string? JobDesc { get; set; }
        public string? JobTypeListID { get; set; }
        public string? JobTypeFullName { get; set; }
        
        // Notes
        public string? Notes { get; set; }
        public List<AdditionalNoteModDto>? AdditionalNotesMod { get; set; }
        
        // Delivery
        public string? IsStatementWithParent { get; set; }
        public string? DeliveryMethod { get; set; } // Email, Fax, Print
        public string? PreferredDeliveryMethod { get; set; } // None, Email, Fax
        
        // Additional
        public string? TaxRegistrationNumber { get; set; }
        public string? CurrencyListID { get; set; }
        public string? CurrencyFullName { get; set; }
    }

    public class ContactModDto
    {
        [Required]
        public string ListID { get; set; } = string.Empty;
        [Required]
        public string EditSequence { get; set; } = string.Empty;
        public string? Salutation { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? JobTitle { get; set; }
        public List<AdditionalContactDto>? AdditionalContactRef { get; set; }
    }

    public class AdditionalNoteModDto
    {
        [Required]
        public int NoteID { get; set; }
        [Required]
        public string Note { get; set; } = string.Empty;
    }
}


