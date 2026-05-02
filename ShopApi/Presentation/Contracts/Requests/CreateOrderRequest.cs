using System.ComponentModel.DataAnnotations;

namespace ShopApi.Presentation.Contracts.Requests;

public class CreateOrderRequest
{
    [MinLength(1)]
    public List<OrderItemRequest> Items { get; set; } = [];
}

public class OrderItemRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}