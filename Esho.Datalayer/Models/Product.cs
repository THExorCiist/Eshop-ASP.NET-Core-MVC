using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.Datalayer.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Display(Name = "گروه کالا")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        public int GroupId { get; set; }
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(300, ErrorMessage = "{0} نمیتواند بیشتر از {1} باشد.")]
        public string Title { get; set; }
        [Display(Name = "توضیح مختصر")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(400, ErrorMessage = "{0} نمیتواند بیشتر از {1} باشد.")]
        public string ShortDescription { get; set; }
        [Display(Name = "متن کامل")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        public string Description { get; set; }
        [Display(Name = "قیمت")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        public int Price { get; set; }
        [Display(Name = "بازدید")]
        public int Visit { get; set; } = 0;
        [Display(Name = "کلمات کلیدی")]
        public string? Tags { get; set; }
        [Display(Name = "تصویر کالا")]
        public string? ImageName { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.Now;


        [ForeignKey("GroupId")]
        public ProductGroup? ProductGroup { get; set; }

        public List<ProductGallery>? ProductGalleries { get; set; }


    }
}
