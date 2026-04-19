using CompanyG02DAL.models;
using CompanyG02PL.Helpers;
using CompanyG02PL.ViewModels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading.Tasks;

namespace CompanyG02PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> UserManager;
        private readonly SignInManager<ApplicationUser> SignManager;

        public AccountController(UserManager<ApplicationUser> usermanager,
            SignInManager<ApplicationUser> signmanager)
        {
            this.UserManager = usermanager;
            this.SignManager = signmanager;
        }



        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user1 = new ApplicationUser()
                {
                    Email = registerViewModel.Email,
                    FName = registerViewModel.FName,
                    LName = registerViewModel.LName,
                    IsConfirmed = registerViewModel.IsConfirmed,
                    UserName = registerViewModel.Email.Split('@')[0],
                };
                var result = await UserManager.CreateAsync(user1, registerViewModel.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Login));
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

            }
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    bool result = await UserManager.CheckPasswordAsync(user, model.Password);
                    if (result)
                    {
                        await SignManager.PasswordSignInAsync(user, model.Password, model.RemmeberMe, false);
                        return RedirectToAction("Index", "Home");
                    }
                    ModelState.AddModelError(string.Empty, "Invalid password");
                }
                ModelState.AddModelError(string.Empty, "Invalid email");

            }
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await SignManager.SignOutAsync();
            return RedirectToAction(nameof(Login));


        }
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var token = await UserManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token = token }, Request.Scheme);
                    Email email = new Email()
                    {
                        Body = passwordResetLink,
                        To = user.Email,
                        Subject = "Reset Password"

                     };

                    EmailSettings.SendEmail(email);
                    return RedirectToAction(nameof(CheckYourInBox));
                }
               ModelState.AddModelError(string.Empty, "Invalid email");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPassword(string email,string token)

        {
            TempData["email"] = email;
            TempData["token"] = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)

        {

            var userEmail = TempData["email"] as string;
            var token = TempData["token"] as string;
            var user =await UserManager.FindByNameAsync(userEmail);
            if (user != null) { 
             
                var result = await UserManager.ResetPasswordAsync(user, token, model.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Login));
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View();
        }

        public IActionResult CheckYourInBox()
        {
            return View();
        }

    }
}
