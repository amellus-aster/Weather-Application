using Microsoft.AspNetCore.Components.Web;
public class RegisterViewModel
{
    public bool IsOpen { get; set; }
    public string? UserName { get; set; }
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public event Action? OnNotifyChange;
    private readonly IdentityService _identityService;
    public string? Error { get; set; }
    public string? Alert { get; set; }
    public RegisterViewModel(IdentityService identityService)
    {
        _identityService = identityService;
    }
    public void OpenWindow()
    {
        UserName = null;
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
            Console.WriteLine(2);
            await RegisterUserAsync();

        }
    }
    public async Task RegisterUserAsync()
    {
        var result = await _identityService.RegisterAsync(UserName, Email, Password);
        if (result.IsSuccess)
        {
          
            CloseWindow();
            await AlertRegister(); 
            return;
        }
        Error = result.Error;
    }
    private async Task AlertRegister()
    {
        Alert = "Register Successfully";
        OnNotifyChange?.Invoke();
        await Task.Delay(2000);
        Alert = null;
        OnNotifyChange?.Invoke();
    }
}