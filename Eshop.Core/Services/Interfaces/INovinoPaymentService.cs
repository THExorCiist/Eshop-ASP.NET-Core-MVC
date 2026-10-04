using Eshop.Datalayer.DTOs.NovinoPay;

namespace Eshop.Core.Services.Interfaces
{
    public interface INovinoPaymentService
    {
        Task<NovinoGetPaymentUrlResponseDto> RequestAsync(NovinoGetPaymentUrlRequestDto model);

        Task<NovinoVerifyPaymentResponseDto> VerifyAsync(NovinoVerifyPaymentRequestDto model);
    }
}
