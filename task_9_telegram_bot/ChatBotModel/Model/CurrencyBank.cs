namespace ChatBotModel.Model
{
    public abstract class CurrencyBank : Entity
    {
        public string? LetterCurrencyCode { get; private set; }
        public double Rate { get; private set; }
        public DateTime ExchangeDate { get; private set; }

        public CurrencyBank(
            int id
            , string? letterCurrencyCode
            , double rate
            , DateTime exchangeDate) : base(id)
        {
            LetterCurrencyCode = letterCurrencyCode;
            Rate = rate;
            ExchangeDate = exchangeDate;
        }
    }
}
