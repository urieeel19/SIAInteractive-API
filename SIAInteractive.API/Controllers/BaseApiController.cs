namespace SIAInteractive.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using SIAInteractive.Application.Common;
    using SIAInteractive.Application.Common.Enums;
    using System.Net;

    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected async Task<IActionResult> SafeExecute<T>(Func<Task<Result<T>>> action)
        {
            try
            {
                var result = await action();

                if (result.IsSuccess)
                    return Ok(result);

                return result.ErrorCode switch
                {
                    ResultErrorCode.NotFound => NotFound(result),
                    ResultErrorCode.BadRequest => BadRequest(result),
                    ResultErrorCode.Unauthorized => Unauthorized(result),
                    ResultErrorCode.Conflict => Conflict(result),
                    _ => BadRequest(result)
                };
            }
            catch (Exception ex)
            {
                var problemDetails = new ProblemDetails
                {
                    Status = (int)HttpStatusCode.InternalServerError,
                    Title = "Error inesperado",
                    Detail = ex.Message
                };
                return StatusCode(problemDetails.Status.Value, problemDetails);
            }
        }
    }

}
