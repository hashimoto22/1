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
            PriceLevelPerItem = new()
            {
                new PriceLevelPerItemDto 
                { 
                    ItemRefFullName = "Hockey Sticks", 
                    CustomPricePercent = -10.00m // 10% discount
                },
                new PriceLevelPerItemDto 
                { 
                    ItemRefFullName = "Replica Uniforms", 
                    CustomPrice = 120.00m // Fixed price
                }
            }
        };
    }

    public class PriceLevelModDtoExample : IExamplesProvider<PriceLevelModDto>
    {
        public PriceLevelModDto GetExamples() => new PriceLevelModDto
        {
            ListID = "80000001-1234567890",
            EditSequence = "1234567890",
            Name = "Wholesale Discount (Updated)",
            IsActive = "true"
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
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    iteratorRemainingCount = "5",
                    iteratorID = "{abc123-def456-ghi789}",
                    PriceLevelRet = new object[]
                    {
                        new
                        {
                            ListID = "80000001-1234567890",
                            TimeCreated = "2025-01-01T00:00:00+00:00",
                            TimeModified = "2025-01-01T00:00:00+00:00",
                            EditSequence = "1234567890",
                            Name = "Wholesale Discount",
                            IsActive = "true",
                            PriceLevelPerItemRet = new object[]
                            {
                                new
                                {
                                    ItemRef = new { ListID = "120000-1229379306", FullName = "Hockey Sticks" },
                                    CustomPricePercent = "-10.00"
                                }
                            }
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
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    PriceLevelRet = new
                    {
                        ListID = "80000001-1234567890",
                        TimeCreated = "2025-01-01T00:00:00+00:00",
                        TimeModified = "2025-01-01T00:00:00+00:00",
                        EditSequence = "1234567890",
                        Name = "Wholesale Discount"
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
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    PriceLevelRet = new
                    {
                        ListID = "80000001-1234567890",
                        TimeCreated = "2025-01-01T00:00:00+00:00",
                        TimeModified = "2025-01-01T00:00:00+00:00",
                        EditSequence = "1234567891",
                        Name = "Wholesale Discount (Updated)"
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
}
