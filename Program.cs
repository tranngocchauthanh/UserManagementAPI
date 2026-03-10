// Program.cs
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<UserRepository>();

var app = builder.Build();

// ── Swagger ──────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI();

// ── Middleware 1: Request Logging ─────────────────────────
app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

    logger.LogInformation("[REQUEST] {Method} {Path} - {Time}",
        context.Request.Method,
        context.Request.Path,
        DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"));

    await next.Invoke();

    stopwatch.Stop();
    logger.LogInformation("[RESPONSE] {Method} {Path} - Status: {StatusCode} - Duration: {Duration}ms",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode,
        stopwatch.ElapsedMilliseconds);
});

// ── Middleware 2: API Key Authentication ──────────────────
app.Use(async (context, next) =>
{
    // Skip auth for Swagger UI
    if (context.Request.Path.StartsWithSegments("/swagger"))
    {
        await next.Invoke();
        return;
    }

    if (!context.Request.Headers.TryGetValue("X-API-Key", out var apiKey) || apiKey != "secret-api-key-123")
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Provide a valid X-API-Key header." });
        return;
    }

    await next.Invoke();
});

// ── CRUD Endpoints ────────────────────────────────────────

// GET all users
app.MapGet("/users", (UserRepository repo) =>
{
    var users = repo.GetAll();
    return Results.Ok(users);
})
.WithName("GetAllUsers")
.WithSummary("Get all users");

// GET user by ID
app.MapGet("/users/{id:int}", (int id, UserRepository repo) =>
{
    var user = repo.GetById(id);
    return user is not null
        ? Results.Ok(user)
        : Results.NotFound(new { error = $"User with ID {id} not found." });
})
.WithName("GetUserById")
.WithSummary("Get a user by ID");

// POST create user
app.MapPost("/users", (UserRequest request, UserRepository repo) =>
{
    // Validation
    var errors = Validate(request);
    if (errors.Count > 0)
        return Results.BadRequest(new { errors });

    var user = repo.Create(request.Name!, request.Email!, request.Age);
    return Results.Created($"/users/{user.Id}", user);
})
.WithName("CreateUser")
.WithSummary("Create a new user");

// PUT update user
app.MapPut("/users/{id:int}", (int id, UserRequest request, UserRepository repo) =>
{
    var errors = Validate(request);
    if (errors.Count > 0)
        return Results.BadRequest(new { errors });

    var updated = repo.Update(id, request.Name!, request.Email!, request.Age);
    return updated is not null
        ? Results.Ok(updated)
        : Results.NotFound(new { error = $"User with ID {id} not found." });
})
.WithName("UpdateUser")
.WithSummary("Update an existing user");

// DELETE user
app.MapDelete("/users/{id:int}", (int id, UserRepository repo) =>
{
    var success = repo.Delete(id);
    return success
        ? Results.Ok(new { message = $"User with ID {id} deleted successfully." })
        : Results.NotFound(new { error = $"User with ID {id} not found." });
})
.WithName("DeleteUser")
.WithSummary("Delete a user");

app.Run();

// ── Validation Helper ─────────────────────────────────────
static List<string> Validate(UserRequest request)
{
    var errors = new List<string>();

    if (string.IsNullOrWhiteSpace(request.Name))
        errors.Add("Name is required.");
    else if (request.Name.Length < 2)
        errors.Add("Name must be at least 2 characters.");

    if (string.IsNullOrWhiteSpace(request.Email))
        errors.Add("Email is required.");
    else if (!request.Email.Contains("@") || !request.Email.Contains("."))
        errors.Add("Email format is invalid.");

    if (request.Age < 1 || request.Age > 120)
        errors.Add("Age must be between 1 and 120.");

    return errors;
}
