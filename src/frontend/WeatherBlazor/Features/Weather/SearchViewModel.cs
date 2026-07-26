using Microsoft.AspNetCore.Components.Web;
using MyWeatherApplication.Application.DTOs;

public class SearchViewModel
{
    public event Action? OnNotifyChange;
    public string Location { get; set; } = "";
    public string Mode { get; set; } = "Curr"; //Two mode: curr & fore
    public string curr = "Curr";
    public string fore = "Fore";
    public WeatherService _weatherService;
    public CurrentWeatherDto? CurrentWeatherData { get; private set; }
    public ForecastWeatherDto? ForecastWeatherData { get; private set; }
    public string? ErrorMessage { get; private set; }
    public bool IsLoading { get; set; }

    public SearchViewModel(WeatherService weatherService) => _weatherService = weatherService;

    public void NotifyStateChanged() => OnNotifyChange?.Invoke();

    public void SelectMode()
    {
        Mode = Mode == curr ? fore : curr;
    }
    public async Task HandleKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Enter" && !string.IsNullOrWhiteSpace(Location))
        {
            await FetchWeatherDataAsync();

        }
    }
    private async Task FetchWeatherDataAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        CurrentWeatherData = null;
        ForecastWeatherData = null;
        NotifyStateChanged();
        if (Mode == curr)
        {
            var currentData = await _weatherService.GetCurrentWeatherData(Location);
            if (currentData.IsSuccess)
            {
                CurrentWeatherData = currentData.Data;
            }
            else
            {
                if (currentData.Error == "Weather service unavailable: Response status code does not indicate success: 400 (Bad Request).")
                    ErrorMessage = "Location Not Found";
                else
                    ErrorMessage = currentData.Error;
            }
        }
        else if (Mode == fore)
        {
            var forecastWeather = await _weatherService.GetForecastWeatherData(Location);
            if (forecastWeather.IsSuccess)
            {
                ForecastWeatherData = forecastWeather.Data;
            }
            else
            {
                if (forecastWeather.Error == "Weather service unavailable: Response status code does not indicate success: 400 (Bad Request).")
                    ErrorMessage = "Location Not Found";
                else
                    ErrorMessage = "Oopps ...";
            }
        }
        IsLoading = false;
        Location = "";  
        NotifyStateChanged();
    }
}