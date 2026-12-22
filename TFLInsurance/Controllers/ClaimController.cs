
using Microsoft.AspNetCore.Mvc;
using TFLInsurance.DTOs.Request;
using TFLInsurance.Services;

namespace TFLInsurance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimsService _service;

        public ClaimsController(IClaimsService service)
        {
            _service = service;
        }

        // GET: api/Claims
        [HttpGet]
        public async Task<IActionResult> GetAllClaims()
        {
            var claims = await _service.GetAllClaims();

            return Ok(claims);
        }

        // GET: api/Claims/1
        [HttpGet("{claim_id}")]
        public async Task<IActionResult> GetClaimById(long claim_id)
        {
            var claim = await _service.GetClaimById(claim_id);

            if (claim == null)
            {
                return NotFound("Claim not found.");
            }

            return Ok(claim);
        }

        // POST: api/Claims
        [HttpPost]
        public async Task<IActionResult> AddClaim(CreateClaimRequest request)
        {
            long claim_id = await _service.AddClaim(request);

            return Ok(new
            {
                message = "Claim created successfully.",
                claim_id = claim_id
            });
        }

        // PUT: api/Claims/1
        [HttpPut("{claim_id}")]
        public async Task<IActionResult> UpdateClaim(
            long claim_id,
            UpdateClaimRequest request)
        {
            bool result = await _service.UpdateClaim(claim_id, request);

            if (!result)
            {
                return NotFound("Claim not found or claim was not updated.");
            }

            return Ok("Claim updated successfully.");
        }

        // DELETE: api/Claims/1
        [HttpDelete("{claim_id}")]
        public async Task<IActionResult> DeleteClaim(long claim_id)
        {
            bool result = await _service.DeleteClaim(claim_id);

            if (!result)
            {
                return NotFound("Claim not found.");
            }

            return Ok("Claim deleted successfully.");
        }
    }
}
