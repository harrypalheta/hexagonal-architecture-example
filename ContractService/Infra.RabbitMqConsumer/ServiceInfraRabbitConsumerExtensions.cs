using Domain.Dto;
using Infra.RabbitMqConsumer.Services;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infra.RabbitMqConsumer;

public static class ServiceInfraRabbitConsumerExtensions
{
    public static IServiceCollection AddRabbitMqConsumer(this IServiceCollection services, IConfiguration configuration)
    {
        var amqpUrl = configuration["amqp:url"] ?? "amqp://localhost:5672";
        var amqpUser = configuration["amqp:user"] ?? "guest";
        var amqpPassword = configuration["amqp:password"] ?? "guest";

        services.AddMassTransit(x =>
        {
            x.AddConsumer<ProposalContractConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(new Uri(amqpUrl), h =>
                {
                    h.Username(amqpUser);
                    h.Password(amqpPassword);
                });

                cfg.ReceiveEndpoint("proposal-queue", e =>
                {
                    e.ConfigureConsumer<ProposalContractConsumer>(context);
                });
            });
        });

        return services;
    }
}
