using EfOracleCrud.Api.Data;
using EfOracleCrud.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core + Oracle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleDb")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "API up ✔");

// ===== CATEGORIES CRUD =====
var cat = app.MapGroup("/api/categories");

cat.MapGet("/", async (AppDbContext db) =>
    await db.Categories.AsNoTracking().ToListAsync());

cat.MapGet("/{id:int}", async (int id, AppDbContext db) =>
{
    var entity = await db.Categories.FindAsync(id);
    return entity is null ? Results.NotFound() : Results.Ok(entity);
});

cat.MapPost("/", async (Category input, AppDbContext db) =>
{
    db.Categories.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/categories/{input.Id}", input);
});

cat.MapPut("/{id:int}", async (int id, Category input, AppDbContext db) =>
{
    var entity = await db.Categories.FindAsync(id);
    if (entity is null) return Results.NotFound();

    entity.Name = input.Name;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

cat.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
{
    var entity = await db.Categories.FindAsync(id);
    if (entity is null) return Results.NotFound();

    db.Categories.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// ===== TODOS CRUD =====
var todo = app.MapGroup("/api/todos");

todo.MapGet("/", async (AppDbContext db) =>
    await db.TodoItems.AsNoTracking().ToListAsync());

todo.MapGet("/{id:int}", async (int id, AppDbContext db) =>
{
    var entity = await db.TodoItems.FindAsync(id);
    return entity is null ? Results.NotFound() : Results.Ok(entity);
});

todo.MapPost("/", async (TodoItem input, AppDbContext db) =>
{
    // validação simples: categoria precisa existir
    var categoryExists = await db.Categories.AnyAsync(c => c.Id == input.CategoryId);
    if (!categoryExists) return Results.BadRequest($"Category {input.CategoryId} not found.");

    db.TodoItems.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/todos/{input.Id}", input);
});

todo.MapPut("/{id:int}", async (int id, TodoItem input, AppDbContext db) =>
{
    var entity = await db.TodoItems.FindAsync(id);
    if (entity is null) return Results.NotFound();

    entity.Title = input.Title;
    entity.IsDone = input.IsDone;
    entity.CategoryId = input.CategoryId;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

todo.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
{
    var entity = await db.TodoItems.FindAsync(id);
    if (entity is null) return Results.NotFound();

    db.TodoItems.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
