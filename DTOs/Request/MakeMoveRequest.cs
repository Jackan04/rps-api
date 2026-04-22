using System.ComponentModel.DataAnnotations;

public class MakeMoveRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Move { get; set; } = string.Empty;
}