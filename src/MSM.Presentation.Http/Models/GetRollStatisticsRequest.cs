using System.ComponentModel.DataAnnotations;

namespace MSM.Presentation.Http.Models;

public sealed class GetRollStatisticsRequest
{
    [Required]
    public DateTimeOffset DateFrom { get; set; }
    
    [Required]
    public DateTimeOffset DateTo { get; set; }
}