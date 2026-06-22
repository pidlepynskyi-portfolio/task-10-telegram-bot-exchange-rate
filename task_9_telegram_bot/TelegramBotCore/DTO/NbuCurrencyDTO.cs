using System.Linq.Expressions;
using ChatBotModel.Model;

namespace TelegramBotCore.DTO
{
    public class NbuCurrencyDTO
    {
        public int DigitalCurrencyCode { get; set; }
        public string? LetterCurrencyCode { get; set; }
        public double Rate { get; set; }
        public DateTime ExchangeDate { get; set; }
        public string? NameCurrency { get; set; }

        public static Expression<Func<NbuCurrency, NbuCurrencyDTO>> NbuCurrencySelector
        {
            get
            {
                return currency => new NbuCurrencyDTO()
                {
                    DigitalCurrencyCode = currency.Id,
                    LetterCurrencyCode = currency.LetterCurrencyCode,
                    Rate = currency.Rate,
                    ExchangeDate = currency.ExchangeDate,
                    NameCurrency = currency.NameCurrency
                };
            }
        }
    }
}
