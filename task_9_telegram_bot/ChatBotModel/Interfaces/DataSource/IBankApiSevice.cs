namespace ChatBotModel.Interfaces.DataSource
{
    public interface IBankApiSevice<T> where T : class
    {
        Task SendAsync(HttpClient? httpClient, string? strUrl);
        Task<IQueryable<T>> GetFromJsonAsync();
    }
}
