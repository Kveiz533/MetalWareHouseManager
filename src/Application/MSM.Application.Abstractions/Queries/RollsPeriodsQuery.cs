using SourceKit.Generators.Builder.Annotations;

namespace MSM.Application.Abstractions.Queries;

[GenerateBuilder]
public sealed partial record RollsPeriodsQuery(
    DateTimeOffset? DateFrom, 
    DateTimeOffset? DateTo
    );