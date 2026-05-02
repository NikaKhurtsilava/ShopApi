using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.Services;
using ShopApi.Presentation.Contracts.Responses;
using ShopApi.Presentation.Contracts.Requests;
using ShopApi.Presentation.Common;
using ShopApi.Presentation.Common.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ShopApi.Presentation.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController(OrderService orderService) : ControllerBase
{
    private readonly OrderService _orderService = orderService;

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CreateOrderResponse>>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var result = await _orderService.CreateOrderAsync(request);
        return ResponseHelper.CreateResponse(result);
    }
}
