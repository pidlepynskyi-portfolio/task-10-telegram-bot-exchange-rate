using ChatBotModel.Interfaces.UnitOfWork;
using ChatBotModel.Interfaces.DataSource;
using ChatBotModel.Model;
using ChatBotModel.Services.DataSource;
using ChatBotModel.Services.UnitOfWork;
using Communication.Interfaces;
using Communication.Services;
using Microsoft.Extensions.DependencyInjection;
using TelegramBotCore.Interfaces;
using TelegramBotCore.Services;

namespace TelegramBotApp
{
    public class TelegramBotBuilder
    {
        public ServiceCollection Services { get; private set; }

        public TelegramBotBuilder()
        {
            Initialize();
        }

        private void Initialize()
        {
            Services = new ServiceCollection();
            Services.AddHttpClient();
            Services.AddSingleton<IBankApiSevice<NbuCurrency>, NbuApiService>();
            Services.AddSingleton<IUnitOfWork, HttpClientUnitOfWork>();
            Services.AddSingleton<IConsoleCommunication, ConsoleCommunication>();
            Services.AddSingleton<IViewService, ViewService>();
            Services.AddSingleton<INbuCurrencyService, NbuCurrencyService>();
        }

        public TelegramBot Build()
        {
            var serviceProvider = Services.BuildServiceProvider();
            var viewService = serviceProvider.GetService<IViewService>();
            var nbuCurrencyService = serviceProvider.GetService<INbuCurrencyService>();
            var consoleCommunication = serviceProvider.GetService<IConsoleCommunication>();
            //var chatBotManager = new ChatBotManager(viewService, nbuCurrencyService);
            var chatBotManager = new TelegramBotManager(viewService, nbuCurrencyService, consoleCommunication);
            //var controller = new Controller(viewService, nbuCurrencyService);

            return new TelegramBot(chatBotManager);
        }
    }
}
