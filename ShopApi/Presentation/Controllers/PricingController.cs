using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.Common;
using ShopApi.Application.Services;
using ShopApi.Presentation.Common;
using ShopApi.Presentation.Common.Helpers;
using ShopApi.Presentation.Contracts.Requests;
using ShopApi.Presentation.Contracts.Responses;

namespace ShopApi.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricingController : ControllerBase
{
    private readonly PricingService _pricingService;

    public PricingController(PricingService pricingService)
    {
        _pricingService = pricingService;
    }

    [HttpPost("calculate")]
    public async Task<ActionResult<ApiResponse<CalculateTotalResponse>>> Calculate([FromBody] CalculateTotalRequest request)
    {
        var result = await _pricingService.CalculateTotalPriceAsync(
            request.ProductId,
            request.Quantity,
            request.DiscountPercentage
        );

        if (!result.IsSuccess)
            return ResponseHelper.CreateResponse(
                Result<CalculateTotalResponse>.Failure(result.Error!)
            );

        return ResponseHelper.CreateResponse(
            Result<CalculateTotalResponse>.Success(new CalculateTotalResponse
            {
                TotalPrice = result.Data
            })
        );
    }
}
