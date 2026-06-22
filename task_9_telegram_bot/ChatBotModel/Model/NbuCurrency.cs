namespace ChatBotModel.Model
{
    public class NbuCurrency : CurrencyBank
    {
        public string? NameCurrency { get; private set; }
        public NbuCurrency
            (
                int id
                , string? letterCurrencyCode
                , double rate
                , DateTime exchangeDate
                , string? nameCurrency)
            : base(
                  id
                , letterCurrencyCode
                , rate
                , exchangeDate)
        {
            NameCurrency = nameCurrency;
        }
    }
}
