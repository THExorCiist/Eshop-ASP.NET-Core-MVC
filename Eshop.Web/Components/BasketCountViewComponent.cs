using Eshop.Datalayer.Models;
using Eshop.Core.Extensions;
using Eshop.Datalayer.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eshop.Web.Components
{
    public class BasketCountViewComponent
        (EshopContext context)
        :ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            int? userId = HttpContext.User.GetUserId();

            if (userId == null)
            {
                return View("BasketCount", 0);
            }

            int basketCount = await context.orderDetails
                .Include(u => u.Order)
                .Where(u => u.Order.UserId == userId && !u.Order.IsFinaly)
                .SumAsync(u => u.Count);

            return View("BasketCount", basketCount);
        }
    }
}
