using System.ComponentModel.DataAnnotations;

namespace Test_MVC.ViewModel
{
    public class UserLoginVm
    {
        public string Username { get; set; }
        public string Password { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
