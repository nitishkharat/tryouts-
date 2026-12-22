using TFLInsurance.DTOs.Request;
using TFLInsurance.Models;  

namespace TFLInsurance.Interfaces
{
    public interface IPremiumService
    {
        Task<List<Premium>> GetAllPremiums();

        Task<Premium?> GetPremiumById(long premiumId);

        Task<long> AddPremium(CreatePremiumRequest request);

        Task<bool> UpdatePremium(long premiumId, CreatePremiumRequest request);

        Task<bool> DeletePremium(long premiumId);
    }
}