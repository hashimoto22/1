using Swashbuckle.AspNetCore.Filters;
using MyWebApp.Models;

namespace MyWebApp.Swagger.Examples
{
    public class ItemAddDtoExample : IExamplesProvider<ItemAddDto>
    {
        public ItemAddDto GetExamples() => new ItemAddDto
        {
            ItemType = "Inventory",
            Name = "Hammer",
            Description = "Standard hammer",
            IsActive = "true",
            PurchaseCost = 5.00m,
            SalesPrice = 8.95m,
            QuantityOnHand = 10
        };
    }

    public class ItemModDtoExample : IExamplesProvider<ItemModDto>
    {
        public ItemModDto GetExamples() => new ItemModDto
        {
            ItemType = "Inventory",
            ListID = "120000-1229379306",
            EditSequence = "1229379955",
            SalesPrice = 9.25m,
            Description = "Hockey Sticks (updated)"
        };
    }

    // Response examples
    public class ItemGetResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                ItemQueryRs = new
                {
                    statusCode = "0",
                    statusSeverity = "Info",
                    statusMessage = "Status OK",
                    iteratorRemainingCount = "31",
                    iteratorID = "{95eeb2d7-531d-4704-9ebc-2e1872e8cddc}",
                    ItemServiceRet = new object[]
                    {
                        new {
                            ListID = "10000-1199215018",
                            Name = "Consulting",
                            IsActive = "true",
                            SalesOrPurchase = new { Price = "75.00", AccountRef = new { FullName = "Sales" } }
                        },
                        new {
                            ListID = "90000-1226959152",
                            Name = "League Fees",
                            IsActive = "true",
                            SalesOrPurchase = new { Desc = "Monthly Charges", Price = "4500.00", AccountRef = new { FullName = "Sales" } }
                        }
                    },
                    ItemInventoryRet = new object[]
                    {
                        new {
                            ListID = "120000-1229379306",
                            Name = "Hockey Sticks",
                            SalesPrice = "0.00",
                            IncomeAccountRef = new { FullName = "Sales" },
                            AssetAccountRef = new { FullName = "Inventory Asset" }
                        }
                    }
                }
            }
        };
    }

    public class ItemAddResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                ItemInventoryAddRs = new { statusCode = "0", statusSeverity = "Info", statusMessage = "Status OK" }
            }
        };
    }

    public class ItemModResponseExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            QBXMLMsgsRs = new
            {
                ItemInventoryModRs = new { statusCode = "0", statusSeverity = "Info", statusMessage = "Status OK" }
            }
        };
    }

    public class ItemDeleteResponseExample : IExamplesProvider<object>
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


