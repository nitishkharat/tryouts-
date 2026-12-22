
using TFLInsurance.DTOs.Request;
using TFLInsurance.Models;
using TFLInsurance.Repositories;

namespace TFLInsurance.Services
{
    public class ClaimsService : IClaimsService
    {
        private readonly IClaimsRepository _repository;

        public ClaimsService(IClaimsRepository repository)
        {
            _repository = repository;
        }

        // Get all claims
        public async Task<List<Claim>> GetAllClaims()
        {
            return await _repository.GetAllClaims();
        }

        // Get claim by ID
        public async Task<Claim?> GetClaimById(long claim_id)
        {
            return await _repository.GetClaimById(claim_id);
        }

        // Add claim
        public async Task<long> AddClaim(CreateClaimRequest request)
        {
            Claim claim = new Claim
            {
                ClaimNumber = request.ClaimNumber,
                PolicyId = request.PolicyId,
                ClaimantId = request.ClaimantId,
                ClaimType = request.ClaimType,
                ClaimAmount = request.ClaimAmount,
                Status = "Pending"
            };

            return await _repository.AddClaim(claim);
        }

        // Update claim
        public async Task<bool> UpdateClaim(long claim_id, UpdateClaimRequest request)
        {
            Claim claim = new Claim
            {
                ClaimId = claim_id,
                ClaimNumber = request.ClaimNumber,
                PolicyId = request.PolicyId,
                ClaimantId = request.ClaimantId,
                ClaimType = request.ClaimType,
                ClaimAmount = request.ClaimAmount,
                Status = request.Status
            };

            return await _repository.UpdateClaim(claim);
        }

        // Delete claim
        public async Task<bool> DeleteClaim(long claim_id)
        {
            return await _repository.DeleteClaim(claim_id);
        }
    }
}
