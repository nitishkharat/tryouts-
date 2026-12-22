
// using TFLInsurance.Models;

// namespace TFLInsurance.Interfaces
// {
//     public interface IpremiumRepository
//     {
//         Task<List<Premium>> GetAllPremiums();

//         Task<Premium?> GetPremiumById(long premium_id);

//         Task<long> AddPremium(Premium premium);

//         Task<bool> UpdatePremium(Premium premium);

//         Task<bool> DeletePremium(long premium_id);
//     }
// }



using TFLInsurance.Models;

namespace TFLInsurance.Interfaces
{
    public interface IpremiumRepository
    {
        Task<List<Premium>> GetAllPremiums();
        Task<Premium?> GetPremiumById(long id);
        Task<long> AddPremium(Premium premium);
        Task<int> GetNextInstallmentNumber(long policyId);
        Task<bool> UpdatePremium(Premium premium);
        Task<bool> DeletePremium(long id);
    }
}