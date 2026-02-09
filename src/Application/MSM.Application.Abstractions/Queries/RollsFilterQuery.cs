using SourceKit.Generators.Builder.Annotations;

namespace MSM.Application.Abstractions.Queries;

[GenerateBuilder]
public sealed partial record RollsFilterQuery(
    Guid? Id,

    double? MinWeight,
    double? MaxWeight,
    
    double? MinLength,
    double? MaxLength,

    DateTimeOffset? DateAddedFrom,
    DateTimeOffset? DateAddedTo,
    
    DateTimeOffset? DateRemovedFrom,
    DateTimeOffset? DateRemovedTo
);