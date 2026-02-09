using System.ComponentModel.DataAnnotations;

namespace MSM.Presentation.Http.Models;


public sealed class AddRollRequest
{
    [Required]
    [Range(0.01, 100_000.0)]
    public double? Length { get; set; }
    
    [Required]
    [Range(0.001, 1_000_000.0)]
    public double? Weight { get; set; }
}