using Microsoft.AspNetCore.SpaServices.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// For production: we’ll place Angular’s built files in wwwroot
builder.Services.AddSpaStaticFiles(o => o.RootPath = "wwwroot");

var app = builder.Build();

// --- Demo in-memory API ---
var todos = new List<TodoItem>
{
    new TodoItem { Id = 1, Title = "Wire up ASP.NET + Angular", IsDone = true },
    new TodoItem { Id = 2, Title = "Call API from Angular", IsDone = false },
};

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Minimal API endpoints
var api = app.MapGroup("/api");
api.MapGet("/hello", () => new { message = "Hello from ASP.NET Core!" });
api.MapGet("/todos", () => Results.Ok(todos));
api.MapPost("/todos", (TodoItem input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
        return Results.BadRequest(new { error = "Title is required" });
    var nextId = todos.Count == 0 ? 1 : todos.Max(t => t.Id) + 1;
    var item = new TodoItem { Id = nextId, Title = input.Title, IsDone = input.IsDone };
    todos.Add(item);
    return Results.Created($"/api/todos/{item.Id}", item);
});
api.MapDelete("/todos/{id:int}", (int id) =>
{
    var existing = todos.FirstOrDefault(t => t.Id == id);
    if (existing is null) return Results.NotFound();
    todos.Remove(existing);
    return Results.NoContent();
});

// ---- SPA wiring ----
if (!app.Environment.IsDevelopment())
{
    // In production, serve Angular from wwwroot
    app.UseSpaStaticFiles();
}

// Always configure SPA last
app.UseSpa(spa =>
{
    // Path to your Angular project during dev
    spa.Options.SourcePath = "ClientApp";

    if (app.Environment.IsDevelopment())
    {
        // Proxy all non-/api routes to Angular’s dev server
        // Start Angular separately: `npm start` in ClientApp
        spa.UseProxyToSpaDevelopmentServer("http://localhost:4200");
    }
    else
    {
        // In production, fall back to the built index.html
        // (Angular files are copied to wwwroot during publish)
    }
});

app.Run();

record TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
}
