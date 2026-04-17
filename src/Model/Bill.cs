using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Personal_Budget_Tracker_Api.Model
{
    public class Bill
    {
        [Key]
        public int Id { get; set; }
        public string? StoreName { get; set; }      
        public DateTime? TransactionDate { get; set; } 
        public decimal TotalAmount { get; set; }
        public string? Currency { get; set; }       
        public List<BillItem>? Items { get; set; } 
        
    
    }
}
