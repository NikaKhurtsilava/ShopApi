using System.ComponentModel.DataAnnotations;

namespace ShopApi.Presentation.Contracts.Requests;

public class CalculateTotalRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, 1)]
    public decimal DiscountPercentage { get; set; }
}

