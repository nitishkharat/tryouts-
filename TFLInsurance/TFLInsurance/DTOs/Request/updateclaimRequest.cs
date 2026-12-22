
namespace TFLInsurance.DTOs.Request
{
    public class UpdateClaimRequest
    {
        public string ClaimNumber { get; set; } = string.Empty;

        public long PolicyId { get; set; }

        public long ClaimantId { get; set; }

        public string ClaimType { get; set; } = string.Empty;

        public decimal ClaimAmount { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
