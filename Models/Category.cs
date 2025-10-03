using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EfOracleCrud.Api.Models;

public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public List<TodoItem> Todos { get; set; } = new();
}
