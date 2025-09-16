using Swashbuckle.AspNetCore.Filters;
using MyWebApp.Models;

namespace MyWebApp.Swagger.Examples
{
    public class EstimateAddDtoExample : IExamplesProvider<EstimateAddDto>
    {
        public EstimateAddDto GetExamples() => new EstimateAddDto
        {
            CustomerListID = "80000001-1234567890",
            TxnDate = "2025-09-16",
            RefNumber = "EST-1001",
            Memo = "Estimate for uniforms",
            Line = new()
            {
                new EstimateLineDto { ItemListID = "E0000-1229379306", Desc = "Replica Uniforms", Quantity = 10, Rate = 145.00m }
            }
        };
    }

    public class EstimateModDtoExample : IExamplesProvider<EstimateModDto>
    {
        public EstimateModDto GetExamples() => new EstimateModDto
        {
            TxnID = "90000026-1690231431",
            EditSequence = "67890",
            RefNumber = "EST-1001-REV1",
            Memo = "Updated terms"
        };
    }
}


