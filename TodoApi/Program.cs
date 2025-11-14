using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TodoConnection")));

var app = builder.Build();

// Endpoints (CRUD)
RouteGroupBuilder todoItems = app.MapGroup("/todoitems");

// METHODS

static async Task<IResult> GetAllTodos(TodoDbContext db) =>
    Results.Ok(await db.Todos.ToListAsync());

static async Task<IResult> GetCompletedTodos(TodoDbContext db) =>
    Results.Ok(await db.Todos.Where(t => t.IsComplete).ToListAsync());

static async Task<IResult> GetTodo(int id, TodoDbContext db)
{
    var todo = await db.Todos.FindAsync(id);
    return todo is null ? Results.NotFound() : Results.Ok(todo);
}

static async Task<IResult> CreateTodo(Todo todo, TodoDbContext db)
{
    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todoitems/{todo.Id}", todo);
}

static async Task<IResult> UpdateTodo(int id, Todo inputTodo, TodoDbContext db)
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    todo.Name = inputTodo.Name;
    todo.IsComplete = inputTodo.IsComplete;

    await db.SaveChangesAsync();
    return Results.NoContent();
}

static async Task<IResult> DeleteTodo(int id, TodoDbContext db)
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    db.Todos.Remove(todo);
    await db.SaveChangesAsync();

    return Results.Ok(todo);
}

// ROUTES

todoItems.MapGet("/", GetAllTodos);
todoItems.MapGet("/complete", GetCompletedTodos);
todoItems.MapGet("/{id}", GetTodo);

todoItems.MapPost("/", CreateTodo);

todoItems.MapPut("/{id}", UpdateTodo);

todoItems.MapDelete("/{id}", DeleteTodo);

app.Run();
