
namespace TFLInsurance.Models
{
    public class Premium
    {
        public long premium_id { get; set; }

        public long policy_id { get; set; }

        public int installment_number { get; set; }

        public DateTime due_date { get; set; }

        public decimal amount { get; set; }

        public decimal paid_amount { get; set; } = 0.00m;

        public DateTime? paid_date { get; set; }

        public decimal late_fee { get; set; } = 0.00m;

        public string Status { get; set; } = "Due";
    }
}