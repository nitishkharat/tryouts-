
using TFLInsurance.DTOs.Request;
using TFLInsurance.Interfaces;
using TFLInsurance.Models;

namespace TFLInsurance.Services
{
    public class PremiumService : IPremiumService
    {
        private readonly IpremiumRepository _repository;

        public PremiumService(IpremiumRepository repository)
        {
            _repository = repository;
        }

        // Get all premiums
        public async Task<List<Premium>> GetAllPremiums()
        {
            return await _repository.GetAllPremiums();
        }

        // Get premium by ID
        public async Task<Premium?> GetPremiumById(long premiumId)
        {
            return await _repository.GetPremiumById(premiumId);
        }

        // Add new premium
        // public async Task<long> AddPremium(CreatePremiumRequest request)
        // {
        //     Premium premium = new Premium
        //     {
        //         policy_id = request.PolicyId,
        //         amount = request.PremiumAmount,
        //         due_date = request.DueDate,
        //         Status = request.Status
        //     };

        //     return await _repository.AddPremium(premium);
        // }

    public async Task<long> AddPremium(CreatePremiumRequest request)
{
    int installmentNumber = await _repository
        .GetNextInstallmentNumber(request.PolicyId);

    Premium premium = new Premium
    {
        policy_id = request.PolicyId,
        installment_number = installmentNumber,
        amount = request.PremiumAmount,
        paid_amount = 0,
        due_date = request.DueDate,
        paid_date = null,
        late_fee = 0,
        Status = request.Status
    };

    return await _repository.AddPremium(premium);
}

















        // Update premium
     public async Task<bool> UpdatePremium(long premiumId, CreatePremiumRequest request)
    {
         Premium premium = new Premium
    {
        premium_id = premiumId,
        policy_id = request.PolicyId,
        amount = request.PremiumAmount,
        due_date = request.DueDate,
        Status = request.Status
    };

    return await _repository.UpdatePremium(premium);
}

        // Delete premium
        public async Task<bool> DeletePremium(long premiumId)
        {
            return await _repository.DeletePremium(premiumId);
        }
    }
}