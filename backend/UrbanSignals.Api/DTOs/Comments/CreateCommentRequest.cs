
using System.ComponentModel.DataAnnotations;

namespace UrbanSignals.Api.DTOs.Comments;

public class CreateCommentRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(1500)]
    public string Body { get; set; } = string.Empty;
}
