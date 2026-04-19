using System.ComponentModel.DataAnnotations;

namespace CompanyG02PL.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "this field required")]
        public string FName{ get; set; }
        [Required (ErrorMessage ="this field required")]
        public string LName { get; set; }
        [EmailAddress (ErrorMessage = "this field required") ]
        public string Email { get; set; }

        [Required(ErrorMessage = "this field required"),DataType(DataType.Password)]
        public string Password { get; set; }
        [Required(ErrorMessage = "this field required"), DataType(DataType.Password),
            Compare("Password",ErrorMessage ="The confirm Passworf must matech password")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "this field required")]
        public bool IsConfirmed { get; set; }
    }
}
