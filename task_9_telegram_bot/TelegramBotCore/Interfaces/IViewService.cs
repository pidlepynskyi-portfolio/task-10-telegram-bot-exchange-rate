using TelegramBotCore.Commands;

namespace TelegramBotCore.Interfaces
{
    public interface IViewService
    {
        string? GetResultCommand(CommandsEnum command, object model);
    }
}
