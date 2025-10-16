# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/adapters/primary/ContratacaoService.API/ContratacaoService.API.csproj", "src/adapters/primary/ContratacaoService.API/"]
COPY ["src/core/ContratacaoService.Application/ContratacaoService.Application.csproj", "src/core/ContratacaoService.Application/"]
COPY ["src/core/ContratacaoService.Domain/ContratacaoService.Domain.csproj", "src/core/ContratacaoService.Domain/"]
COPY ["src/adapters/secondary/ContratacaoService.Infra.Data/ContratacaoService.Infra.Data.csproj", "src/adapters/secondary/ContratacaoService.Infra.Data/"]
COPY ["src/adapters/secondary/ContratacaoService.Infra.IOC/ContratacaoService.Infra.IOC.csproj", "src/adapters/secondary/ContratacaoService.Infra.IOC/"]
COPY ["src/adapters/secondary/ContratacaoService.Infra.Messaging/ContratacaoService.Infra.Messaging.csproj", "src/adapters/secondary/ContratacaoService.Infra.Messaging/"]

# Restore dependencies
RUN dotnet restore "src/adapters/primary/ContratacaoService.API/ContratacaoService.API.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/src/adapters/primary/ContratacaoService.API"
RUN dotnet build "ContratacaoService.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "ContratacaoService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 80

# Set environment variables
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

# Start the application
ENTRYPOINT ["dotnet", "ContratacaoService.API.dll"]
