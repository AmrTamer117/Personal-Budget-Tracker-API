using System.ComponentModel.DataAnnotations;

namespace Personal_Budget_Tracker_Api.DTO
{
    public class RegisterDTO
    {
        public string Email { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Password { get; set; }
       
    }
}
