using System.Text;
using TelegramBotCore.Interfaces;
using TelegramBotCore.Commands;
using TelegramBotCore.DTO;
using TelegramBotCore.Views;

namespace TelegramBotCore.Services
{
    public class ViewService : IViewService
    {
        public string? GetResultCommand(CommandsEnum command, object model)
        {
            var content = GetContentFromCommand(command, model);
            return content?.ToString() ?? string.Empty;
        }

        private StringBuilder? GetContentFromCommand(CommandsEnum command, object model)
        {
            StringBuilder? result = null;

            switch (command)
            {
                case CommandsEnum.Start:
                    result = View.GetStartMessage(model as MainCommands);
                    break;
                case CommandsEnum.ListCommands:
                    result = View.GetMainMenu(model as MainCommands);
                    break;
                case CommandsEnum.Currencies:
                    result = View.GetListCurrencies(model as List<NbuCurrencyDTO>);
                    break;
                case CommandsEnum.Rate:
                    result = View.GetCurrency(model as NbuCurrencyDTO);
                    break;
            }

            return result;
        }
    }
}
