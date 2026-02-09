namespace MSM.Presentation.Http.Models;

public sealed class GetFilteredRollsRequest
{
    public Guid? Id { get; set; }

    public double? MinWeight { get; set; } 
    public double? MaxWeight { get; set; }
    
    public double? MinLength { get; set; }
    public double? MaxLength { get; set; }

    public DateTimeOffset? DateAddedFrom { get; set; }
    public DateTimeOffset? DateAddedTo { get; set; }
    
    public DateTimeOffset? DateRemovedFrom { get; set; }
    public DateTimeOffset? DateRemovedTo { get; set; }
}