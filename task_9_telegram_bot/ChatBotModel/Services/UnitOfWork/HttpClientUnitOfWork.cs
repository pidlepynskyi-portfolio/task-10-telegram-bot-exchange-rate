using ChatBotModel.Interfaces.DataSource;
using ChatBotModel.Interfaces.Repositories;
using ChatBotModel.Interfaces.UnitOfWork;
using ChatBotModel.Model;
using ChatBotModel.Services.Repositories;

namespace ChatBotModel.Services.UnitOfWork
{
    public class HttpClientUnitOfWork : IUnitOfWork
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly HttpClient _httpClient;
        private IBankApiSevice<NbuCurrency>? _bankApiService;
        private ICurrencyRepository<NbuCurrency>? _currencyRepository;
        private bool _disposed = false;

        public HttpClientUnitOfWork(IHttpClientFactory? httpClientFactory, IBankApiSevice<NbuCurrency>? bankApiService)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _bankApiService = bankApiService ?? throw new ArgumentNullException(nameof(bankApiService));

            _httpClient = _httpClientFactory.CreateClient();
            _currencyRepository = new NbuCurrencyRepository(_httpClient, _bankApiService);
        }

        public ICurrencyRepository<NbuCurrency>? NbuCurrencies => _currencyRepository;

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _bankApiService = null;
                }

                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
