using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Talabat.Controllers;
using Talabat.Errors;
using Talabat.Repository.Data;

namespace Talabat.API.Controllers
{
    public class ErrorTestController:BaseApiController
    {
        private readonly StoreContext _storeContext;

        // ✅ DI
        public ErrorTestController(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        [HttpGet("badrequest")]
        public IActionResult BadRequestTest(string id)
        {
            if (!int.TryParse(id, out _))
                return BadRequest(new ApiResponseError(400));

            return Ok();
        }

        // 2️⃣ 401 Unauthorized
        // api/errortest/unauthorized
        [HttpGet("unauthorized")]
        public IActionResult UnauthorizedTest()
        {
            return Unauthorized(new ApiResponseError(401));
        }

        // 3️⃣ 403 Forbidden
        // api/errortest/forbidden
        [HttpGet("forbidden")]
        public IActionResult ForbiddenTest()
        {
            return StatusCode(StatusCodes.Status403Forbidden, "Access denied");
        }

        // 4️⃣ 404 Not Found
        // api//notfound/100
        [HttpGet("notfound/{id}")]
        public async Task<IActionResult> NotFoundTest(int id)
        {
            var product = await _storeContext.Products.FindAsync(id);

            if (product == null)
                return NotFound(new ApiResponseError(404));

            return Ok(product);
        }

        // 5️⃣ 500 Internal Server Error
        // api/errortest/servererror
        [HttpGet("servererror")]
        public ActionResult ServerErrorTest()
        {
            var product = _storeContext.Products.Find(100);

            // ❌ This will throw NullReferenceException if product == null
            var result = product.ToString();

            return Ok(result);
        }

    }
}
