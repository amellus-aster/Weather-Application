using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using MyWeatherApplication.Application;
using MyWeatherApplication.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using MyWeatherApplication.Infrastructure.Jwt;
using System.Text;
using Serilog;
using Scalar.AspNetCore;
using MyWeatherApplication.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Serilog.Formatting.Compact;
using Prometheus; 

var builder = WebApplication.CreateBuilder(args);

//clear logging provider 
builder.Logging.ClearProviders();
//Serilog Set up 
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Host.UseSerilog((context, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console(new CompactJsonFormatter()));
//add rate limit service
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromSeconds(10);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});
//add authentication and jwt bearer services 
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings!.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
    };
});
//add  services
builder.Services.AddControllers();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();

//add openapi and swagger to explore the api 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
var app = builder.Build();
//use middlewares
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
//use UseHttpsRedirection to must use https
app.UseHttpsRedirection();
//use IP logging middleware
app.UseMiddleware<IPLoggingMiddleware>();
//use author middleware
app.UseAuthentication();
app.UseAuthorization();
//use rate
app.UseRateLimiter();
app.UseHttpMetrics(); // Tự động đếm số request, mã trạng thái HTTP, thời gian phản hồi
app.MapMetrics();     // Mở endpoint GET /metrics cho Prometheus vào lấy số liệu
//map controller with retelimiting fixed
app.MapControllers().RequireRateLimiting("fixed");
//map health check
app.MapHealthChecks("/health");
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}
app.Run();
