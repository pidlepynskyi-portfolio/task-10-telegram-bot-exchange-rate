using ChatBotModel.Interfaces.Repositories;
using ChatBotModel.Interfaces.UnitOfWork;
using ChatBotModel.Model;
using TelegramBotCore.DTO;
using TelegramBotCore.Interfaces;

namespace TelegramBotCore.Services
{
    public class NbuCurrencyService : INbuCurrencyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrencyRepository<NbuCurrency> _currencyRepository;

        public NbuCurrencyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _currencyRepository = unitOfWork.NbuCurrencies;
        }

        public NbuCurrencyDTO GetCurrency(string? literalCurrency, DateTime exchangeDate)
        {
            if (literalCurrency == null)
            {
                throw new ArgumentNullException(nameof(literalCurrency));
            }

            var nbuCurrnency = _currencyRepository.GetWithProjectionAsync(literalCurrency, exchangeDate, NbuCurrencyDTO.NbuCurrencySelector)?.Result;

            return nbuCurrnency!;
        }

        public List<NbuCurrencyDTO> GetAllCurrenciesAsync()
        {
            var currencies = _currencyRepository.GetAllWithProjectionAsync(NbuCurrencyDTO.NbuCurrencySelector)?.Result;
            return currencies!;
        }
    }
}
