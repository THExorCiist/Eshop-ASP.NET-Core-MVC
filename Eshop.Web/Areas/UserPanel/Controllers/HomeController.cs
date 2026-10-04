using Eshop.Datalayer.Context;
using Eshop.Datalayer.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using NuGet.Protocol.Plugins;
using System.Security.Claims;

namespace Eshop.Web.Areas.UserPanel.Controllers
{
    [Area("UserPanel")]
    [Authorize]
    public class HomeController : Controller
    {
        private readonly EshopContext _context;

        public HomeController(EshopContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var UserId = User.Claims;
            return View();
        }
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel change)
        {
            if (!ModelState.IsValid)
            {
                return View(change);
            }
            var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Convert.ToInt32(currentUser);

            var user = _context.Users.Find(userId);
            if (user == null)
            {
                throw new Exception();
            }
            if (!PasswordHelper.Verify(change.Password, user.Password))
            {
                ModelState.AddModelError("OldPassword", "رمز عبور فعلی اشتباه است");
                return View(change);
            }
            if (PasswordHelper.Verify(change.Password, user.Password))
            {
                if (change.OldPassword == change.Password)
                {
                    ModelState.AddModelError("Password", "رمز فعلی نمیتواند مطابق رمز قبلی باشد");
                    return View(change);
                }
            }
            user.Password = PasswordHelper.Hash(change.Password);
            _context.SaveChanges();
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);


            return Redirect("");

        }
    }
}
