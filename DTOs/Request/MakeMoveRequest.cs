using System.ComponentModel.DataAnnotations;

public class MakeMoveRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Move { get; set; } = string.Empty;
}