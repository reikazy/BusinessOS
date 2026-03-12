using BusinessOS.Data;
using BusinessOS.Models;
using BusinessOS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=businessos.db"));

builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("Smtp"));

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddHostedService<DeadlineCheckerService>();

// .NET 8: Swashbuckle instead of MapOpenApi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "BusinessOS API", Version = "v1" });
});

builder.Services.ConfigureHttpJsonOptions(opt =>
    opt.SerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p =>
        p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "BusinessOS v1"));
}

// ════════════════════════════════════════
//  USERS
// ════════════════════════════════════════

app.MapGet("/api/users", async (AppDbContext db) =>
    Results.Ok(await db.Users
        .Where(u => u.IsActive)
        .OrderBy(u => u.Name)
        .ToListAsync()))
    .WithTags("Users");

app.MapGet("/api/users/{id:int}", async (int id, AppDbContext db) =>
    await db.Users.FindAsync(id) is User u
        ? Results.Ok(u)
        : Results.NotFound())
    .WithTags("Users");

app.MapPost("/api/users", async (User user, AppDbContext db) =>
{
    if (await db.Users.AnyAsync(u => u.Email == user.Email))
        return Results.Conflict("Email уже используется.");
    user.CreatedAt = DateTime.UtcNow;
    db.Users.Add(user);
    await db.SaveChangesAsync();
    return Results.Created($"/api/users/{user.Id}", user);
}).WithTags("Users");

app.MapPut("/api/users/{id:int}", async (int id, User input, AppDbContext db) =>
{
    var user = await db.Users.FindAsync(id);
    if (user is null) return Results.NotFound();
    user.Name = input.Name;
    user.Email = input.Email;
    user.Role = input.Role;
    await db.SaveChangesAsync();
    return Results.Ok(user);
}).WithTags("Users");

app.MapDelete("/api/users/{id:int}", async (int id, AppDbContext db) =>
{
    var user = await db.Users.FindAsync(id);
    if (user is null) return Results.NotFound();
    user.IsActive = false;
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithTags("Users");

// ════════════════════════════════════════
//  PROJECTS
// ════════════════════════════════════════

app.MapGet("/api/projects", async (AppDbContext db) =>
    Results.Ok(await db.Projects
        .Include(p => p.Owner)
        .Include(p => p.Tasks)
        .OrderByDescending(p => p.CreatedAt)
        .ToListAsync()))
    .WithTags("Projects");

app.MapGet("/api/projects/{id:int}", async (int id, AppDbContext db) =>
    await db.Projects
        .Include(p => p.Tasks)
        .Include(p => p.Documents)
        .FirstOrDefaultAsync(p => p.Id == id) is Project p
        ? Results.Ok(p)
        : Results.NotFound())
    .WithTags("Projects");

app.MapPost("/api/projects", async (Project project, AppDbContext db) =>
{
    project.CreatedAt = project.UpdatedAt = DateTime.UtcNow;
    db.Projects.Add(project);
    await db.SaveChangesAsync();
    return Results.Created($"/api/projects/{project.Id}", project);
}).WithTags("Projects");

app.MapPut("/api/projects/{id:int}", async (int id, Project input, AppDbContext db) =>
{
    var proj = await db.Projects.FindAsync(id);
    if (proj is null) return Results.NotFound();
    proj.Name = input.Name;
    proj.Status = input.Status;
    proj.OwnerId = input.OwnerId;
    proj.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();
    return Results.Ok(proj);
}).WithTags("Projects");

app.MapDelete("/api/projects/{id:int}", async (int id, AppDbContext db) =>
{
    var proj = await db.Projects.FindAsync(id);
    if (proj is null) return Results.NotFound();
    db.Projects.Remove(proj);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithTags("Projects");

// ════════════════════════════════════════
//  TASKS
// ════════════════════════════════════════

app.MapGet("/api/tasks", async (
    AppDbContext db,
    string? status,
    int? projectId,
    int? assigneeId) =>
{
    var q = db.Tasks
        .Include(t => t.Assignee)
        .Include(t => t.Project)
        .AsQueryable();

    if (status != null) q = q.Where(t => t.Status == status);
    if (projectId != null) q = q.Where(t => t.ProjectId == projectId);
    if (assigneeId != null) q = q.Where(t => t.AssigneeId == assigneeId);

    return Results.Ok(await q.OrderByDescending(t => t.CreatedAt).ToListAsync());
}).WithTags("Tasks");

app.MapPost("/api/tasks", async (
    TaskItem task,
    AppDbContext db,
    IEmailService email) =>
{
    task.CreatedAt = task.UpdatedAt = DateTime.UtcNow;
    db.Tasks.Add(task);
    await db.SaveChangesAsync();

    if (task.AssigneeId.HasValue)
    {
        var assignee = await db.Users.FindAsync(task.AssigneeId);
        var project = task.ProjectId.HasValue
            ? await db.Projects.FindAsync(task.ProjectId)
            : null;
        if (assignee is not null)
            await email.SendTaskAssignedAsync(
                assignee.Email, assignee.Name,
                task.Title, project?.Name ?? "—");
    }

    return Results.Created($"/api/tasks/{task.Id}", task);
}).WithTags("Tasks");

app.MapPut("/api/tasks/{id:int}", async (
    int id,
    TaskItem input,
    AppDbContext db,
    IEmailService email) =>
{
    var task = await db.Tasks
        .Include(t => t.Assignee)
        .FirstOrDefaultAsync(t => t.Id == id);

    if (task is null) return Results.NotFound();

    var statusChanged = task.Status != input.Status;

    task.Title = input.Title;
    task.Status = input.Status;
    task.Priority = input.Priority;
    task.AssigneeId = input.AssigneeId;
    task.DueDate = input.DueDate;
    task.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    if (statusChanged && task.Assignee is not null)
        await email.SendStatusChangedAsync(
            task.Assignee.Email, task.Assignee.Name,
            task.Title, task.Status);

    return Results.Ok(task);
}).WithTags("Tasks");

app.MapDelete("/api/tasks/{id:int}", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null) return Results.NotFound();
    db.Tasks.Remove(task);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithTags("Tasks");

// ════════════════════════════════════════
//  COMMENTS
// ════════════════════════════════════════

app.MapGet("/api/tasks/{taskId:int}/comments", async (int taskId, AppDbContext db) =>
    Results.Ok(await db.Comments
        .Include(c => c.User)
        .Where(c => c.TaskId == taskId)
        .OrderBy(c => c.CreatedAt)
        .ToListAsync()))
    .WithTags("Comments");

app.MapPost("/api/tasks/{taskId:int}/comments", async (
    int taskId,
    Comment comment,
    AppDbContext db,
    IEmailService email) =>
{
    var task = await db.Tasks
        .Include(t => t.Assignee)
        .FirstOrDefaultAsync(t => t.Id == taskId);

    if (task is null) return Results.NotFound();

    comment.TaskId = taskId;
    comment.CreatedAt = DateTime.UtcNow;
    db.Comments.Add(comment);
    await db.SaveChangesAsync();

    if (task.Assignee is not null && task.AssigneeId != comment.UserId)
        await email.SendCommentNotificationAsync(
            task.Assignee.Email, task.Assignee.Name,
            task.Title, comment.Content);

    return Results.Created($"/api/tasks/{taskId}/comments/{comment.Id}", comment);
}).WithTags("Comments");

// ════════════════════════════════════════
//  DOCUMENTS
// ════════════════════════════════════════

app.MapGet("/api/documents", async (AppDbContext db, int? projectId) =>
{
    var q = db.Documents
        .Include(d => d.UploadedBy)
        .AsQueryable();

    if (projectId.HasValue)
        q = q.Where(d => d.ProjectId == projectId);

    return Results.Ok(await q.OrderByDescending(d => d.CreatedAt).ToListAsync());
}).WithTags("Documents");

app.MapPost("/api/documents", async (Document doc, AppDbContext db) =>
{
    doc.CreatedAt = DateTime.UtcNow;
    db.Documents.Add(doc);
    await db.SaveChangesAsync();
    return Results.Created($"/api/documents/{doc.Id}", doc);
}).WithTags("Documents");

app.MapDelete("/api/documents/{id:int}", async (int id, AppDbContext db) =>
{
    var doc = await db.Documents.FindAsync(id);
    if (doc is null) return Results.NotFound();
    db.Documents.Remove(doc);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithTags("Documents");

// ════════════════════════════════════════
//  DASHBOARD
// ════════════════════════════════════════

app.MapGet("/api/dashboard", async (AppDbContext db) =>
{
    var today = DateTime.UtcNow.Date;

    var totalProjects = await db.Projects.CountAsync();
    var activeTasks = await db.Tasks.CountAsync(t => t.Status != "Done");
    var tasksDueToday = await db.Tasks.CountAsync(t =>
        t.DueDate.HasValue &&
        t.DueDate.Value.Date == today &&
        t.Status != "Done");

    var tasksByStatus = await db.Tasks
        .GroupBy(t => t.Status)
        .Select(g => new { Status = g.Key, Count = g.Count() })
        .ToListAsync();

    var tasksByPriority = await db.Tasks
        .GroupBy(t => t.Priority)
        .Select(g => new { Priority = g.Key, Count = g.Count() })
        .ToListAsync();

    var recentTasks = await db.Tasks
        .Include(t => t.Assignee)
        .Include(t => t.Project)
        .OrderByDescending(t => t.UpdatedAt)
        .Take(10)
        .ToListAsync();

    var projectStats = await db.Projects
        .Include(p => p.Tasks)
        .Select(p => new
        {
            p.Id,
            p.Name,
            p.Status,
            Total = p.Tasks.Count,
            Done = p.Tasks.Count(t => t.Status == "Done")
        })
        .ToListAsync();

    return Results.Ok(new
    {
        totalProjects,
        activeTasks,
        tasksDueToday,
        tasksByStatus,
        tasksByPriority,
        recentTasks,
        projectStats
    });
}).WithTags("Dashboard");

app.Run();
