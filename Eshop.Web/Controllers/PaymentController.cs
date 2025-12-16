using Esho.Datalayer.Context;
using Eshop.Core.Services.Interfaces;
using Eshop.Datalayer.DTOs.NovinoPay;
using Eshop.Datalayer.Migrations;
using Eshop.Datalayer.Models;
using Eshop.Datalayer.ViewModels.Payment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MyEshop.Web.Controllers
{
    public class PaymentController : Controller
    {
        private readonly INovinoPaymentService _novinoPaymentService;
        private readonly EshopContext _context;
        private readonly string merchantId = "test";

        public PaymentController(INovinoPaymentService novinoPaymentService, EshopContext context)
        {
            _novinoPaymentService = novinoPaymentService;
            _context = context;
        }

        [Authorize]
        public async Task<IActionResult> StartPay(int orderId)
        {
            var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == orderId || !o.IsFinaly);

            if (order == null)
                return NotFound();

            int amount = order.OrderDetails?.Sum(od => od.Price * od.Count) ?? 0;
            order.Token = Guid.NewGuid().ToString().Replace("-", "");

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            string? callbackUrl = Url.ActionLink("NovinoCallback", "Payment", new
            {
                amount = amount,
                t = order.Token
            });

            var model = new NovinoGetPaymentUrlRequestDto()
            {
                Mobile = "",
                Email = order.User.Email,
                CallbackUrl = callbackUrl ?? throw new ArgumentNullException(),
                Amount = amount * 10,
                CallbackMethod = "POST",
                Description = $"پرداخت به ازای سفارش {order.OrderId}",
                InvoiceId = order.OrderId.ToString(),
                CardPan = "",
                MerchantId = merchantId,
                Name = order.User.UserName,
            };

            var result = await _novinoPaymentService.RequestAsync(model);
            if (result != null && result.Data != null && result.Status == "100")
            {
                return Redirect(result.Data.PaymentUrl);
            }
            else
            {
                return View("ErrorPayment", new ErrorPaymentViewModel
                {
                    RefId = order.OrderId.ToString(),
                    Description = result?.Message ?? "عملیات با شکست مواجه شد."
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> NovinoCallback(
            string paymentStatus,
            string invoiceId,
            string authority,
            int amount,
            string t)
        {
            if (!string.IsNullOrEmpty(paymentStatus) && paymentStatus.ToLower().Trim() == "ok")
            {
                var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == int.Parse(invoiceId) || !o.IsFinaly);

                if (order == null)
                    return View("ErrorPayment", new ErrorPaymentViewModel()
                    {
                        RefId = invoiceId,
                        Description = "فاکتور شما پیدا نشد."
                    });

                if (order.IsFinaly)
                    return View("ErrorPayment", new ErrorPaymentViewModel()
                    {
                        RefId = invoiceId,
                        Description = "این فاکتور قبلا پرداخت شده است."
                    });

                int orderAmount = order.OrderDetails?.Sum(od => od.Price * od.Count) ?? 0;

                if (amount != orderAmount)
                    return View("ErrorPayment", new ErrorPaymentViewModel()
                    {
                        RefId = invoiceId,
                        Description = "فاکتور شما پیدا نشد."
                    });

                if (t != order.Token)
                    return View("ErrorPayment", new ErrorPaymentViewModel()
                    {
                        RefId = invoiceId,
                        Description = "فاکتور شما پیدا نشد."
                    });

                var result = await _novinoPaymentService.VerifyAsync(new NovinoVerifyPaymentRequestDto()
                {
                    Amount = orderAmount * 10,
                    MerchantId = merchantId,
                    Authority = authority
                });
                if (result.Status == "100")
                {
                    order.IsFinaly = true;

                    _context.Orders.Update(order);
                    await _context.SaveChangesAsync();

                    return View("SuccessPayment", new SuccessPaymentViewModel()
                    {
                        Amount = orderAmount,
                        Description = "پرداخت با موفقیت انجام شد.",
                        RefId = result.Data.RefId
                    });
                }
                else
                {
                    return View("ErrorPayment", new ErrorPaymentViewModel()
                    {
                        RefId = invoiceId,
                        Description = result.Message
                    });
                }

            }
            else
            {
                return View("ErrorPayment", new ErrorPaymentViewModel()
                {
                    RefId = invoiceId.ToString(),
                    Description = "عملیات با شکست مواجه شد."
                });
            }

        }
    }
}
