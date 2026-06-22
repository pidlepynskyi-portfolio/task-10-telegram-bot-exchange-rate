
using System.Text;
using TelegramBotCore.Commands;
using TelegramBotCore.DTO;

namespace TelegramBotCore.Views
{
    public static class View
    {
        public static StringBuilder GetStartMessage(MainCommands? menuModel)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Вітаю друже!");
            sb.AppendLine("Я супер бот який допоможе тобі дізнатися курс валют згідно Найіонального банку України.");
            sb.AppendLine();
            sb.AppendLine("Ось невеликий список команд, які допоможуть тобі:");
            sb.AppendLine(GetMainMenu(menuModel).ToString());
            sb.AppendLine("Ці команди також продубльовані внизу у вигляді кнопок.");
            return sb;
        }

        public static StringBuilder GetMainMenu(MainCommands? menuModel)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Основні команди");
            sb.AppendLine("_________");

            foreach (var item in menuModel?.Commands!)
            {
                var commandDescription = GetCommandDescription(item.Value);
                sb.AppendLine($"{menuModel.StartChar}{item.Key} - {commandDescription}");
            }

            sb.AppendLine("_________");

            return sb;
        }

        public static StringBuilder GetCurrency(NbuCurrencyDTO nbuCurrencyModel)
        {
            const int lengthCode = 5;
            const int lengthLiteralCode = 15;

            var fullNameColumnCodeHeader = FillColumnWithSpaces("Код", lengthCode);
            var fullNameColumnLiteralCodeHeader = FillColumnWithSpaces("Літерний код", lengthLiteralCode);

            var sb = new StringBuilder();
            sb.AppendLine(nbuCurrencyModel.NameCurrency);
            sb.AppendLine($"<pre>{fullNameColumnCodeHeader}|{fullNameColumnLiteralCodeHeader}|Курс");
            sb.AppendLine("------------------------");

            var fullNameColumnCodeCell = FillColumnWithSpaces(nbuCurrencyModel.DigitalCurrencyCode.ToString(), lengthCode);
            var fullNameColumnLiteralCodeCell = FillColumnWithSpaces(nbuCurrencyModel.LetterCurrencyCode, lengthLiteralCode);
            sb.AppendLine($"{fullNameColumnCodeCell}|{fullNameColumnLiteralCodeCell}|{nbuCurrencyModel.Rate}</pre>");

            return sb;

        }

        public static StringBuilder GetListCurrencies(List<NbuCurrencyDTO>? currenciesModel)
        {
            const int lengthColumnName = 35;
            const int lengthColumnCode = 4;
            var fullNameColumnCurrencyHeader = FillColumnWithSpaces("Назва", lengthColumnName);
            var fullNameColumnCodeHeader = FillColumnWithSpaces("Код", lengthColumnCode);

            var sb = new StringBuilder();
            sb.AppendLine("Таблиця валют");
            sb.AppendLine($"<pre>{fullNameColumnCurrencyHeader}|{fullNameColumnCodeHeader}|Літерний код");
            sb.AppendLine("------------------------------");

            foreach (var currency in currenciesModel!)
            {
                var fullNameColumnCell = FillColumnWithSpaces(currency.NameCurrency, lengthColumnName);
                var fullCodeColumnCell = FillColumnWithSpaces(currency.DigitalCurrencyCode.ToString(), lengthColumnCode);
                sb.AppendLine($"{fullNameColumnCell}|{fullCodeColumnCell}|{currency.LetterCurrencyCode}");
            }
            sb.AppendLine("</pre>");

            return sb;
        }

        public static StringBuilder GetTextContentForRequestCodeCurrency()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Type code currency: ");

            return sb;
        }

        public static StringBuilder GetTextContentForRequestDate()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Введіть дату по котрій хочете дізнатися курс валюти: ");

            return sb;
        }

        public static StringBuilder GetWarning(string msgWarning)
        {
            var sb = new StringBuilder();
            sb.AppendLine("WARNING!");
            sb.AppendLine(msgWarning);
            return sb;
        }

        private static string FillColumnWithSpaces(string valueColumn, int maxLength)
        {
            var sb = new StringBuilder(valueColumn, maxLength);

            for (int i = valueColumn.Length; i < sb.Capacity; i++)
            {
                sb.Append(" ");
            }

            return sb.ToString();
        }

        private static string GetCommandDescription(CommandsEnum command)
        {
            string? commandDescription = String.Empty;

            switch (command)
            {
                case CommandsEnum.Start:
                    commandDescription = "команда перезапуску бота";
                    break;
                case CommandsEnum.ListCommands:
                    commandDescription = "список доступних команд";
                    break;
                case CommandsEnum.Rate:
                    commandDescription = "дізнатися курс валюти по введеному літерному коду та вказаній даті";
                    break;
                case CommandsEnum.Currencies:
                    commandDescription = "показати табличку усіх доступних назв валют з цифорвим та літерним кодом";
                    break;
            }

            return commandDescription;
        }
    }
}
