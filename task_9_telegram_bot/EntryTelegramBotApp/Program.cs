using TelegramBotApp;

var builder = TelegramBot.CreateBuilder();
var telegramBot = builder.Build();
telegramBot.RunChatBotApp();

Console.ReadLine();