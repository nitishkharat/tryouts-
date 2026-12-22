
using Microsoft.AspNetCore.Mvc;
using TFLInsurance.DTOs.Request;
using TFLInsurance.Interfaces;

namespace TFLInsurance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PremiumController : ControllerBase
    {
        private readonly IPremiumService _service;

        public PremiumController(IPremiumService service)
        {
            _service = service;
        }

        // GET: api/Premium
        [HttpGet]
        public async Task<IActionResult> GetAllPremiums()
        {
            var premiums = await _service.GetAllPremiums();

            return Ok(premiums);
        }

        // GET: api/Premium/1
        [HttpGet("{premiumId}")]
        public async Task<IActionResult> GetPremiumById(long premiumId)
        {
            var premium = await _service.GetPremiumById(premiumId);

            if (premium == null)
            {
                return NotFound("Premium not found");
            }

            return Ok(premium);
        }

        // POST: api/Premium
        [HttpPost]
        public async Task<IActionResult> AddPremium(CreatePremiumRequest request)
        {
            long premiumId = await _service.AddPremium(request);

            return Ok(new
            {
                message = "Premium created successfully",
                premiumId = premiumId
            });
        }

        // PUT: api/Premium/1
        [HttpPut("{premiumId}")]
        public async Task<IActionResult> UpdatePremium(
            long premiumId, CreatePremiumRequest request)
        {
            bool updated = await _service.UpdatePremium(premiumId, request);

            if (!updated)
            {
                return NotFound("Premium not found");
            }

            return Ok(new
            {
                message = "Premium updated successfully"
            });
        }
    }
}