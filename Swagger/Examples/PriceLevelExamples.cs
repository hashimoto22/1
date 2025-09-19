using Swashbuckle.AspNetCore.Filters;
using MyWebApp.Models;

namespace MyWebApp.Swagger.Examples
{
    public class PriceLevelAddDtoExample : IExamplesProvider<PriceLevelAddDto>
    {
        public PriceLevelAddDto GetExamples() => new PriceLevelAddDto
        {
            Name = "Wholesale Discount",
            IsActive = "true",
            PriceLevelFixedPercentage = -10.00m, // 10% discount for all items
            PriceLevelPerItem = new()
            {
                new PriceLevelPerItemDto 
                { 
                    ItemRefListID = "80000001-123456789",
                    ItemRefFullName = "Hockey Sticks", 
                    CustomPrice = 75.00m // Fixed price
                },
                new PriceLevelPerItemDto 
                { 
                    ItemRefFullName = "League Fees", 
                    CustomPricePercent = -5.00m // 5% discount
                },
                new PriceLevelPerItemDto 
                { 
                    ItemRefFullName = "Equipment", 
                    AdjustPercentage = -15.00m, // 15% discount
                    AdjustRelativeTo = "StandardPrice"
                }
            },
            CurrencyListID = "80000002-123456789",
            CurrencyFullName = "US Dollar"
        };
    }

    public class PriceLevelModDtoExample : IExamplesProvider<PriceLevelModDto>
    {
        public PriceLevelModDto GetExamples() => new PriceLevelModDto
        {
            ListID = "80000001-1234567890",
            EditSequence = "1234567890",
            Name = "Wholesale Discount (Updated)",
            IsActive = "true",
            PriceLevelFixedPercentage = -12.50m, // 12.5% discount for all items
            PriceLevelPerItem = new()
            {
                new PriceLevelPerItemDto 
                { 
                    ItemRefFullName = "Hockey Sticks", 
                    CustomPrice = 70.00m // Updated fixed price
                },
                new PriceLevelPerItemDto 
                { 
                    ItemRefFullName = "League Fees", 
                    AdjustPercentage = -8.00m, // 8% discount
                    AdjustRelativeTo = "Cost"
                }
            },
            CurrencyFullName = "US Dollar"
        };
    }

    // Response examples
    public class PriceLevelGetResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                PriceLevelQueryRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    retCount = "2",
                    iteratorRemainingCount = "0",
                    iteratorID = "{24f8a76a-8856-4766-997e-07997291ae22}",
                    PriceLevelRet = new object[]
                    {
                        new
                        {
                            ListID = "80000001-123456789",
                            TimeCreated = "2023-01-01T10:00:00+09:00",
                            TimeModified = "2023-01-01T10:00:00+09:00",
                            EditSequence = "1698765432",
                            Name = "Wholesale Discount",
                            IsActive = "true",
                            PriceLevelFixedPercentage = "-10.00",
                            PriceLevelPerItemRet = new object[]
                            {
                                new 
                                { 
                                    ItemRef = new { ListID = "80000001-123456789", FullName = "Hockey Sticks" }, 
                                    CustomPrice = "75.00" 
                                },
                                new 
                                { 
                                    ItemRef = new { FullName = "League Fees" }, 
                                    CustomPricePercent = "-5.00" 
                                },
                                new 
                                { 
                                    ItemRef = new { FullName = "Equipment" }, 
                                    AdjustPercentage = "-15.00",
                                    AdjustRelativeTo = "StandardPrice"
                                }
                            },
                            CurrencyRef = new { ListID = "80000002-123456789", FullName = "US Dollar" }
                        },
                        new
                        {
                            ListID = "80000002-123456789",
                            TimeCreated = "2023-01-02T10:00:00+09:00",
                            TimeModified = "2023-01-02T10:00:00+09:00",
                            EditSequence = "1698765433",
                            Name = "Retail Pricing",
                            IsActive = "true",
                            PriceLevelFixedPercentage = "0.00"
                        }
                    }
                }
            }
        };
    }

    public class PriceLevelAddResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                PriceLevelAddRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    PriceLevelRet = new
                    {
                        ListID = "80000002-123456789",
                        TimeCreated = "2023-01-01T10:00:00+09:00",
                        TimeModified = "2023-01-01T10:00:00+09:00",
                        EditSequence = "1698765432",
                        Name = "Wholesale Discount",
                        IsActive = "true",
                        PriceLevelFixedPercentage = "-10.00",
                        CurrencyRef = new { ListID = "80000002-123456789", FullName = "US Dollar" }
                    }
                }
            }
        };
    }

    public class PriceLevelModResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                PriceLevelModRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    PriceLevelRet = new
                    {
                        ListID = "80000001-1234567890",
                        TimeCreated = "2023-01-01T10:00:00+09:00",
                        TimeModified = "2023-01-01T11:00:00+09:00",
                        EditSequence = "1698765433",
                        Name = "Wholesale Discount (Updated)",
                        IsActive = "true",
                        PriceLevelFixedPercentage = "-12.50",
                        CurrencyRef = new { ListID = "80000002-123456789", FullName = "US Dollar" }
                    }
                }
            }
        };
    }

    public class PriceLevelDeleteResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                ListDelRs = new { statusCode = "0", statusSeverity = "Info", statusMessage = "Status OK" }
            }
        };
    }

    public class PriceLevelGetFilteredResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                PriceLevelQueryRs = new
                {
                    requestID = "87654321-4321-4321-4321-210987654321",
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    retCount = "1",
                    iteratorRemainingCount = "0",
                    iteratorID = "{filtered-iterator-id}",
                    PriceLevelRet = new object[]
                    {
                        new
                        {
                            ListID = "80000003-123456789",
                            TimeCreated = "2023-01-15T10:00:00+09:00",
                            TimeModified = "2023-01-15T10:00:00+09:00",
                            EditSequence = "1698765434",
                            Name = "Volume Discount",
                            IsActive = "true",
                            PriceLevelFixedPercentage = "-15.00",
                            CurrencyRef = new { ListID = "80000002-123456789", FullName = "US Dollar" }
                        }
                    }
                }
            }
        };
    }

    public class PriceLevelErrorResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                PriceLevelAddRs = new
                {
                    requestID = "12345678-1234-1234-1234-123456789012",
                    statusCode = "3100",
                    statusSeverity = "Error",
                    statusMessage = "A price level with this name already exists.",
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
}
