using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Personal_Budget_Tracker_Api.Model
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal BudgetLimit { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; }
    }
}
