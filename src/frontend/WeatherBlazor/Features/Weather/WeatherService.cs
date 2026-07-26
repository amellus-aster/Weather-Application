using System.Net;
using MyWeatherApplication.Application.DTOs;
using WeatherBlazor.Common;
using Microsoft.AspNetCore.WebUtilities;
using Blazored.LocalStorage;
public class WeatherService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _local;
    public WeatherService(HttpClient httpClient, ILocalStorageService local)
    {
        _httpClient = httpClient;
        _local = local;
    }
    public async Task<Result<CurrentWeatherDto>> GetCurrentWeatherData(string location)
    {
        try
        {
            var queryParams = new Dictionary<string, string?> {
                {"location", location}
            };
            var urlWithQuery = QueryHelpers.AddQueryString("/api/weather/current", queryParams);
            using var request = new HttpRequestMessage(HttpMethod.Get, urlWithQuery);
            string? token = await _local.GetItemAsync<string>("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Add("Authorization", $"Bearer {token}");
            }
            else
            {
                return Result<CurrentWeatherDto>.Failure("not logged in");
            }

            var response = await _httpClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<CurrentWeatherDto>();
                return Result<CurrentWeatherDto>.Success(data!);
            }
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return Result<CurrentWeatherDto>.Failure("Unauthorized access. Please check your token.");
            }
            string error = await response.Content.ReadAsStringAsync();
            return Result<CurrentWeatherDto>.Failure(error);
        }
        catch (Exception ex)
        {
            return Result<CurrentWeatherDto>.Failure(ex.Message);
        }

    }
    public async Task<Result<ForecastWeatherDto>> GetForecastWeatherData(string location)
    {
        try
        {
            var queryParams = new Dictionary<string, string?> {
                {"location", location}
            };
            var urlWithQuery = QueryHelpers.AddQueryString("/api/weather/forecast", queryParams);
            using var request = new HttpRequestMessage(HttpMethod.Get, urlWithQuery);
            string? token = await _local.GetItemAsync<string>("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Add("Authorization", $"Bearer {token}");
            }
            else
            {
                return Result<ForecastWeatherDto>.Failure("not logged in");
            }
            var response = await _httpClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<ForecastWeatherDto>();
                return Result<ForecastWeatherDto>.Success(data!);
            }
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return Result<ForecastWeatherDto>.Failure("Unauthorized access. Please check your token.");
            }
            string error = await response.Content.ReadAsStringAsync();
            return Result<ForecastWeatherDto>.Failure(error);
        }
        catch (Exception ex)
        {
            return Result<ForecastWeatherDto>.Failure(ex.Message);
        }

    }
}