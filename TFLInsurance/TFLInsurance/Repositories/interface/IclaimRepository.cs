
using TFLInsurance.Models;

namespace TFLInsurance.Repositories
{
    public interface IClaimsRepository
    {
        Task<List<Claim>> GetAllClaims();

        Task<Claim?> GetClaimById(long claim_id);

        Task<long> AddClaim(Claim claim);

        Task<bool> UpdateClaim(Claim claim);

        Task<bool> DeleteClaim(long claim_id);
    }
}
