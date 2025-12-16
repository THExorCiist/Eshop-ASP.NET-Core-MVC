using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.Datalayer.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "لطفا نام کاربری یا ایمیل خود را وارد کنید")]
    [MaxLength(250)]
    public string UserNameOrEmail { get; set; }

    [Required(ErrorMessage = "لطفا رمز عبور خود را وارد کنید")]
    [MaxLength(250)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
