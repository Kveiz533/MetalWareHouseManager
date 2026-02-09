using System.ComponentModel.DataAnnotations;

namespace MSM.Presentation.Http.Models;

public sealed class DeleteRollRequest
{
    [Required]
    public Guid Id { get; set; }
}