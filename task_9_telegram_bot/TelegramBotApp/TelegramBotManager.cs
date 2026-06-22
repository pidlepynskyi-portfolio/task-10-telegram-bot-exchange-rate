using System.Globalization;
using System.Text.RegularExpressions;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types;
using Telegram.Bot;
using TelegramBotCore.Commands;
using TelegramBotCore.Controllerds;
using TelegramBotCore.Interfaces;
using Communication.Interfaces;

namespace TelegramBotApp
{
    public class TelegramBotManager
    {
        private Controller _controller;
        private TelegramBotClient _botClient;
        private IViewService _viewService;
        private INbuCurrencyService _nbuCurrencyService;
        private IConsoleCommunication _consoleCommunication;
        private bool _isExecutingCommandRate = false;
        private string? _codeCurrencyRate = String.Empty;
        private string? _exchangeDateRate = String.Empty;

        private ReplyKeyboardMarkup _replyKeyboardMarkup = new(new[]
        {
            new KeyboardButton(text: "/Rate"),
            new KeyboardButton(text: "/Currencies")
        })
        { ResizeKeyboard = true };

        private InlineKeyboardMarkup _inlineKeyboardButton = new(new[]
        {
            new InlineKeyboardButton("Cancel command") { CallbackData = "/listCommands"}
        });

        public TelegramBotManager() { }
        public TelegramBotManager(IViewService viewService, INbuCurrencyService nbuCurrencyService, IConsoleCommunication consoleCommunication)
        {
            _viewService = viewService ?? throw new ArgumentNullException(nameof(viewService));
            _nbuCurrencyService = nbuCurrencyService ?? throw new ArgumentNullException(nameof(nbuCurrencyService));
            _consoleCommunication = consoleCommunication ?? throw new ArgumentNullException(nameof(consoleCommunication));
            _controller = new Controller(nbuCurrencyService);

            _botClient = new TelegramBotClient("6797634176:AAHANDXcO2tYtgWz8OpzMufJtNLulFz4Wxk");
        }

        public void Run()
        {
            _botClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                pollingErrorHandler: HandlePollingErrorAsync
            );
        }

        public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            if (update.Type == UpdateType.CallbackQuery)
            {
                await OnClickCancelInlineButton(update.CallbackQuery, botClient);
            }
            if (update.Message is not { } message)
                return;
            if (message.Text is not { } messageText)
                return;

            var chatId = message.Chat.Id;

            _consoleCommunication.SendTextLine($"Received a '{messageText}' message in chat {chatId}.");


            if (_isExecutingCommandRate)
            {
                if (String.IsNullOrEmpty(_codeCurrencyRate))
                {
                    await HandleRequestToTypeCodeCurrency(messageText, botClient, chatId);
                    return;
                }

                if (String.IsNullOrEmpty(_exchangeDateRate))
                {
                    await HandleRequestTypeDateForCurrency(messageText, botClient, chatId);
                    return;
                }
            }

            await ExecuteCommand(messageText, botClient, chatId);
        }

        public Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            var ErrorMessage = exception switch
            {
                ApiRequestException apiRequestException
                    => $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
                _ => exception.ToString()
            };

            _consoleCommunication.SendTextLineColor(ErrorMessage, ConsoleColor.Red);

            return Task.CompletedTask;
        }


        private async Task ExecuteCommand(string messageText, ITelegramBotClient botClient, long chatId)
        {
            object? viewModel;
            string strResult = String.Empty;

            var menuCommands = _controller.MainMenu();
            if (!menuCommands!.IsCommand(messageText))
            {
                await botClient.SendTextMessageAsync(
                    chatId,
                    "Command not found",
                    replyMarkup: _replyKeyboardMarkup);
                _consoleCommunication.SendTextLineColor("WARNING: Command not found", ConsoleColor.Yellow);
                return;
            }

            CommandsEnum command = menuCommands.GetCommand(messageText);

            switch (command)
            {
                case CommandsEnum.Start:
                case CommandsEnum.ListCommands:
                    viewModel = menuCommands;
                    strResult = _viewService.GetResultCommand(command, viewModel);
                    await botClient.SendTextMessageAsync(
                        chatId: chatId,
                        text: strResult,
                        parseMode: ParseMode.Html,
                        replyMarkup: _replyKeyboardMarkup);
                    break;
                case CommandsEnum.Rate:
                    strResult = "Введіть літерний код валюти:";
                    _isExecutingCommandRate = true;
                    await botClient.SendTextMessageAsync(
                        chatId: chatId,
                        text: strResult,
                        parseMode: ParseMode.Html,
                        replyMarkup: _inlineKeyboardButton);
                    break;
                case CommandsEnum.Currencies:
                    viewModel = _controller.Currencies();
                    strResult = _viewService.GetResultCommand(command, viewModel);
                    await botClient.SendTextMessageAsync(
                        chatId: chatId,
                        text: strResult,
                        parseMode: ParseMode.Html,
                        replyMarkup: _replyKeyboardMarkup);
                    break;
            }
        }

        private DateTime ConvertStrToDateTime(string strExchangeDate)
        {
            return DateTime.ParseExact(strExchangeDate, "dd.MM.yyyy", CultureInfo.InvariantCulture);
        }

        private async Task HandleRequestToTypeCodeCurrency(string messageText, ITelegramBotClient botClient, long chatId)
        {
            if (!IsCodeCurrencyValid(messageText))
            {
                string warningMessage = "Невірно введений літерний код валюти або код не входить в список доступних валют!\nБудь ласка введіть правильний літерний код";
                await botClient.SendTextMessageAsync(
                    chatId,
                    warningMessage,
                    replyMarkup: _inlineKeyboardButton);
                _consoleCommunication.SendTextLineColor($"WARNING: {warningMessage}", ConsoleColor.Yellow);
                return;
            }

            _codeCurrencyRate = messageText;
            await botClient.SendTextMessageAsync(
                chatId,
                "Введіть дату обміну валют у форматі \"dd.MM.yyyy\"",
                replyMarkup: _inlineKeyboardButton);
            return;
        }

        private async Task HandleRequestTypeDateForCurrency(string messageText, ITelegramBotClient botClient, long chatId)
        {
            if (!IsValidExchangeDate(messageText))
            {
                string warningMessage = "Не вірно введено дату.\nБудь ласка введіть правильно дату у форматі \"dd.MM.yyyy\"";
                await botClient.SendTextMessageAsync(
                    chatId,
                    warningMessage,
                    replyMarkup: _inlineKeyboardButton);
                _consoleCommunication.SendTextLineColor($"WARNING: {warningMessage}", ConsoleColor.Yellow);
                return;
            }

            _exchangeDateRate = messageText;
            var viewModel = _controller.Currency(_codeCurrencyRate, ConvertStrToDateTime(_exchangeDateRate));
            var strResult = _viewService.GetResultCommand(CommandsEnum.Rate, viewModel);
            await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: strResult,
                parseMode: ParseMode.Html,
                replyMarkup: _replyKeyboardMarkup);

            _isExecutingCommandRate = false;
            _codeCurrencyRate = String.Empty;
            _exchangeDateRate = String.Empty;
        }

        private bool IsValidExchangeDate(string strExchangeDate)
        {
            DateTime dateTime;
            if (!Regex.IsMatch(strExchangeDate, @"^[0-3][0-9].[0-1][0-9].[1-2][0-9]{3}$"))
                return false;

            if (!DateTime.TryParseExact(strExchangeDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                return false;

            return true;
        }

        private bool IsCodeCurrencyValid(string codeCurrency)
        {
            int tempCodeCurrency;
            if (!Regex.IsMatch(codeCurrency, @"^[A-Za-z]{3}$"))
                return false;

            if (!IsFindCurrencyCode(codeCurrency))
                return false;

            return true;
        }

        private bool IsFindCurrencyCode(string code)
        {
            var currencies = _controller.Currencies();
            foreach (var currency in currencies)
            {
                if (currency.LetterCurrencyCode?.ToUpper() == code.ToUpper())
                {
                    return true;
                }
            }

            return false;
        }

        private async Task OnClickCancelInlineButton(CallbackQuery callbackQuery, ITelegramBotClient botClient)
        {
            var chatId = callbackQuery.Message.Chat.Id;
            var pressedButtonId = callbackQuery.Data;
            _isExecutingCommandRate = false;
            _codeCurrencyRate = String.Empty;
            _exchangeDateRate = String.Empty;
            _consoleCommunication.SendTextLine($"Pressed inline button command '{pressedButtonId}' in chat {chatId}.");
            await ExecuteCommand(pressedButtonId, botClient, chatId);
        }
    }
}