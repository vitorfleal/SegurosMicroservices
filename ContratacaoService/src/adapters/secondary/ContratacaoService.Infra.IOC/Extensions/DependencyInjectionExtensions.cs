using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ContratacaoService.Application.Interfaces;
using ContratacaoService.Domain.Ports.Repositories;
using ContratacaoService.Domain.Ports.Services;
using ContratacaoService.Infra.Data.Contexts;
using ContratacaoService.Infra.Data.Repositories;
using ContratacaoService.Infra.RabbitMQ.Services;

namespace ContratacaoService.Infra.IOC.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ContratacaoDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Message Services
        services.AddHostedService<RabbitMQMessageConsumer>();
        services.AddSingleton<IPropostaStatusService, RabbitMQPropostaStatusService>();

        // Repositories
        services.AddScoped<IContratacaoRepository, ContratacaoRepository>();

        // Services
        services.AddScoped<IContratacaoService, Application.UseCases.ContratacaoService>();

        return services;
    }
}
