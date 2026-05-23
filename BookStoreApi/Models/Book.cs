using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Book title is required.")]
    [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author ID is required.")]
    public int AuthorId { get; set; }

    [Range(1000, 2100, ErrorMessage = "Please enter a valid publication year.")]
    public int PublicationYear { get; set; }
}