using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Personal_Budget_Tracker_Api.Model
{
    public class BillItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal LineTotal { get; set; }
        public int BillId { get; set; }
        [ForeignKey("BillId")]
        [JsonIgnore]
        public Bill Bill { get; set; }
    }
}
