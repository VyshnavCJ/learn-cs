using System.ComponentModel.DataAnnotations;

public class CategoriesDTO
{
    [Required(ErrorMessage = "Name is required")]
    [MinLength(3, ErrorMessage = "Name should be minimum 3 characters")]
    [MaxLength(4, ErrorMessage = "Name should be maximum 4 characters")]
    public required string Name { get; set; }
}
