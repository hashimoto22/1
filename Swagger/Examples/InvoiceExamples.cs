using Swashbuckle.AspNetCore.Filters;
using MyWebApp.Models;

namespace MyWebApp.Swagger.Examples
{
    // Request body examples (DTO-based)
    public class InvoiceAddDtoExample : IExamplesProvider<InvoiceAddDto>
    {
        public InvoiceAddDto GetExamples() => new InvoiceAddDto
        {
            // You can specify Customer by ListID or FullName
            CustomerListID = "80000040-1704015812",
            // CustomerFullName = "Baker, Chris",
            TxnDate = "2025-09-16",
            RefNumber = "INV-1001",
            Memo = "Service invoice",
            IsToBePrinted = false,
            IsToBeEmailed = false,
            Line = new()
            {
                // Either Amount OR Quantity+Rate can be used per line
                new InvoiceLineDto { ItemListID = "10000-1199215018", Desc = "Blueprint Changes", Amount = 100.00m }
            }
        };
    }

    public class InvoiceModDtoExample : IExamplesProvider<InvoiceModDto>
    {
        public InvoiceModDto GetExamples() => new InvoiceModDto
        {
            TxnID = "A9A-1200607522",
            EditSequence = "1197706644",
            // Keep minimal, widely accepted fields to avoid parse issues
            Memo = "Updated memo"
        };
    }

    // Response examples
    public class InvoiceGetResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                InvoiceQueryRs = new
                {
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    iteratorRemainingCount = "285",
                    iteratorID = "{f39366a7-ca13-4a5f-9909-82a2d333d808}",
                    InvoiceRet = new object[]
                    {
                        new
                        {
                            TxnID = "A9A-1200607522",
                            TimeCreated = "2008-01-18T07:05:22+09:00",
                            TimeModified = "2007-12-15T17:17:24+09:00",
                            EditSequence = "1197706644",
                            TxnNumber = "260",
                            CustomerRef = new { ListID = "340000-1200607459", FullName = "Team Green" },
                            ARAccountRef = new { ListID = "A0000-1199214000", FullName = "Accounts Receivable" },
                            TemplateRef = new { ListID = "30000-1193777327", FullName = "Intuit Service Invoice" },
                            TxnDate = "2040-01-02",
                            RefNumber = "73",
                            Subtotal = "4500.00",
                            SalesTaxPercentage = "5.00",
                            SalesTaxTotal = "225.00",
                            AppliedAmount = "-4725.00",
                            BalanceRemaining = "0.00",
                            IsPaid = "true"
                        }
                    }
                }
            }
        };
    }

    public class InvoiceAddResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                InvoiceAddRs = new
                {
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    InvoiceRet = new { TxnID = "NEW-123", RefNumber = "1001" }
                }
            }
        };
    }

    public class InvoiceModResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                InvoiceModRs = new
                {
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    InvoiceRet = new { TxnID = "A9A-1200607522", EditSequence = "1197706645" }
                }
            }
        };
    }

    public class InvoiceDeleteResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                TxnDelRs = new { statusCode = "0", statusSeverity = "Info", statusMessage = "Status OK" }
            }
        };
    }

    public class InvoiceErrorResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                InvoiceAddRs = new { statusCode = "3200", statusSeverity = "Error", statusMessage = "Edit sequence mismatch." }
            }
        };
    }
}


