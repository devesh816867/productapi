
namespace ProductApi.Interfaces
{
    public interface ICacheService
    {
        Task<T?> GetOrCreateAsync<T>(
            string key, Func<Task<T>> getData);
        Task<T?> GetAsync<T>(String key);
        Task RemoveAsync(string Key);
        Task SetAsync<T>(string key, T value, TimeSpan expiry);
    }
}
