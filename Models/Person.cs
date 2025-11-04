using System.ComponentModel.DataAnnotations;

namespace razor_simple_app.Models;

public class Person
{
    public int Id { get; set; }
    public string? Name { get; set; }

    [Range(0, 150)]
    public int Age { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
