using ChatBotModel.Interfaces.DataSource;
using ChatBotModel.Interfaces.Repositories;
using ChatBotModel.Model;
using System.Linq.Expressions;

namespace ChatBotModel.Services.Repositories
{
    public class NbuCurrencyRepository : ICurrencyRepository<NbuCurrency>
    {
        private HttpClient _httpClient;
        private IBankApiSevice<NbuCurrency> _httpClientService;
        private IQueryable<NbuCurrency>? _cacheNbuCurrencies;

        public NbuCurrencyRepository(HttpClient httpClient, IBankApiSevice<NbuCurrency> httpClientService)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClientService = httpClientService ?? throw new ArgumentNullException(nameof(httpClientService));
        }

        public async Task<TResult>? GetWithProjectionAsync<TResult>(string? literalCurrencyCode, DateTime exchangeDate, Expression<Func<NbuCurrency, TResult>> selector)
        {
            string strDateForLink = FormatingDateForNbuApi(exchangeDate);

            string strLink = $"https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?valcode={literalCurrencyCode}&date={strDateForLink}&json";

            await _httpClientService.SendAsync(_httpClient, strLink);
            var currencies = await _httpClientService.GetFromJsonAsync();

            return currencies
                .Select(selector)
                .SingleOrDefault()!;
        }

        public async Task<List<TResult>>? GetAllWithProjectionAsync<TResult>(Expression<Func<NbuCurrency, TResult>> selector)
        {
            if (_cacheNbuCurrencies == null)
            {
                string strLinkApi = "https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?json";

                await _httpClientService.SendAsync(_httpClient, strLinkApi);
                _cacheNbuCurrencies = await _httpClientService.GetFromJsonAsync();
            }

            return _cacheNbuCurrencies
                .Select(selector)
                .AsEnumerable()
                .ToList();
        }

        private string FormatingDateForNbuApi(DateTimeOffset exchangeDate)
        {
            string year = exchangeDate.Year.ToString();
            string month = exchangeDate.Month < 10 ? $"0{exchangeDate.Month}" : $"{exchangeDate.Month}";
            string day = exchangeDate.Day < 10 ? $"0{exchangeDate.Day}" : $"{exchangeDate.Day}";

            return year + month + day;
        }
    }
}
