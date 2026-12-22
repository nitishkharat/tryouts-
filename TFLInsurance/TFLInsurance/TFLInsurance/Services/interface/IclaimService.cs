
using TFLInsurance.DTOs.Request;
using TFLInsurance.Models;

namespace TFLInsurance.Services
{
    public interface IClaimsService
    {
        Task<List<Claim>> GetAllClaims();

        Task<Claim?> GetClaimById(long claim_id);

        Task<long> AddClaim(CreateClaimRequest request);

        Task<bool> UpdateClaim(long claim_id, UpdateClaimRequest request);

        Task<bool> DeleteClaim(long claim_id);
    }
}
