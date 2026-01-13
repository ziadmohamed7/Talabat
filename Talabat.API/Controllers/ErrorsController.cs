using Microsoft.AspNetCore.Mvc;
using Talabat.Errors;

namespace Talabat.Controllers;


[Route("/errors/{code}")]
[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
public class ErrorsController : ControllerBase
{
    // create endpoint that every not found endpoint goes to execute it 
    public ActionResult Error(int code)
    {
        return NotFound(new ApiResponseError(code));
    }
}