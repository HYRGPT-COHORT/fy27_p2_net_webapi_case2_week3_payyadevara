using System.ComponentModel.DataAnnotations;

namespace payyadevara.Models;

public class Users
{
    [Key]
    public int UserID { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Mobile { get; set; } = string.Empty;

    public ICollection<CartItems> CartItems { get; set; } = new List<CartItems>();
    public ICollection<Orders> Orders { get; set; } = new List<Orders>();
}