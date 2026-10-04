using Eshop.Datalayer.ViewModels;
using Eshop.Datalayer.ViewModels.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Eshop.Core.Services.Interfaces;
using Eshop.Datalayer.Context;
using Eshop.Datalayer.Models;

namespace Eshop.Web.Controllers
{
    public class AccountController : Controller
    {
        private EshopContext _context;
        private readonly IEmailService _emailService;
        public AccountController(EshopContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }
        #region ForgotPassword

        [HttpGet("forgot-password")]
        public async Task<IActionResult> ForgotPassword()
        {
            return View();
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            #region Validation

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            #endregion

            model.Email = model.Email.Trim().ToLower();
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null)
            {
                ModelState.AddModelError("Email", "ایمیل وارد شده صحیح نمی باشد.");
                return View(model);
            }

            user.EmailActiveCode = Guid.NewGuid().ToString();

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            string link = Url.ActionLink("ResetPassword", "Account", new
            {
                code = user.EmailActiveCode
            });

            string body = $"<p>برای ریست کردن کلمه عبور خود روی لینک زیر کلیک کنید</p><a href='{link}'>ریست کردن کلمه عبور</a>";
            await _emailService.SendEmail(user.Email, "فراموشی کلمه عبور", body);

            return RedirectToAction("Login");


        }
        #region ResetPassword
        public IActionResult ResetPassword(string code)
        {
            return View(new ResetPasswordViewModel()
            {
                Code = code
            });
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            #region Validation

            if (!ModelState.IsValid)
            {
                return View(model);
            }
            #endregion
            var user = await _context.Users.
                FirstOrDefaultAsync(u => u.EmailActiveCode == model.Code);
            if (user == null)
                return NotFound();

            user.Password = PasswordHelper.Hash(model.Password);
            user.EmailActiveCode = null;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
           

        }
        #endregion


        #region Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel register)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (IsEmailExist(register.Email))
            {
                ModelState.AddModelError("Email", "ایمیل وارد شده تکراری است");
                return View();

            }

            User user = new User()
            {
                UserName = register.UserName,
                Email = register.Email.Trim().ToLower(),
                Password = PasswordHelper.Hash(register.Password),
                IsAdmin = false,
                CreatedDate = DateTime.Now,
            };
            _context.Add(user);
            _context.SaveChanges();

            return Redirect("/Account/Login");
        }
        #endregion

        #region Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginViewModel login)
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }

            var user = _context.Users
                .SingleOrDefault(u => u.Email == login.UserNameOrEmail);


            if (user == null)
            {
                ModelState.AddModelError("UserNameOrEmail", "کاربری یافت نشد");
                return View(login);
            }


            if (!PasswordHelper.Verify(login.Password, user.Password))
            {
                ModelState.AddModelError("Password", "رمز عبور اشتباه است");
                return View(login);
            }

            var properties = new AuthenticationProperties()
            {
                IsPersistent = login.RememberMe
            };
            List<Claim> claims =
                [
                    new(ClaimTypes.NameIdentifier,user.Id.ToString()),
                    new(ClaimTypes.Name,user.UserName),
                    new(ClaimTypes.Email,user.Email),
                    new(("IsAdmin"),user.IsAdmin.ToString())
                ];
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            HttpContext.SignInAsync(principal, properties);

            return Redirect(login.ReturnUrl ?? "/");
        }
        #endregion

        #region Logout
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/Account/Login");
        }
        #endregion

        #region AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
        #endregion
        private bool IsEmailExist(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
    }
}
#endregion