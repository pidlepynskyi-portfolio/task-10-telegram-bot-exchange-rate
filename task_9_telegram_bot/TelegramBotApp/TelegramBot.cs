namespace TelegramBotApp
{
    public class TelegramBot
    {
        private TelegramBotManager _manager;

        public TelegramBot(TelegramBotManager manager)
        {
            _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        }

        public void RunChatBotApp()
        {
            _manager.Run();
        }

        public static TelegramBotBuilder CreateBuilder()
        {
            return new TelegramBotBuilder();
        }
    }
}
