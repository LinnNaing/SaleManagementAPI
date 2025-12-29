using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SaleDashboardApi.Models
{
    public class Sale
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [JsonIgnore]
        public int Id { get; set; }
        public string Product { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Region { get; set; } = string.Empty;

        public DateTime Sale_Date { get; set; }

        [JsonIgnore]
        public DateTime Updated_at { get; set; }

        public bool IsDeleted { get; set; } = false;
    }

    public class SaleViewModel
    {

        public string Product { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Region { get; set; } = string.Empty;

        public DateTime Sale_Date { get; set; }

        public DateTime Updated_at { get; set; }

        public bool IsDeleted { get; set; } = false;

    }
}
