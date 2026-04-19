using System.ComponentModel.DataAnnotations;

namespace CompanyG02PL.ViewModels
{
    public class LoginViewModel
    {
        [EmailAddress(ErrorMessage = "this field required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "this field required"), DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RemmeberMe { get; set; }
    }
}
