using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BookStoreApi.Models;

public class Author
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Author name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    // JsonIgnore prevents infinite loops during JSON serialization
    [JsonIgnore]
    public List<Book> Books { get; set; } = new();
}