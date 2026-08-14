using System.ComponentModel.DataAnnotations;

namespace payyadevara.DTO;

public class LoginDTO
{
    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "UserId must be a valid positive integer.")]
    public int UserId { get; set; }

    [Required]
    public string Pass { get; set; } = string.Empty;
}