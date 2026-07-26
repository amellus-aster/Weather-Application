using System.Text.Json;
using System.Text;
using WeatherBlazor.Features.Identity;
using MyWeatherApplication.Application.DTOs;
using Blazored.LocalStorage;
using WeatherBlazor.Common;

public class IdentityService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    public IdentityService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }
    public async Task<Result<AuthTokenDTO>> RegisterAsync(string? user, string email, string password)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/register");
            var registerObj = new
            {
                User = user,
                Email = email,
                Password = password
            };
            var jsonBody = JsonSerializer.Serialize(registerObj);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            var response = await _httpClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                return Result<AuthTokenDTO>.Success(default!); 
            }
            string error = await response.Content.ReadAsStringAsync(); 
            return Result<AuthTokenDTO>.Failure(error); 

        }
        catch (Exception ex)
        {
            return Result<AuthTokenDTO>.Failure(ex.Message); 
        }
    }
    public async Task<Result<AuthTokenDTO>> LoginAsync(string email, string password)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login");
            var loginObj = new
            {
                Email = email,
                Password = password
            };
            var jsonBody = JsonSerializer.Serialize(loginObj);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            var response = await _httpClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<AuthTokenDTO>();
                string accessToken = data!.AccessToken;
                Console.WriteLine(accessToken); 
                await _localStorage.SetItemAsync("access_token", accessToken);
                return Result<AuthTokenDTO>.Success(default!);
            }
            string error = await response.Content.ReadAsStringAsync();
            return Result<AuthTokenDTO>.Failure(error);

        }
        catch (Exception ex)
        {
            return Result<AuthTokenDTO>.Failure(ex.Message); 
        }
    }
}