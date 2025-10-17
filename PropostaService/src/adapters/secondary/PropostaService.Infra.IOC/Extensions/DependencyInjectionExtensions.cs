using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Application.Interfaces;
using PropostaService.Domain.Ports.Repositories;
using PropostaService.Infra.Data.Contexts;
using PropostaService.Infra.Data.Repositories;
using PropostaService.Infra.RabbitMQ.Services;
using PropostaService.Domain.Ports.Services;

namespace PropostaService.Infra.IOC.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<PropostaDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IPropostaRepository, PropostaRepository>();

        // Message Services
        services.AddSingleton<IMessagePublisher, RabbitMQMessagePublisher>();
        services.AddSingleton<RabbitMQContratacaoCommandPublisher>();
        services.AddHostedService<RabbitMQCommandConsumer>();

        // Services
        services.AddScoped<IPropostaService, Application.UseCases.PropostaService>();

        return services;
    }
}

