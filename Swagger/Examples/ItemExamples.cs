using Swashbuckle.AspNetCore.Filters;
using MyWebApp.Models;

namespace MyWebApp.Swagger.Examples
{
    public class ItemAddDtoExample : IExamplesProvider<ItemAddDto>
    {
        public ItemAddDto GetExamples() => new ItemAddDto
        {
            ItemType = "Inventory",
            Name = "Hockey Sticks",
            Description = "Replica stick",
            IsActive = "true",
            PurchaseCost = 5.00m,
            SalesPrice = 8.95m,
            QuantityOnHand = 100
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
            Description = "Replica stick (updated)"
        };
    }
}


