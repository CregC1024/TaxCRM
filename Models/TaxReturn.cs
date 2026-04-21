using System.ComponentModel.DataAnnotations;

namespace TaxCRM.Models
{
    public class TaxReturn
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; } = null!;

        [Required]
        public int TaxYear { get; set; }

        [Required]
        public TaxReturnType ReturnType { get; set; }

        public TaxReturnStatus Status { get; set; } = TaxReturnStatus.NotStarted;

        public DateTime? FiledDate { get; set; }

        public DateTime? ExpectedCompletionDate { get; set; }

        public decimal? TotalIncome { get; set; }

        public decimal? TotalTax { get; set; }

        public decimal? RefundAmount { get; set; }

        public decimal? AmountOwed { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }

    public enum TaxReturnType
    {
        Individual1040 = 1,
        Corporate1120 = 2,
        Partnership1065 = 3,
        SCorporation1120S = 4,
        Fiduciary1041 = 5,
        Gift709 = 6,
        Estate706 = 7,
        NonProfit990 = 8
    }

    public enum TaxReturnStatus
    {
        NotStarted = 0,
        InProgress = 1,
        WaitingForClient = 2,
        Review = 3,
        Filed = 4,
        Accepted = 5,
        Rejected = 6,
        Completed = 7
    }
}
