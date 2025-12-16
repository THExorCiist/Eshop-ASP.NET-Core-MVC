using System.ComponentModel.DataAnnotations;

namespace Eshop.Datalayer.ViewModels.Account;

public class ResetPasswordViewModel
{
    public string Code { get; set; }

    [Display(Name = "کلمه عبور جدید")]
    [Required(ErrorMessage = "لطفا {0} را وارد کنید.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$&*]).{8,}$", ErrorMessage = "رمز عبور باید حداقل ۸ کاراکتر و شامل حروف بزرگ، کوچک، عدد و کاراکتر خاص باشد")]
    [MaxLength(250)]
    public string Password { get; set; }

    [Display(Name = "تکرار کلمه عبور جدید")]
    [Required(ErrorMessage = "لطفا {0} را وارد کنید.")]
    [MaxLength(250)]
    [Compare("Password", ErrorMessage = "کلمه های عبور مغایرت دارند")]
    public string ConfirmPassword { get; set; }

}
