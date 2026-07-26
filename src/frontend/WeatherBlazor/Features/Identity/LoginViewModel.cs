using Microsoft.AspNetCore.Components.Web;
public class LoginViewModel
{
    public bool IsOpen { get; set; }
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public event Action? OnNotifyChange;
    public string? Error { get; set; }
    public bool IsLogged { get; set; }
    private readonly IdentityService _identityService;
    public LoginViewModel(IdentityService identityService)
    {
        _identityService = identityService;
    }
    public void OpenWindow()
    {
        Email = "";
        Password = "";
        IsOpen = true;
        Error = null;
        OnNotifyChange?.Invoke();
    }
    public void CloseWindow()
    {
        IsOpen = false;
        OnNotifyChange?.Invoke();
    }
    public async Task HandleKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Enter" && !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password))
        {
            await LoginUserAsync();
        }
    }
    public async Task LoginUserAsync()
    {
        var result = await _identityService.LoginAsync(Email, Password);
        if (result.IsSuccess)
        {
            CloseWindow();
            IsLogged = true;
        }
        else
        {
            Error = result.Error;
        }
        OnNotifyChange?.Invoke();

    }
}