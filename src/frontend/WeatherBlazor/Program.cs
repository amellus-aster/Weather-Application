using WeatherBlazor.Components;
using Blazored.LocalStorage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddHealthChecks();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
var backendUrl = Environment.GetEnvironmentVariable("BackendApiUrl") 
                 ?? builder.Configuration["BackendApiUrl"];
builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri(backendUrl) 
});
builder.Services.AddScoped<SearchViewModel>(); 
builder.Services.AddScoped<WeatherService>(); 
builder.Services.AddScoped<RegisterViewModel>();
builder.Services.AddScoped<IdentityService>();  
builder.Services.AddScoped<LoginViewModel>(); 
builder.Services.AddScoped<WeatherIconHelper>(); 
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapHealthChecks("/health");
app.Run();
