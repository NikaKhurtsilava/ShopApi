using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.Common;
using ShopApi.Presentation.Common;

namespace ShopApi.Presentation.Common.Helpers;

public static class ResponseHelper
{
    public static ActionResult<ApiResponse<T>> CreateResponse<T>(Result<T> result)
    {
        if (!result.IsSuccess)
        {
            return new NotFoundObjectResult(
                ApiResponse<T>.FailureResponse(result.Error!)
            );
        }

        return new OkObjectResult(
            ApiResponse<T>.SuccessResponse(result.Data!)
        );
    }
}