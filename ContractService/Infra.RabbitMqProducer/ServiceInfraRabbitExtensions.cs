using Domain.Ports.Services;
using Infra.RabbitMqProducer.Services;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infra.RabbitMqProducer;

public static class ServiceInfraRabbitExtensions
{
    public static IServiceCollection AddRabbitMQService(this IServiceCollection services, IConfiguration config)
    {
        var url = Environment.GetEnvironmentVariable("ASPNET_ENVIRONMENT_AMQP_URL")
                      ?? config["amqp:url"];

        var user = Environment.GetEnvironmentVariable("ASPNET_ENVIRONMENT_AMQP_USER") ??
            config["amqp:user"];
        var pass = Environment.GetEnvironmentVariable("ASPNET_ENVIRONMENT_AMQP_PASSWORD") ??
            config["amqp:password"];

        services.AddMassTransit(busConfigurator =>
        {
            busConfigurator.UsingRabbitMq((context, configurator) =>
            {
                configurator.Host(new Uri(url!), host =>
                {
                    host.Username(user!);
                    host.Password(pass!);
                });

                configurator.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<IProposalProducer, ProposalProducer>();

        return services;
    }
}
