namespace jumpstart.Web;

public class ApiServiceClient(HttpClient httpClient)
{
    public async Task<WeatherForecast[]> GetWeatherAsync(int maxItems = 10, CancellationToken cancellationToken = default)
    {
        List<WeatherForecast>? forecasts = null;

        await foreach (var forecast in httpClient.GetFromJsonAsAsyncEnumerable<WeatherForecast>("/weatherforecast", cancellationToken))
        {
            if (forecasts?.Count >= maxItems)
            {
                break;
            }
            if (forecast is not null)
            {
                forecasts ??= [];
                forecasts.Add(forecast);
            }
        }

        return forecasts?.ToArray() ?? [];
    }

    public async Task SaveCountAsync(int value, CancellationToken cancellationToken = default)
    {
        await httpClient.PostAsJsonAsync($"/counter?value={value}", new { }, cancellationToken);
    }
    
    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<int>("/counter", cancellationToken);
    }
}

public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
