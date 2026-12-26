FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Stage 1 - Copy csproj and restore as distinct layers
COPY ["src/backend/WeatherAPI/WeatherAPI.csproj", "src/backend/WeatherAPI/"]
COPY ["src/backend/MyWeatherApplication.Domain/MyWeatherApplication.Domain.csproj", "src/backend/MyWeatherApplication.Domain/"]
COPY ["src/backend/MyWeatherApplication.Application/MyWeatherApplication.Application.csproj", "src/backend/MyWeatherApplication.Application/"]
COPY ["src/backend/MyWeatherApplication.Infrastructure/MyWeatherApplication.Infrastructure.csproj", "src/backend/MyWeatherApplication.Infrastructure/"]


RUN dotnet restore "src/backend/WeatherAPI/WeatherAPI.csproj"

COPY . . 
WORKDIR "/src/src/backend/WeatherAPI"
RUN dotnet publish "WeatherAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2 - Build runtime image

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
USER $APP_UID
ENTRYPOINT ["dotnet", "WeatherAPI.dll"]
