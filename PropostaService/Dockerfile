# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/adapters/primary/PropostaService.API/PropostaService.API.csproj", "src/adapters/primary/PropostaService.API/"]
COPY ["src/core/PropostaService.Application/PropostaService.Application.csproj", "src/core/PropostaService.Application/"]
COPY ["src/core/PropostaService.Domain/PropostaService.Domain.csproj", "src/core/PropostaService.Domain/"]
COPY ["src/adapters/secondary/PropostaService.Infra.Data/PropostaService.Infra.Data.csproj", "src/adapters/secondary/PropostaService.Infra.Data/"]
COPY ["src/adapters/secondary/PropostaService.Infra.IOC/PropostaService.Infra.IOC.csproj", "src/adapters/secondary/PropostaService.Infra.IOC/"]
COPY ["src/adapters/secondary/PropostaService.Infra.Messaging/PropostaService.Infra.Messaging.csproj", "src/adapters/secondary/PropostaService.Infra.Messaging/"]

# Restore dependencies
RUN dotnet restore "src/adapters/primary/PropostaService.API/PropostaService.API.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/src/adapters/primary/PropostaService.API"
RUN dotnet build "PropostaService.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "PropostaService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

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
ENTRYPOINT ["dotnet", "PropostaService.API.dll"]
