using System.ComponentModel.DataAnnotations;

public class JoinGameRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;
}