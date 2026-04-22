using System.ComponentModel.DataAnnotations;

public class JoinGameRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}