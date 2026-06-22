using System.Text.Json;

namespace TelegramBotCore.Commands
{
    public class CommandsProvider
    {
        private string _fileNameCommandsJson;
        private MainCommands? _mainMenuCommands;
        public CommandsProvider(string fileNameCommandsJson)
        {
            _fileNameCommandsJson = fileNameCommandsJson ?? throw new ArgumentNullException(nameof(fileNameCommandsJson));
        }

        public MainCommands? GetMainMenuCommands()
        {
            return DeserializeMenuCommands();
        }

        private MainCommands? DeserializeMenuCommands()
        {
            using FileStream openStream = File.OpenRead(_fileNameCommandsJson);
            return JsonSerializer.DeserializeAsync<MainCommands>(openStream).Result;
        }
    }
}
