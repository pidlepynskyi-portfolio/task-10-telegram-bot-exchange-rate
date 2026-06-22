using TelegramBotCore.DTO;

namespace TelegramBotCore.Interfaces
{
    public interface INbuCurrencyService
    {
        public NbuCurrencyDTO GetCurrency(string? digitalCurrencyCode, DateTime exchangeDate);
        public List<NbuCurrencyDTO> GetAllCurrenciesAsync();
    }
}
