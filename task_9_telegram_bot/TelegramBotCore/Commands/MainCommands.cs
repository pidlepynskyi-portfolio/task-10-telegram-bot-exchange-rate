using System.Text.RegularExpressions;

namespace TelegramBotCore.Commands
{
    public class MainCommands
    {
        public char StartChar { get; }
        public Dictionary<string, CommandsEnum> Commands { get; }

        public MainCommands(char startChar, Dictionary<string, CommandsEnum> commands)
        {
            StartChar = startChar;
            Commands = commands;
        }

        public bool IsCommand(string command)
        {
            if (!Regex.IsMatch(command!, $@"^{StartChar}[\w]+$"))
                return false;

            var findedComand = FindCommand(command);
            if (String.IsNullOrEmpty(findedComand))
                return false;

            return true;
        }

        public CommandsEnum GetCommand(string command)
        {
            var findedComand = FindCommand(command);
            if (String.IsNullOrEmpty(findedComand))
                throw new InvalidOperationException("Command not found");

            return Commands[findedComand];
        }

        private string FindCommand(string inputCommand)
        {
            string resultString = String.Empty;
            var parseCommand = inputCommand?.TrimStart(StartChar);

            foreach (var item in Commands)
            {
                if (parseCommand!.ToLower() == item.Key.ToLower())
                {
                    resultString = item.Key;
                }
            }

            return resultString;
        }
    }
}
