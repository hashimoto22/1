using Swashbuckle.AspNetCore.Filters;
using MyWebApp.Models;

namespace MyWebApp.Swagger.Examples
{
    public class CustomerAddDtoExample : IExamplesProvider<CustomerAddDto>
    {
        public CustomerAddDto GetExamples() => new CustomerAddDto
        {
            // Basic info
            Name = "Acme Corporation",
            IsActive = "true",
            
            // Class and Parent references
            ClassFullName = "Corporate",
            ParentFullName = "Parent Holdings Inc.",
            
            // Company and personal info
            CompanyName = "Acme Corporation",
            Salutation = "Mr.",
            FirstName = "John",
            MiddleName = "A",
            LastName = "Doe",
            Suffix = "Jr.",
            JobTitle = "Chief Executive Officer",
            
            // Addresses
            BillAddress = new CustomerAddressDto
            {
                Addr1 = "123 Main Street",
                Addr2 = "Suite 100",
                Addr3 = "Floor 2",
                City = "Anytown",
                State = "CA",
                PostalCode = "12345",
                Country = "United States",
                Note = "Main office location"
            },
            ShipAddress = new CustomerAddressDto
            {
                Addr1 = "456 Shipping Lane",
                City = "Anytown",
                State = "CA",
                PostalCode = "12345",
                Country = "United States"
            },
            ShipToAddress = new List<ShipToAddressDto>
            {
                new ShipToAddressDto
                {
                    Name = "Warehouse Location",
                    Addr1 = "789 Warehouse Blvd",
                    City = "Anytown",
                    State = "CA",
                    PostalCode = "12345",
                    DefaultShipTo = "true"
                },
                new ShipToAddressDto
                {
                    Name = "Secondary Location",
                    Addr1 = "321 Secondary St",
                    City = "Othertown",
                    State = "CA",
                    PostalCode = "54321"
                }
            },
            
            // Contact info
            PrintAs = "Acme Corporation - John Doe",
            Phone = "555-123-4567",
            Mobile = "555-987-6543",
            Pager = "555-111-2222",
            AltPhone = "555-333-4444",
            Fax = "555-555-6666",
            Email = "john.doe@acme.com",
            Cc = "billing@acme.com",
            Contact = "John Doe",
            AltContact = "Jane Smith",
            AdditionalContactRef = new List<AdditionalContactDto>
            {
                new AdditionalContactDto { ContactName = "Emergency Contact", ContactValue = "555-999-8888" },
                new AdditionalContactDto { ContactName = "Billing Contact", ContactValue = "billing@acme.com" }
            },
            Contacts = new List<ContactDto>
            {
                new ContactDto
                {
                    Salutation = "Ms.",
                    FirstName = "Jane",
                    LastName = "Smith",
                    JobTitle = "Accounts Manager",
                    AdditionalContactRef = new List<AdditionalContactDto>
                    {
                        new AdditionalContactDto { ContactName = "Direct Line", ContactValue = "555-777-8888" }
                    }
                }
            },
            
            // References
            CustomerTypeFullName = "Corporate",
            TermsFullName = "Net 30",
            SalesRepFullName = "Sales Rep 1",
            PriceLevelFullName = "Wholesale",
            
            // Financial info
            OpenBalance = 5000.00m,
            OpenBalanceDate = "2023-01-01",
            SalesTaxCodeFullName = "Tax",
            ItemSalesTaxFullName = "Sales Tax Item",
            SalesTaxCountry = "US",
            ResaleNumber = "RES123456789",
            AccountNumber = "ACC-001",
            CreditLimit = 100000.00m,
            
            // Payment info
            PreferredPaymentMethodFullName = "Check",
            CreditCardInfo = new CreditCardInfoDto
            {
                CreditCardNumber = "4111111111111111",
                ExpirationMonth = 12,
                ExpirationYear = 2025,
                NameOnCard = "John Doe",
                CreditCardAddress = "123 Main Street",
                CreditCardPostalCode = "12345"
            },
            
            // Job info
            JobStatus = "InProgress",
            JobStartDate = "2023-01-01",
            JobProjectedEndDate = "2023-12-31",
            JobEndDate = "2023-12-31",
            JobDesc = "Software Development Project - Phase 1",
            JobTypeFullName = "Software Development",
            
            // Notes
            Notes = "Important client with long-term contract",
            AdditionalNotes = new List<AdditionalNoteDto>
            {
                new AdditionalNoteDto { Note = "Client prefers email communication" },
                new AdditionalNoteDto { Note = "Quarterly review scheduled" }
            },
            
            // Delivery
            IsStatementWithParent = "false",
            DeliveryMethod = "Email",
            PreferredDeliveryMethod = "Email",
            
            // Additional
            ExternalGUID = "12345678-1234-1234-1234-123456789012",
            TaxRegistrationNumber = "TAX123456789",
            CurrencyFullName = "US Dollar"
        };
    }

    public class CustomerModDtoExample : IExamplesProvider<CustomerModDto>
    {
        public CustomerModDto GetExamples() => new CustomerModDto
        {
            // Required fields
            ListID = "80000001-123456789",
            EditSequence = "1698765432",
            
            // Basic info
            Name = "Acme Corporation (Updated)",
            IsActive = "true",
            
            // Class and Parent references
            ClassFullName = "Enterprise",
            ParentFullName = "Parent Holdings Inc.",
            
            // Company and personal info
            CompanyName = "Acme Corporation Inc.",
            Salutation = "Dr.",
            FirstName = "John",
            MiddleName = "A",
            LastName = "Doe",
            Suffix = "Sr.",
            JobTitle = "Chief Technology Officer",
            
            // Addresses
            BillAddress = new CustomerAddressDto
            {
                Addr1 = "456 Updated Street",
                Addr2 = "Suite 200",
                Addr3 = "Floor 3",
                City = "Updated City",
                State = "NY",
                PostalCode = "54321",
                Country = "United States",
                Note = "Updated main office location"
            },
            ShipAddress = new CustomerAddressDto
            {
                Addr1 = "789 New Shipping Lane",
                City = "Updated City",
                State = "NY",
                PostalCode = "54321",
                Country = "United States"
            },
            ShipToAddress = new List<ShipToAddressDto>
            {
                new ShipToAddressDto
                {
                    Name = "Updated Warehouse",
                    Addr1 = "321 New Warehouse Blvd",
                    City = "Updated City",
                    State = "NY",
                    PostalCode = "54321",
                    DefaultShipTo = "true"
                }
            },
            
            // Contact info
            PrintAs = "Acme Corporation Inc. - Dr. John Doe",
            Phone = "555-999-8888",
            Mobile = "555-777-6666",
            Pager = "555-111-0000",
            AltPhone = "555-444-3333",
            Fax = "555-222-1111",
            Email = "john.doe@acme-inc.com",
            Cc = "billing@acme-inc.com",
            Contact = "Dr. John Doe",
            AltContact = "Jane Smith",
            AdditionalContactRef = new List<AdditionalContactDto>
            {
                new AdditionalContactDto { ContactName = "Updated Emergency", ContactValue = "555-000-9999" },
                new AdditionalContactDto { ContactName = "Updated Billing", ContactValue = "billing@acme-inc.com" }
            },
            ContactsMod = new List<ContactModDto>
            {
                new ContactModDto
                {
                    ListID = "80000005-123456789",
                    EditSequence = "1698765433",
                    Salutation = "Ms.",
                    FirstName = "Jane",
                    LastName = "Smith",
                    JobTitle = "Senior Accounts Manager",
                    AdditionalContactRef = new List<AdditionalContactDto>
                    {
                        new AdditionalContactDto { ContactName = "Updated Direct Line", ContactValue = "555-888-7777" }
                    }
                }
            },
            
            // References
            CustomerTypeFullName = "Enterprise",
            TermsFullName = "Net 60",
            SalesRepFullName = "Sales Rep 2",
            PriceLevelFullName = "Enterprise",
            
            // Financial info
            SalesTaxCodeFullName = "Tax Exempt",
            ItemSalesTaxFullName = "Tax Exempt Item",
            SalesTaxCountry = "US",
            ResaleNumber = "RES987654321",
            AccountNumber = "ACC-002",
            CreditLimit = 250000.00m,
            
            // Payment info
            PreferredPaymentMethodFullName = "Wire Transfer",
            CreditCardInfo = new CreditCardInfoDto
            {
                CreditCardNumber = "5555555555554444",
                ExpirationMonth = 6,
                ExpirationYear = 2026,
                NameOnCard = "Dr. John Doe",
                CreditCardAddress = "456 Updated Street",
                CreditCardPostalCode = "54321"
            },
            
            // Job info
            JobStatus = "Awarded",
            JobStartDate = "2023-06-01",
            JobProjectedEndDate = "2024-06-01",
            JobEndDate = "2024-06-01",
            JobDesc = "Enterprise Software Development Project - Phase 2",
            JobTypeFullName = "Enterprise Development",
            
            // Notes
            Notes = "Updated important client with extended contract",
            AdditionalNotesMod = new List<AdditionalNoteModDto>
            {
                new AdditionalNoteModDto { NoteID = 1, Note = "Client prefers phone communication" },
                new AdditionalNoteModDto { NoteID = 2, Note = "Monthly review scheduled" }
            },
            
            // Delivery
            IsStatementWithParent = "true",
            DeliveryMethod = "Fax",
            PreferredDeliveryMethod = "Fax",
            
            // Additional
            TaxRegistrationNumber = "TAX987654321",
            CurrencyFullName = "US Dollar"
        };
    }

    public class CustomerGetResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                CustomerQueryRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    retCount = "2",
                    iteratorRemainingCount = "0",
                    iteratorID = "{24f8a76a-8856-4766-997e-07997291ae22}",
                    CustomerRet = new object[]
                    {
                        new
                        {
                            ListID = "80000001-123456789",
                            TimeCreated = "2023-01-01T10:00:00+09:00",
                            TimeModified = "2023-01-01T10:00:00+09:00",
                            EditSequence = "1698765432",
                            Name = "Acme Corporation",
                            FullName = "Acme Corporation",
                            IsActive = "true",
                            Sublevel = "0",
                            ClassRef = new { ListID = "80000003-123456789", FullName = "Corporate" },
                            ParentRef = new { ListID = "80000004-123456789", FullName = "Parent Holdings Inc." },
                            CompanyName = "Acme Corporation",
                            Salutation = "Mr.",
                            FirstName = "John",
                            MiddleName = "A",
                            LastName = "Doe",
                            Suffix = "Jr.",
                            JobTitle = "Chief Executive Officer",
                            BillAddress = new
                            {
                                Addr1 = "123 Main Street",
                                Addr2 = "Suite 100",
                                Addr3 = "Floor 2",
                                City = "Anytown",
                                State = "CA",
                                PostalCode = "12345",
                                Country = "United States",
                                Note = "Main office location"
                            },
                            BillAddressBlock = new
                            {
                                Addr1 = "123 Main Street",
                                Addr2 = "Suite 100, Floor 2",
                                Addr3 = "Anytown, CA 12345"
                            },
                            ShipAddress = new
                            {
                                Addr1 = "456 Shipping Lane",
                                City = "Anytown",
                                State = "CA",
                                PostalCode = "12345",
                                Country = "United States"
                            },
                            ShipAddressBlock = new
                            {
                                Addr1 = "456 Shipping Lane",
                                Addr2 = "Anytown, CA 12345"
                            },
                            ShipToAddress = new object[]
                            {
                                new
                                {
                                    Name = "Warehouse Location",
                                    Addr1 = "789 Warehouse Blvd",
                                    City = "Anytown",
                                    State = "CA",
                                    PostalCode = "12345",
                                    DefaultShipTo = "true"
                                }
                            },
                            PrintAs = "Acme Corporation - John Doe",
                            Phone = "555-123-4567",
                            Mobile = "555-987-6543",
                            Pager = "555-111-2222",
                            AltPhone = "555-333-4444",
                            Fax = "555-555-6666",
                            Email = "john.doe@acme.com",
                            Cc = "billing@acme.com",
                            Contact = "John Doe",
                            AltContact = "Jane Smith",
                            AdditionalContactRef = new object[]
                            {
                                new { ContactName = "Emergency Contact", ContactValue = "555-999-8888" },
                                new { ContactName = "Billing Contact", ContactValue = "billing@acme.com" }
                            },
                            ContactsRet = new object[]
                            {
                                new
                                {
                                    ListID = "80000005-123456789",
                                    TimeCreated = "2023-01-01T10:00:00+09:00",
                                    TimeModified = "2023-01-01T10:00:00+09:00",
                                    EditSequence = "1698765433",
                                    Contact = "Jane Smith",
                                    Salutation = "Ms.",
                                    FirstName = "Jane",
                                    LastName = "Smith",
                                    JobTitle = "Accounts Manager",
                                    AdditionalContactRef = new object[]
                                    {
                                        new { ContactName = "Direct Line", ContactValue = "555-777-8888" }
                                    }
                                }
                            },
                            CustomerTypeRef = new { ListID = "80000006-123456789", FullName = "Corporate" },
                            TermsRef = new { ListID = "80000007-123456789", FullName = "Net 30" },
                            SalesRepRef = new { ListID = "80000008-123456789", FullName = "Sales Rep 1" },
                            Balance = "5000.00",
                            TotalBalance = "5000.00",
                            SalesTaxCodeRef = new { ListID = "80000009-123456789", FullName = "Tax" },
                            ItemSalesTaxRef = new { ListID = "80000010-123456789", FullName = "Sales Tax Item" },
                            SalesTaxCountry = "US",
                            ResaleNumber = "RES123456789",
                            AccountNumber = "ACC-001",
                            CreditLimit = "100000.00",
                            PreferredPaymentMethodRef = new { ListID = "80000011-123456789", FullName = "Check" },
                            CreditCardInfo = new
                            {
                                CreditCardNumber = "4111111111111111",
                                ExpirationMonth = "12",
                                ExpirationYear = "2025",
                                NameOnCard = "John Doe",
                                CreditCardAddress = "123 Main Street",
                                CreditCardPostalCode = "12345"
                            },
                            JobStatus = "InProgress",
                            JobStartDate = "2023-01-01",
                            JobProjectedEndDate = "2023-12-31",
                            JobEndDate = "2023-12-31",
                            JobDesc = "Software Development Project - Phase 1",
                            JobTypeRef = new { ListID = "80000012-123456789", FullName = "Software Development" },
                            Notes = "Important client with long-term contract",
                            AdditionalNotesRet = new object[]
                            {
                                new
                                {
                                    NoteID = "1",
                                    Date = "2023-01-01",
                                    Note = "Client prefers email communication"
                                },
                                new
                                {
                                    NoteID = "2",
                                    Date = "2023-01-15",
                                    Note = "Quarterly review scheduled"
                                }
                            },
                            IsStatementWithParent = "false",
                            DeliveryMethod = "Email",
                            PreferredDeliveryMethod = "Email",
                            PriceLevelRef = new { ListID = "80000013-123456789", FullName = "Wholesale" },
                            ExternalGUID = "12345678-1234-1234-1234-123456789012",
                            TaxRegistrationNumber = "TAX123456789",
                            CurrencyRef = new { ListID = "80000014-123456789", FullName = "US Dollar" },
                            DataExtRet = new object[]
                            {
                                new
                                {
                                    OwnerID = "0",
                                    DataExtName = "CustomField1",
                                    DataExtType = "STR255TYPE",
                                    DataExtValue = "Custom Value"
                                },
                                new
                                {
                                    OwnerID = "0",
                                    DataExtName = "CustomField2",
                                    DataExtType = "AMTTYPE",
                                    DataExtValue = "1000.00"
                                }
                            }
                        },
                        new
                        {
                            ListID = "80000002-123456789",
                            TimeCreated = "2023-01-02T10:00:00+09:00",
                            TimeModified = "2023-01-02T10:00:00+09:00",
                            EditSequence = "1698765434",
                            Name = "Beta Industries",
                            FullName = "Beta Industries",
                            IsActive = "true",
                            Sublevel = "0",
                            CompanyName = "Beta Industries Inc.",
                            Salutation = "Dr.",
                            FirstName = "Sarah",
                            LastName = "Johnson",
                            JobTitle = "Chief Technology Officer",
                            BillAddress = new
                            {
                                Addr1 = "789 Business Ave",
                                City = "Tech City",
                                State = "NY",
                                PostalCode = "54321",
                                Country = "United States"
                            },
                            Phone = "555-222-3333",
                            Email = "sarah.johnson@betaindustries.com",
                            CustomerTypeRef = new { ListID = "80000015-123456789", FullName = "Enterprise" },
                            TermsRef = new { ListID = "80000016-123456789", FullName = "Net 60" },
                            Balance = "2500.00",
                            TotalBalance = "2500.00",
                            CreditLimit = "50000.00",
                            JobStatus = "Awarded",
                            JobStartDate = "2023-02-01",
                            JobProjectedEndDate = "2023-08-01",
                            JobDesc = "Enterprise Software Integration",
                            Notes = "High-priority enterprise client",
                            PriceLevelRef = new { ListID = "80000017-123456789", FullName = "Enterprise" }
                        }
                    }
                }
            }
        };
    }

    public class CustomerAddResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                CustomerAddRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    CustomerRet = new
                    {
                        ListID = "80000002-123456789",
                        TimeCreated = "2023-01-01T10:00:00+09:00",
                        TimeModified = "2023-01-01T10:00:00+09:00",
                        EditSequence = "1698765433",
                        Name = "Acme Corporation",
                        FullName = "Acme Corporation",
                        IsActive = "true",
                        Sublevel = "0",
                        ClassRef = new { ListID = "80000003-123456789", FullName = "Corporate" },
                        ParentRef = new { ListID = "80000004-123456789", FullName = "Parent Holdings Inc." },
                        CompanyName = "Acme Corporation",
                        Salutation = "Mr.",
                        FirstName = "John",
                        MiddleName = "A",
                        LastName = "Doe",
                        Suffix = "Jr.",
                        JobTitle = "Chief Executive Officer",
                        BillAddress = new
                        {
                            Addr1 = "123 Main Street",
                            Addr2 = "Suite 100",
                            Addr3 = "Floor 2",
                            City = "Anytown",
                            State = "CA",
                            PostalCode = "12345",
                            Country = "United States",
                            Note = "Main office location"
                        },
                        ShipAddress = new
                        {
                            Addr1 = "456 Shipping Lane",
                            City = "Anytown",
                            State = "CA",
                            PostalCode = "12345",
                            Country = "United States"
                        },
                        ShipToAddress = new object[]
                        {
                            new
                            {
                                Name = "Warehouse Location",
                                Addr1 = "789 Warehouse Blvd",
                                City = "Anytown",
                                State = "CA",
                                PostalCode = "12345",
                                DefaultShipTo = "true"
                            }
                        },
                        PrintAs = "Acme Corporation - John Doe",
                        Phone = "555-123-4567",
                        Mobile = "555-987-6543",
                        AltPhone = "555-333-4444",
                        Fax = "555-555-6666",
                        Email = "john.doe@acme.com",
                        Cc = "billing@acme.com",
                        Contact = "John Doe",
                        AltContact = "Jane Smith",
                        CustomerTypeRef = new { ListID = "80000006-123456789", FullName = "Corporate" },
                        TermsRef = new { ListID = "80000007-123456789", FullName = "Net 30" },
                        SalesRepRef = new { ListID = "80000008-123456789", FullName = "Sales Rep 1" },
                        Balance = "5000.00",
                        TotalBalance = "5000.00",
                        SalesTaxCodeRef = new { ListID = "80000009-123456789", FullName = "Tax" },
                        ItemSalesTaxRef = new { ListID = "80000010-123456789", FullName = "Sales Tax Item" },
                        SalesTaxCountry = "US",
                        ResaleNumber = "RES123456789",
                        AccountNumber = "ACC-001",
                        CreditLimit = "100000.00",
                        PreferredPaymentMethodRef = new { ListID = "80000011-123456789", FullName = "Check" },
                        CreditCardInfo = new
                        {
                            CreditCardNumber = "4111111111111111",
                            ExpirationMonth = "12",
                            ExpirationYear = "2025",
                            NameOnCard = "John Doe",
                            CreditCardAddress = "123 Main Street",
                            CreditCardPostalCode = "12345"
                        },
                        JobStatus = "InProgress",
                        JobStartDate = "2023-01-01",
                        JobProjectedEndDate = "2023-12-31",
                        JobEndDate = "2023-12-31",
                        JobDesc = "Software Development Project - Phase 1",
                        JobTypeRef = new { ListID = "80000012-123456789", FullName = "Software Development" },
                        Notes = "Important client with long-term contract",
                        IsStatementWithParent = "false",
                        DeliveryMethod = "Email",
                        PreferredDeliveryMethod = "Email",
                        PriceLevelRef = new { ListID = "80000013-123456789", FullName = "Wholesale" },
                        ExternalGUID = "12345678-1234-1234-1234-123456789012",
                        TaxRegistrationNumber = "TAX123456789",
                        CurrencyRef = new { ListID = "80000014-123456789", FullName = "US Dollar" }
                    }
                }
            }
        };
    }

    public class CustomerModResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                CustomerModRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    CustomerRet = new
                    {
                        ListID = "80000001-123456789",
                        TimeCreated = "2023-01-01T10:00:00+09:00",
                        TimeModified = "2023-01-01T11:00:00+09:00",
                        EditSequence = "1698765434",
                        Name = "Acme Corporation (Updated)",
                        FullName = "Acme Corporation (Updated)",
                        IsActive = "true",
                        Sublevel = "0",
                        ClassRef = new { ListID = "80000016-123456789", FullName = "Enterprise" },
                        ParentRef = new { ListID = "80000004-123456789", FullName = "Parent Holdings Inc." },
                        CompanyName = "Acme Corporation Inc.",
                        Salutation = "Dr.",
                        FirstName = "John",
                        MiddleName = "A",
                        LastName = "Doe",
                        Suffix = "Sr.",
                        JobTitle = "Chief Technology Officer",
                        BillAddress = new
                        {
                            Addr1 = "456 Updated Street",
                            Addr2 = "Suite 200",
                            Addr3 = "Floor 3",
                            City = "Updated City",
                            State = "NY",
                            PostalCode = "54321",
                            Country = "United States",
                            Note = "Updated main office location"
                        },
                        BillAddressBlock = new
                        {
                            Addr1 = "456 Updated Street",
                            Addr2 = "Suite 200, Floor 3",
                            Addr3 = "Updated City, NY 54321"
                        },
                        ShipAddress = new
                        {
                            Addr1 = "789 New Shipping Lane",
                            City = "Updated City",
                            State = "NY",
                            PostalCode = "54321",
                            Country = "United States"
                        },
                        ShipAddressBlock = new
                        {
                            Addr1 = "789 New Shipping Lane",
                            Addr2 = "Updated City, NY 54321"
                        },
                        ShipToAddress = new object[]
                        {
                            new
                            {
                                Name = "Updated Warehouse",
                                Addr1 = "321 New Warehouse Blvd",
                                City = "Updated City",
                                State = "NY",
                                PostalCode = "54321",
                                DefaultShipTo = "true"
                            }
                        },
                        PrintAs = "Acme Corporation Inc. - Dr. John Doe",
                        Phone = "555-999-8888",
                        Mobile = "555-777-6666",
                        Pager = "555-111-0000",
                        AltPhone = "555-444-3333",
                        Fax = "555-222-1111",
                        Email = "john.doe@acme-inc.com",
                        Cc = "billing@acme-inc.com",
                        Contact = "Dr. John Doe",
                        AltContact = "Jane Smith",
                        AdditionalContactRef = new object[]
                        {
                            new { ContactName = "Updated Emergency", ContactValue = "555-000-9999" },
                            new { ContactName = "Updated Billing", ContactValue = "billing@acme-inc.com" }
                        },
                        ContactsRet = new object[]
                        {
                            new
                            {
                                ListID = "80000005-123456789",
                                TimeCreated = "2023-01-01T10:00:00+09:00",
                                TimeModified = "2023-01-01T11:00:00+09:00",
                                EditSequence = "1698765435",
                                Contact = "Jane Smith",
                                Salutation = "Ms.",
                                FirstName = "Jane",
                                LastName = "Smith",
                                JobTitle = "Senior Accounts Manager",
                                AdditionalContactRef = new object[]
                                {
                                    new { ContactName = "Updated Direct Line", ContactValue = "555-888-7777" }
                                }
                            }
                        },
                        CustomerTypeRef = new { ListID = "80000017-123456789", FullName = "Enterprise" },
                        TermsRef = new { ListID = "80000018-123456789", FullName = "Net 60" },
                        SalesRepRef = new { ListID = "80000019-123456789", FullName = "Sales Rep 2" },
                        Balance = "7500.00",
                        TotalBalance = "7500.00",
                        SalesTaxCodeRef = new { ListID = "80000020-123456789", FullName = "Tax Exempt" },
                        ItemSalesTaxRef = new { ListID = "80000021-123456789", FullName = "Tax Exempt Item" },
                        SalesTaxCountry = "US",
                        ResaleNumber = "RES987654321",
                        AccountNumber = "ACC-002",
                        CreditLimit = "250000.00",
                        PreferredPaymentMethodRef = new { ListID = "80000022-123456789", FullName = "Wire Transfer" },
                        CreditCardInfo = new
                        {
                            CreditCardNumber = "5555555555554444",
                            ExpirationMonth = "6",
                            ExpirationYear = "2026",
                            NameOnCard = "Dr. John Doe",
                            CreditCardAddress = "456 Updated Street",
                            CreditCardPostalCode = "54321"
                        },
                        JobStatus = "Awarded",
                        JobStartDate = "2023-06-01",
                        JobProjectedEndDate = "2024-06-01",
                        JobEndDate = "2024-06-01",
                        JobDesc = "Enterprise Software Development Project - Phase 2",
                        JobTypeRef = new { ListID = "80000023-123456789", FullName = "Enterprise Development" },
                        Notes = "Updated important client with extended contract",
                        AdditionalNotesRet = new object[]
                        {
                            new
                            {
                                NoteID = "1",
                                Date = "2023-01-01",
                                Note = "Client prefers phone communication"
                            },
                            new
                            {
                                NoteID = "2",
                                Date = "2023-01-15",
                                Note = "Monthly review scheduled"
                            }
                        },
                        IsStatementWithParent = "true",
                        DeliveryMethod = "Fax",
                        PreferredDeliveryMethod = "Fax",
                        PriceLevelRef = new { ListID = "80000024-123456789", FullName = "Enterprise" },
                        ExternalGUID = "87654321-4321-4321-4321-210987654321",
                        TaxRegistrationNumber = "TAX987654321",
                        CurrencyRef = new { ListID = "80000025-123456789", FullName = "US Dollar" },
                        DataExtRet = new object[]
                        {
                            new
                            {
                                OwnerID = "0",
                                DataExtName = "UpdatedCustomField1",
                                DataExtType = "STR255TYPE",
                                DataExtValue = "Updated Custom Value"
                            },
                            new
                            {
                                OwnerID = "0",
                                DataExtName = "UpdatedCustomField2",
                                DataExtType = "AMTTYPE",
                                DataExtValue = "2500.00"
                            }
                        }
                    }
                }
            }
        };
    }

    public class CustomerDeleteResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                ListDelRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK"
                }
            }
        };
    }

    public class CustomerGetErrorResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                CustomerQueryRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "3100",
                    statusSeverity = "Error",
                    statusMessage = "The iteratorID \"{invalid-id}\" is not valid."
                }
            }
        };
    }

    public class CustomerAddErrorResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                CustomerAddRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "3100",
                    statusSeverity = "Error",
                    statusMessage = "A customer with this name already exists.",
                    ErrorRecovery = new
                    {
                        ListID = "80000001-123456789",
                        EditSequence = "1698765432",
                        ExternalGUID = "12345678-1234-1234-1234-123456789012"
                    }
                }
            }
        };
    }

    public class CustomerModErrorResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                CustomerModRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "3200",
                    statusSeverity = "Error",
                    statusMessage = "Edit sequence mismatch. The customer has been modified by another user or process.",
                    ErrorRecovery = new
                    {
                        ListID = "80000001-123456789",
                        EditSequence = "1698765435",
                        ExternalGUID = "12345678-1234-1234-1234-123456789012"
                    }
                }
            }
        };
    }

    public class CustomerDeleteErrorResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                ListDelRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "500",
                    statusSeverity = "Error",
                    statusMessage = "Customer not found or cannot be deleted due to existing transactions."
                }
            }
        };
    }

    public class CustomerGetFilteredResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                CustomerQueryRs = new
                {
                    requestID = "87654321-4321-4321-4321-210987654321",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    retCount = "1",
                    iteratorRemainingCount = "0",
                    iteratorID = "{filtered-iterator-id}",
                    CustomerRet = new object[]
                    {
                        new
                        {
                            ListID = "80000003-123456789",
                            TimeCreated = "2023-01-15T10:00:00+09:00",
                            TimeModified = "2023-01-15T10:00:00+09:00",
                            EditSequence = "1698765435",
                            Name = "Gamma Solutions",
                            FullName = "Gamma Solutions",
                            IsActive = "true",
                            Sublevel = "0",
                            CompanyName = "Gamma Solutions LLC",
                            FirstName = "Michael",
                            LastName = "Brown",
                            JobTitle = "Project Manager",
                            BillAddress = new
                            {
                                Addr1 = "321 Innovation Drive",
                                City = "Tech Valley",
                                State = "CA",
                                PostalCode = "90210",
                                Country = "United States"
                            },
                            Phone = "555-444-5555",
                            Email = "michael.brown@gammasolutions.com",
                            CustomerTypeRef = new { ListID = "80000018-123456789", FullName = "Small Business" },
                            TermsRef = new { ListID = "80000019-123456789", FullName = "Net 15" },
                            Balance = "1500.00",
                            TotalBalance = "1500.00",
                            CreditLimit = "25000.00",
                            JobStatus = "Pending",
                            JobStartDate = "2023-03-01",
                            JobProjectedEndDate = "2023-06-01",
                            JobDesc = "Website Redesign Project",
                            Notes = "New client with potential for growth",
                            PriceLevelRef = new { ListID = "80000020-123456789", FullName = "Standard" }
                        }
                    }
                }
            }
        };
    }

    public class CustomerGetPaginationResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                CustomerQueryRs = new
                {
                    requestID = "11111111-2222-3333-4444-555555555555",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    retCount = "5",
                    iteratorRemainingCount = "15",
                    iteratorID = "{pagination-iterator-id}",
                    CustomerRet = new object[]
                    {
                        new
                        {
                            ListID = "80000004-123456789",
                            Name = "Delta Corp",
                            FullName = "Delta Corp",
                            IsActive = "true",
                            CompanyName = "Delta Corporation",
                            Phone = "555-111-2222",
                            Email = "info@deltacorp.com"
                        },
                        new
                        {
                            ListID = "80000005-123456789",
                            Name = "Echo Enterprises",
                            FullName = "Echo Enterprises",
                            IsActive = "true",
                            CompanyName = "Echo Enterprises Inc.",
                            Phone = "555-333-4444",
                            Email = "contact@echoenterprises.com"
                        },
                        new
                        {
                            ListID = "80000006-123456789",
                            Name = "Foxtrot Industries",
                            FullName = "Foxtrot Industries",
                            IsActive = "true",
                            CompanyName = "Foxtrot Industries LLC",
                            Phone = "555-555-6666",
                            Email = "hello@foxtrotindustries.com"
                        },
                        new
                        {
                            ListID = "80000007-123456789",
                            Name = "Golf Solutions",
                            FullName = "Golf Solutions",
                            IsActive = "true",
                            CompanyName = "Golf Solutions Corp",
                            Phone = "555-777-8888",
                            Email = "support@golfsolutions.com"
                        },
                        new
                        {
                            ListID = "80000008-123456789",
                            Name = "Hotel Group",
                            FullName = "Hotel Group",
                            IsActive = "true",
                            CompanyName = "Hotel Group International",
                            Phone = "555-999-0000",
                            Email = "info@hotelgroup.com"
                        }
                    }
                }
            }
        };
    }
}