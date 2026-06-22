namespace ChatBotModel.Services.DataSource.JsonConverter
{
    public class NbuCurrencyConvertDTO
    {
        public int DigitalCurrencyCode { get; set; }
        public string? LetterCurrencyCode { get; set; }
        public double Rate { get; set; }
        public DateTime ExchangeDate { get; set; }
        public string? NameCurrency { get; set; }
    }
}
