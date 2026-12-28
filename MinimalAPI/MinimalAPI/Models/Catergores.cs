using System.ComponentModel.DataAnnotations;

namespace MinimalAPI.Models;

public class Catergores
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [MinLength(3, ErrorMessage = "Name should be minimum 3 characters")]
    [MaxLength(4, ErrorMessage = "Name should be maximum 4 characters")]
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
}
