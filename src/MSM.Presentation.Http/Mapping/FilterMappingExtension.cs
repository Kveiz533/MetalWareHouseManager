using MSM.Application.Contracts.Rolls.Operations;
using MSM.Presentation.Http.Models;

namespace MSM.Presentation.Http.Mapping;

public static class FilterMappingExtension
{
    public static GetFilteredRolls.Request MapToApplicationRequest(this GetFilteredRollsRequest httpRequest)
    {
        return new GetFilteredRolls.Request(
            Id: httpRequest.Id,
            MaxWeight: httpRequest.MaxWeight,
            MinWeight: httpRequest.MinWeight,
            MaxLength: httpRequest.MaxLength,
            MinLength: httpRequest.MinLength,
            DateAddedFrom: httpRequest.DateAddedFrom,
            DateAddedTo: httpRequest.DateAddedTo,
            DateRemovedFrom: httpRequest.DateRemovedFrom,
            DateRemovedTo: httpRequest.DateRemovedTo
        );
    }
}
