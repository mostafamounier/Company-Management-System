using System.ComponentModel.DataAnnotations;

namespace CompanyG02PL.ViewModels
{
    public class ForgetPasswordViewModel
    {

        [EmailAddress(ErrorMessage = "this field required")]
        public string Email { get; set; }
    }
}
