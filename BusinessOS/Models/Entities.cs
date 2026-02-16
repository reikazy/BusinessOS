namespace BusinessOS.Models
{
    // Пользователь системы (Admin / Manager / Employee)
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "Employee";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства (EF Core)
        public ICollection<TaskItem> AssignedTasks { get; set; } = [];
        public ICollection<Project> OwnedProjects { get; set; } = [];
        public ICollection<Comment> Comments { get; set; } = [];
        public ICollection<Document> Documents { get; set; } = [];
    }

    // Проект
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Status { get; set; } = "Active";  // Active | OnHold | Completed
        public int OwnerId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public User? Owner { get; set; }
        public ICollection<TaskItem> Tasks { get; set; } = [];
        public ICollection<Document> Documents { get; set; } = [];
    }

    // Задача (элемент канбан-доски)
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Status { get; set; } = "Todo";   // Todo | InProgress | Review | Done
        public string Priority { get; set; } = "Medium"; // Low | Medium | High | Critical
        public int? ProjectId { get; set; }
        public int? AssigneeId { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Project? Project { get; set; }
        public User? Assignee { get; set; }
        public ICollection<Comment> Comments { get; set; } = [];
    }

    // Комментарий к задаче
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; } = "";
        public int TaskId { get; set; }
        public int? UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public TaskItem? Task { get; set; }
        public User? User { get; set; }
    }

    // Документ (метаданные файла)
    public class Document
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "General"; // Contract | Invoice | Report | General
        public int? ProjectId { get; set; }
        public int? UploadedById { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Project? Project { get; set; }
        public User? UploadedBy { get; set; }
    }
}
