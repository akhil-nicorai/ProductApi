using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.Services;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔐 Requires JWT token
    public class PredictionController : ControllerBase
    {
        private readonly ProductMLService _mlService;

        public PredictionController(ProductMLService mlService)
        {
            _mlService = mlService;
        }

        [HttpPost]
        public IActionResult PredictPriceLabel([FromBody] ProductData input)
        {
            if (input == null)
                return BadRequest(new { message = "Invalid input data" });

            var result = _mlService.Predict(input);
            return Ok(new { prediction = result });
        }
    }
}
