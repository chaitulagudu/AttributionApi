using Microsoft.AspNetCore.Mvc;
using AttributionApi.Models;
using AttributionApi.Services;

namespace AttributionApi.Controllers
{
    [ApiController]
    [Route("api/performance")]
    public class AttributionController : ControllerBase
    {
        private readonly AttributionService _service;

        public AttributionController(AttributionService service)
        {
            _service = service;
        }

        [HttpPost("attribution")]
        public IActionResult Post([FromBody] AttributionRequest request)
        {
            var result = _service.Calculate(request);
            return Ok(result);
        }
    }
}
