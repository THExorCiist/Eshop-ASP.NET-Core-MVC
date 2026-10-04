using Eshop.Datalayer.Context;
using Microsoft.AspNetCore.Mvc;

namespace Eshop.Web.Components
{
    public class GroupViewComponent : ViewComponent
    {
        private readonly EshopContext _context;

        public GroupViewComponent(EshopContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var products = _context.ProductGroups.ToList();
            return View(products);
        }
    }
}
