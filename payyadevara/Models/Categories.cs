using System.ComponentModel.DataAnnotations;

namespace payyadevara.Models;

public class Categories
{
    [Key]
    public int CategoryID { get; set; }

    [Required, StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<Products> Products { get; set; } = new List<Products>();
}