using Eshop.Core.Services.Interfaces;
using Eshop.Datalayer.DTOs.NovinoPay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.Core.Services.Implementations
{
    public class NovinoPaymentService : INovinoPaymentService
    {
        public async Task<NovinoGetPaymentUrlResponseDto> RequestAsync(NovinoGetPaymentUrlRequestDto model)
        {
            using HttpClient httpClient = new HttpClient();

            string bodyAsJson = JsonConvert.SerializeObject(model);

            HttpContent content = new StringContent(bodyAsJson, System.Text.Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("https://api.novinopay.com/payment/ipg/v2/request",
                  content
                  );

            //var response = await httpClient.PostAsJsonAsync("https://api.novinopay.com/payment/ipg/v2/request",
            //      model
            //      );

            string responseAsString = await response.Content.ReadAsStringAsync();

            NovinoGetPaymentUrlResponseDto result = JsonConvert.DeserializeObject<NovinoGetPaymentUrlResponseDto>(responseAsString);

            return result;
        }

        public async Task<NovinoVerifyPaymentResponseDto> VerifyAsync(NovinoVerifyPaymentRequestDto model)
        {
            using HttpClient httpClient=new HttpClient();

            string bodyAsJson = JsonConvert.SerializeObject(model);

            HttpContent content = new StringContent(bodyAsJson, System.Text.Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("https://api.novinopay.com/payment/ipg/v2/verification", content);

            string responseAsString = await response.Content.ReadAsStringAsync();

            NovinoVerifyPaymentResponseDto result = JsonConvert.DeserializeObject<NovinoVerifyPaymentResponseDto>(responseAsString);

            return result;

        }
    }
}
