using Eshop.Datalayer.DTOs.NovinoPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.Core.Services.Interfaces
{
    public interface INovinoPaymentService
    {
        Task<NovinoGetPaymentUrlResponseDto> RequestAsync(NovinoGetPaymentUrlRequestDto model);

        Task<NovinoVerifyPaymentResponseDto> VerifyAsync(NovinoVerifyPaymentRequestDto model);
    }
}
