using System.ComponentModel.DataAnnotations;

namespace APIinlamning1.Models;

public class Post
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User? User { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}