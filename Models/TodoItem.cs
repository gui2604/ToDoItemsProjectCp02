using System.ComponentModel.DataAnnotations;

namespace EfOracleCrud.Api.Models;

public class TodoItem
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public bool IsDone { get; set; } = false;

    // FK
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
