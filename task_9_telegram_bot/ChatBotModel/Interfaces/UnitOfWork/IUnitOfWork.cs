using ChatBotModel.Interfaces.Repositories;
using ChatBotModel.Model;

namespace ChatBotModel.Interfaces.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        ICurrencyRepository<NbuCurrency>? NbuCurrencies { get; }
    }
}
