using System.ComponentModel.DataAnnotations;

namespace TaxCRM.Models
{
    public class Document
    {
        public int Id { get; set; }

        public int TaxReturnId { get; set; }
        public TaxReturn TaxReturn { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        [StringLength(255)]
        public string? FilePath { get; set; }

        [StringLength(50)]
        public string? FileType { get; set; }

        public long FileSize { get; set; }

        public DocumentType Type { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }

    public enum DocumentType
    {
        W2 = 1,
        Form1099 = 2,
        ScheduleK1 = 3,
        Receipt = 4,
        BankStatement = 5,
        InvestmentStatement = 6,
        PropertyTax = 7,
        MortgageInterest = 8,
        Other = 9
    }
}
