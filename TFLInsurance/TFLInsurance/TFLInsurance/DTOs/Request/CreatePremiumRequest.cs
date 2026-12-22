// namespace TFLInsurance.DTOs.Request
// {
//     public class CreatePremiumRequest
//     {
//         public long PolicyId { get; set; }

//         public decimal PremiumAmount { get; set; }

//         public int InstallmentNumber { get; set; }

//         public string PremiumFrequency { get; set; } = string.Empty;

//         public DateTime DueDate { get; set; }

//         public string Status { get; set; } = "Pending";
//     }
// }


namespace TFLInsurance.DTOs.Request
{
    public class CreatePremiumRequest
    {
        public long PolicyId { get; set; }
        public decimal PremiumAmount { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "Due";
    }
}