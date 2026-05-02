using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.DTOs.Responses;
using ShopApi.Application.Services;
using ShopApi.Domain.Models;
using ShopApi.Presentation.Common;
using ShopApi.Presentation.Common.Helpers;

namespace ShopApi.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : Controller
{
    private readonly ProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<ApiResponse<IEnumerable<Product>>> GetAll()
    {
        var result = _productService.GetAllProducts();
        return ResponseHelper.CreateResponse(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProductResponse>>> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting product with id {ProductId}", id);

        var result = await _productService.GetProductByIdAsync(id);

        if (!result.IsSuccess)
            _logger.LogWarning("Product not found: {ProductId}", id);

        return ResponseHelper.CreateResponse(result);
    }
}
