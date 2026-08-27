namespace EventEaseApp.Services;

public interface IJsonLocalStorageService
{
    Task<T?> ReadAsync<T>(string key);
    Task<bool> WriteAsync<T>(string key, T value);
}
