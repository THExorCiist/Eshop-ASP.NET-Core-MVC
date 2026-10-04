using Eshop.Datalayer.Context;
using Eshop.Datalayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MyEshop.Web.Controllers
{

    [Authorize]
    public class ShopCartController(EshopContext _context) : Controller
    {
    


        public IActionResult Index()
        {
            //بدست آوردن کاربر لاگین کرده در سیستم
            string currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int UserId = int.Parse(currentUser);

            var cart = _context.Orders
               .Include(o => o.OrderDetails)
               .ThenInclude(d => d.Product)
               .FirstOrDefault(o => o.UserId == UserId && o.IsFinaly == false);

            return View(cart);

        }

        public IActionResult AddToCart(int id)
        {
            //بدست آوردن کاربر لاگین کرده در سیستم
            string currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int UserId = int.Parse(currentUser);


            //چک میکنیم کاربر فاکتور باز دارد یا خیر
            var order = _context.Orders
                .FirstOrDefault(o => o.IsFinaly == false && o.UserId == UserId);


            //اگر فاکتور باز نداشت یکی براش می سازیم
            if (order == null)
            {
                order = new Order()
                {
                    IsFinaly = false,
                    UserId = UserId,
                    CreateDate = DateTime.Now,
                };
                _context.Orders.Add(order);
                _context.SaveChanges();
            }

            //چک میکنیم آیا از محصول ارسال شده در فاکتور هست یا نه
            var detail = _context.orderDetails
                .FirstOrDefault(d => d.OrderId == order.OrderId && d.ProductId == id);

            //اگر بود یکی به تعدادش اضافه میکنیم 
            if (detail != null)
            {
                detail.Count++;
            }
            //اگر نبود یکی با تعداد 1 ثبت میکنیم
            else
            {
                detail = new OrderDetail()
                {
                    Count = 1,
                    OrderId = order.OrderId,
                    ProductId = id,
                    Price = _context.Products.Find(id).Price
                };
                _context.orderDetails.Add(detail);
            }
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var orderDetail = _context.orderDetails.Find(id);
            _context.Remove(orderDetail);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
