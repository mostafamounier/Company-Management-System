using System.ComponentModel.DataAnnotations;

namespace CompanyG02PL.ViewModels
{
    public class ResetPasswordViewModel
    {

        [Required(ErrorMessage = "this field required"), DataType(DataType.Password)]
        public string Password { get; set; }
        [Required(ErrorMessage = "this field required"), DataType(DataType.Password),
            Compare("Password", ErrorMessage = "The confirm Passworf must matech password")]
        public string ConfirmPassword { get; set; }


    }
}
