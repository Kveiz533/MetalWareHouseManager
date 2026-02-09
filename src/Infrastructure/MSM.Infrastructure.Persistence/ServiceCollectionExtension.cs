using Microsoft.Extensions.DependencyInjection;
using MSM.Application.Abstractions;
using MSM.Application.Abstractions.Repositories;
using MSM.Infrastructure.Persistence.Repositories;

namespace MSM.Infrastructure.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection collection)
    {
        collection.AddScoped<IRollsRepository, RollsRepository>();
        
        collection.AddScoped<IPersistenceContext, PersistenceContext>();
        
        return collection;
    }
}
