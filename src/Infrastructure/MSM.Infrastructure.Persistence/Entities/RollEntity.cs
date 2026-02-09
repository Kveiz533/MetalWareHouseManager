using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSM.Infrastructure.Persistence.Entities;

[Table("Rolls")] 
public sealed class RollEntity
{
    [Key]
    public Guid Id { get; set; }
    
    public double Length { get; set; }
    
    public double Weight { get; set; }
    
    public DateTimeOffset DateAdded { get; set; }
    
    public DateTimeOffset? DateRemoved {  get; set; }
}