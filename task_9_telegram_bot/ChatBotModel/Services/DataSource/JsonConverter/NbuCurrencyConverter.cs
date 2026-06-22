using ChatBotModel.Model;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatBotModel.Services.DataSource.JsonConverter
{
    public class NbuCurrencyConverter : JsonConverter<NbuCurrency>
    {
        private NbuCurrencyConvertDTO? nbuCurrencyDto;
        public override NbuCurrency? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException();
            }

            nbuCurrencyDto = new NbuCurrencyConvertDTO();

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    return new NbuCurrency(
                            nbuCurrencyDto.DigitalCurrencyCode,
                            nbuCurrencyDto.LetterCurrencyCode,
                            nbuCurrencyDto.Rate,
                            nbuCurrencyDto.ExchangeDate,
                            nbuCurrencyDto.NameCurrency
                        );
                }

                if (reader.TokenType == JsonTokenType.PropertyName)
                {
                    string propertyName = reader.GetString()!;
                    reader.Read();

                    switch (propertyName)
                    {
                        case "r030":
                            int digitalCurrencyCode = reader.GetInt32();
                            nbuCurrencyDto.DigitalCurrencyCode = digitalCurrencyCode;
                            break;
                        case "cc":
                            string letterCurrencyCode = reader.GetString()!;
                            nbuCurrencyDto.LetterCurrencyCode = letterCurrencyCode;
                            break;
                        case "rate":
                            double rate = reader.GetDouble();
                            nbuCurrencyDto.Rate = rate;
                            break;
                        case "exchangedate":
                            DateTime exchangeDate = DateTime.ParseExact(reader.GetString()!,
                                "dd.MM.yyyy", CultureInfo.InvariantCulture);
                            nbuCurrencyDto.ExchangeDate = exchangeDate;
                            break;
                        case "txt":
                            string nameCurrency = reader.GetString()!;
                            nbuCurrencyDto.NameCurrency = nameCurrency;
                            break;
                    }
                }
            }

            throw new JsonException();
        }

        public override void Write(Utf8JsonWriter writer, NbuCurrency nbuCurrency, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }
    }
}
