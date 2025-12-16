using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.Datalayer.Models
{
    public class ProductGallery
    {
        [Key]
        public int GalleryId { get; set; }
        public int ProductId { get; set; }
        [Display(Name = "عنوان عکس")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        public string Title { get; set; }
        [Display(Name = "تصویر")]
        public string? ImageName { get; set; }


        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }
    }
}
