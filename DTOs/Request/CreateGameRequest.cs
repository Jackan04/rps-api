using System.ComponentModel.DataAnnotations;

public class CreateGameRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;
}