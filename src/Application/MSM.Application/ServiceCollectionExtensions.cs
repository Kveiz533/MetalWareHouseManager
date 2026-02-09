using Microsoft.Extensions.DependencyInjection;
using MSM.Application.Contracts.Rolls;
using MSM.Application.Contracts.Statistics;
using MSM.Application.Services;

namespace MSM.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<IRollsService, RollsService>();
        collection.AddScoped<IStatisticsService, StatisticsService>();

        return collection;
    }
}