using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.Datalayer.ViewModels;

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "لطفا رمز فعلی خود را وارد کنید")]
    [MaxLength(250)]
    [DataType(DataType.Password)]
    public string OldPassword { get; set; }


    [Required(ErrorMessage = "لطفا رمز عبور خود را وارد کنید")]
    [MaxLength(250)]
    [DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$&*]).{8,}$", ErrorMessage = "رمز عبور باید حداقل ۸ کاراکتر و شامل حروف بزرگ، کوچک، عدد و کاراکتر خاص باشد")]
    public string Password { get; set; }

    [Required(ErrorMessage = "لطفا تکرار رمزعبور خود را وارد کنید")]
    [MaxLength(250)]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "رمز عبور ها مغایرت دارند")]
    public string RePassword { get; set; }


}
