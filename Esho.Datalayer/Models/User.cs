using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esho.Datalayer.Models
{
    public class User
    {
        [Key]
        [Display(Name ="#")]
        public int Id { get; set; }

        [MaxLength(250)]
        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
        public string UserName { get; set; }

     
        [MaxLength(250)]
        [Display(Name = "رمز عبور")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
        public string Password { get; set; }

        [MaxLength(250)]
        [EmailAddress]
        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
        public string Email { get; set; }

        [Display(Name = "تاریخ ایجاد")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
        public DateTime CreatedDate { get; set; }= DateTime.Now;

        [Display(Name = "آیا ادمین است")]
        public bool IsAdmin { get; set; }=false;

        [MaxLength(50)]
        public string? EmailActiveCode { get; set; }
    }
}
