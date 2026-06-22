using ChatBotModel.Model;
using System.Linq.Expressions;

namespace ChatBotModel.Interfaces.Repositories
{
    public interface ICurrencyRepository<T> where T : class
    {
        Task<TResult>? GetWithProjectionAsync<TResult>(string? literalCurrencyCode, DateTime exchangeDate, Expression<Func<NbuCurrency, TResult>> selector);
        Task<List<TResult>>? GetAllWithProjectionAsync<TResult>(Expression<Func<NbuCurrency, TResult>> selector);
    }
}
