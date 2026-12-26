FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/frontend/WeatherBlazor/WeatherBlazor.csproj", "src/frontend/WeatherBlazor/"]
RUN dotnet restore "src/frontend/WeatherBlazor/WeatherBlazor.csproj"

COPY . . 
WORKDIR "/src/src/frontend/WeatherBlazor"
RUN dotnet publish "WeatherBlazor.csproj" -c Release -o /app/publish /p:UseAppHost=false


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime 
WORKDIR /app
EXPOSE 8080 
COPY --from=build /app/publish .
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
USER $APP_UID
ENTRYPOINT ["dotnet", "WeatherBlazor.dll"]