using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Personal_Budget_Tracker_Api.Model
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string FName { get; set; }
        [Required]
        public string LName { get; set; }
     
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string PasswordHashed { get; set; }
        public string Role {  get; set; }
        public string ?RefreshToken { get; set; }
        public DateTime? Expired { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; }

        

    }
}
