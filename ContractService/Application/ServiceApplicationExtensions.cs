using Application.Services;
using Domain.Ports.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ServiceApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddTransient<IContractService, ContractServiceManager>();

        return services;
    }
}
