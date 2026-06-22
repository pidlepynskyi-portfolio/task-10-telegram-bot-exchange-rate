using ChatBotModel.Interfaces.DataSource;
using ChatBotModel.Model;
using ChatBotModel.Services.DataSource.JsonConverter;
using System.Net.Http.Json;
using System.Text.Json;

namespace ChatBotModel.Services.DataSource
{
    public class NbuApiService : IBankApiSevice<NbuCurrency>
    {
        private HttpResponseMessage? _response;

        public async Task SendAsync(HttpClient? httpClient, string? strUrl)
        {
            if (httpClient is null)
            {
                throw new ArgumentNullException($"{nameof(httpClient)} is null");
            }

            if (string.IsNullOrEmpty(strUrl))
            {
                throw new ArgumentNullException(nameof(strUrl));
            }


            _response = await httpClient?.GetAsync(strUrl)! ?? throw new InvalidOperationException();
        }

        public async Task<IQueryable<NbuCurrency>> GetFromJsonAsync()
        {
            var serializeOptions = new JsonSerializerOptions();
            serializeOptions.Converters.Add(new NbuCurrencyConverter());

            var currency = await _response?.Content.ReadFromJsonAsync<IList<NbuCurrency>>(serializeOptions)!;
            return currency?.AsQueryable()!;
        }
    }
}
