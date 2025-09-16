using Swashbuckle.AspNetCore.Filters;
using MyWebApp.Models;

namespace MyWebApp.Swagger.Examples
{
    public class CustomerAddDtoExample : IExamplesProvider<CustomerAddDto>
    {
        public CustomerAddDto GetExamples() => new CustomerAddDto
        {
            Name = "Joe Customer",
            IsActive = "1",
            CompanyName = "Joes Garage",
            Salutation = "Mr",
            FirstName = "Joe",
            LastName = "Customer",
            BillAddress = new BillAddressDto
            {
                Addr1 = "123 Main St.",
                City = "Mountain View",
                State = "CA",
                PostalCode = "94566"
            },
            Phone = "650-944-1111",
            AltPhone = "650-944-2111",
            Email = "joe@joegargage.com",
            TermsFullName = "Net 30",
            AccountNumber = "89087",
            CreditLimit = 2000.00m
        };
    }

    public class CustomerModDtoExample : IExamplesProvider<CustomerModDto>
    {
        public CustomerModDto GetExamples() => new CustomerModDto
        {
            ListID = "80000001-1234567890",
            EditSequence = "12345",
            Phone = "555-555-9999",
            Email = "support@acme.com"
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
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    CustomerRet = new
                    {
                        ListID = "80000040-1704015812",
                        TimeCreated = "2023-12-31T18:43:32+09:00",
                        TimeModified = "2023-12-31T18:43:32+09:00",
                        EditSequence = "1704015812",
                        Name = "Joe Customer",
                        FullName = "Joe Customer",
                        IsActive = "true",
                        Sublevel = "0",
                        CompanyName = "Joes Garage",
                        Salutation = "Mr",
                        FirstName = "Joe",
                        LastName = "Customer",
                        BillAddress = new { Addr1 = "123 Main St.", City = "Mountain View", State = "CA", PostalCode = "94566" },
                        Phone = "650-944-1111",
                        AltPhone = "650-944-2111",
                        Email = "joe@joegargage.com",
                        TermsRef = new { ListID = "20000-1193777349", FullName = "Net 30" },
                        Balance = "0.00",
                        TotalBalance = "0.00",
                        AccountNumber = "89087",
                        CreditLimit = "2000.00",
                        JobStatus = "None",
                        PreferredDeliveryMethod = "None"
                    }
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
                    statusCode = "3040",
                    statusSeverity = "Error",
                    statusMessage = "There was an error when converting the amount \"2000\" in the field \"CreditLimit\". "
                }
            }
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
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    CustomerRet = new
                    {
                        ListID = "80000040-1704015812",
                        Name = "Joe Customer",
                        CompanyName = "Joes Garage"
                    }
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
                    statusCode = "1",
                    statusSeverity = "Error",
                    statusMessage = "An error occurred while parsing the provided iteratorID."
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
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    CustomerRet = new
                    {
                        ListID = "80000040-1704015812",
                        TimeCreated = "2023-12-31T18:43:32+09:00",
                        TimeModified = "2025-09-16T18:43:32+09:00",
                        EditSequence = "1704020005",
                        Name = "cgh",
                        FullName = "cgh",
                        IsActive = "true",
                        Sublevel = "0",
                        CompanyName = "Joes Garage",
                        Salutation = "Mr",
                        FirstName = "Joe",
                        LastName = "Customer",
                        BillAddress = new { Addr1 = "123 Main St.", City = "Mountain View", State = "CA", PostalCode = "94566" },
                        BillAddressBlock = new { Addr1 = "123 Main St.", Addr2 = "Mountain View, CA 94566" },
                        Phone = "111-111-1111",
                        AltPhone = "650-944-2111",
                        Email = "support@acme.com",
                        AdditionalContactRef = new object[]
                        {
                            new { ContactName = "Main Phone", ContactValue = "111-111-1111" },
                            new { ContactName = "Alt. Phone", ContactValue = "650-944-2111" },
                            new { ContactName = "Main Email", ContactValue = "support@acme.com" }
                        },
                        TermsRef = new { ListID = "20000-1193777349", FullName = "Net 30" },
                        Balance = "0.00",
                        TotalBalance = "0.00",
                        AccountNumber = "89087",
                        CreditLimit = "2000.00",
                        JobStatus = "None",
                        PreferredDeliveryMethod = "None"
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
                    statusCode = "3200",
                    statusSeverity = "Error",
                    statusMessage = "Edit sequence mismatch."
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
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK"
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
                    statusCode = "500",
                    statusSeverity = "Error",
                    statusMessage = "Customer not found."
                }
            }
        };
    }
}


