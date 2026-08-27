using System.Text.Json;
using Microsoft.JSInterop;

namespace EventEaseApp.Services;

// Wrapper su localStorage: isola l'interop JS dal resto dei servizi (RNF05).
public class JsonLocalStorageService : IJsonLocalStorageService
{
    private readonly IJSRuntime _jsRuntime;

    public JsonLocalStorageService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<T?> ReadAsync<T>(string key)
    {
        var json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", key);

        if (string.IsNullOrWhiteSpace(json))
        {
            return default;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(json);
        }
        catch (JsonException)
        {
            // JSON corrotto: si riparte da uno stato vuoto/di esempio invece di bloccare l'app.
            return default;
        }
    }

    public async Task<bool> WriteAsync<T>(string key, T value)
    {
        try
        {
            var json = JsonSerializer.Serialize(value);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", key, json);
            return true;
        }
        catch (JSException ex)
        {
            // Es. quota di localStorage superata: si segnala l'errore invece di propagare un'eccezione non gestita.
            Console.Error.WriteLine($"Impossibile salvare i dati in locale: {ex.Message}");
            return false;
        }
    }
}
