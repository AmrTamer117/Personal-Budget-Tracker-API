using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Personal_Budget_Tracker_Api.Model
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Column(TypeName="decimal(10,2)")]
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public DateTime TransactionDate { get; set; } = DateTime.Today;
        
        public Guid UserId { get; set; } 

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public  virtual Category Category { get; set; }

    }
}
