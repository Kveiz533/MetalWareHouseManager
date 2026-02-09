using MSM.Infrastructure.Persistence.Entities;

namespace MSM.Infrastructure.Persistence.FilterExtensions;

public static class RollEntityFilterExtensions
{
    public static IQueryable<RollEntity> FilterById(this IQueryable<RollEntity> query, Guid? id)
    {
        return id.HasValue 
            ? query.Where(x => x.Id == id.Value) 
            : query;
    }

    public static IQueryable<RollEntity> FilterByWeight(this IQueryable<RollEntity> query, double? min, double? max)
    {
        if (min.HasValue) query = query.Where(x => x.Weight >= min.Value);
        if (max.HasValue) query = query.Where(x => x.Weight <= max.Value);
        return query;
    }

    public static IQueryable<RollEntity> FilterByLength(this IQueryable<RollEntity> query, double? min, double? max)
    {
        if (min.HasValue) query = query.Where(x => x.Length >= min.Value);
        if (max.HasValue) query = query.Where(x => x.Length <= max.Value);
        return query;
    }

    public static IQueryable<RollEntity> FilterByDateAdded(this IQueryable<RollEntity> query, DateTimeOffset? from, DateTimeOffset? to)
    {
        if (from.HasValue) query = query.Where(x => x.DateAdded >= from.Value);
        if (to.HasValue) query = query.Where(x => x.DateAdded <= to.Value);
        return query;
    }

    public static IQueryable<RollEntity> FilterByDateRemoved(this IQueryable<RollEntity> query, DateTimeOffset? from, DateTimeOffset? to)
    {
        if (from.HasValue) query = query.Where(x => x.DateRemoved.HasValue && x.DateRemoved >= from.Value);
        if (to.HasValue) query = query.Where(x => x.DateRemoved.HasValue && x.DateRemoved <= to.Value);
        return query;
    }
}