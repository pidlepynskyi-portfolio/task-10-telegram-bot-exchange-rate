using System.Globalization;
using TelegramBotCore.DTO;
using TelegramBotCore.Commands;
using TelegramBotCore.Interfaces;

namespace TelegramBotCore.Controllerds
{
    public class Controller
    {
        protected INbuCurrencyService _nbuCurrencyService;

        private CommandsProvider _commandsProvider;

        public Controller(INbuCurrencyService nbuCurrencyService)
        {
            _nbuCurrencyService = nbuCurrencyService ?? throw new ArgumentNullException(nameof(nbuCurrencyService));

            _commandsProvider = new CommandsProvider("Commands\\Commands.json");
        }

        public MainCommands? MainMenu()
        {
            var menuCommands = _commandsProvider.GetMainMenuCommands();
            return menuCommands;
        }

        public NbuCurrencyDTO Currency(string? literalCurrencyCode, DateTime exchangeDate)
        {
            if (literalCurrencyCode == null) { throw new ArgumentNullException(nameof(literalCurrencyCode)); }
            if (exchangeDate == null) { throw new ArgumentNullException(nameof(exchangeDate)); }

            return _nbuCurrencyService.GetCurrency(literalCurrencyCode, exchangeDate);
        }

        public List<NbuCurrencyDTO> Currencies()
        {
            return _nbuCurrencyService.GetAllCurrenciesAsync();
        }

        private DateTime ConvertStrToDateTime(string strDate)
        {
            return DateTime.ParseExact(strDate, "dd.MM.yyyy", CultureInfo.InvariantCulture);
        }
    }
}
