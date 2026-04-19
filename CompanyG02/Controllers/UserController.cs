using AutoMapper;
using CompanyG02BLL.repositrios;
using CompanyG02DAL.models;
using CompanyG02PL.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CompanyG02PL.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> usermanger;
        private readonly SignInManager<ApplicationUser> signmanger;

        public UserController(UserManager<ApplicationUser> usermanger,SignInManager<ApplicationUser> signmanger)
        {
            this.usermanger = usermanger;
            this.signmanger = signmanger;
        }
        public async Task<IActionResult> Index(String Email)
        {


            if (!string.IsNullOrEmpty(Email))
            {

                var user = await usermanger.FindByEmailAsync(Email);
                if (user != null)
                {
                    var uservm = new UserViewModel
                    {
                        Id = user.Id,
                        Fname = user.FName,
                        LName = user.LName,
                        PhoneNumber = user.PhoneNumber,
                        Email = user.Email,
                        Roles = await usermanger.GetRolesAsync(user)
                    };
                    return View(new List<UserViewModel> { uservm });
                }
                else
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction("Index");
                }
            }

            var users = usermanger.Users.Select(U=>new UserViewModel()
            {
                Id = U.Id,
                Fname = U.FName,
                LName = U.LName,
                PhoneNumber = U.PhoneNumber,
                Email = U.Email,
                Roles = usermanger.GetRolesAsync(U).Result
            }).ToList();  
            return View(users);
        }
    }
}
