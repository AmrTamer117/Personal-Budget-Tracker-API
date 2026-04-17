using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Personal_Budget_Tracker_Api.DTO
{
    public class CategoryRequestDTO
    {
        public string Name { get; set; }
        public decimal BudgetLimit { get; set; }
        
    }
}
