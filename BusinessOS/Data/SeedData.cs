using BusinessOS.Models;

namespace BusinessOS.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            if (db.Users.Any()) return; // данные уже есть — пропускаем

            var users = new[]
            {
            new User { Name = "Алексей Смирнов",  Email = "alex@company.ru",   Role = "Admin"    },
            new User { Name = "Мария Иванова",     Email = "maria@company.ru",  Role = "Manager"  },
            new User { Name = "Дмитрий Козлов",   Email = "dmitry@company.ru", Role = "Employee" },
        };
            db.Users.AddRange(users);
            db.SaveChanges();

            var projects = new[]
            {
            new Project { Name = "Редизайн сайта", Status = "Active",    OwnerId = users[0].Id },
            new Project { Name = "CRM Интеграция", Status = "Active",    OwnerId = users[1].Id },
            new Project { Name = "Маркетинг Q2",   Status = "OnHold",   OwnerId = users[1].Id },
        };
            db.Projects.AddRange(projects);
            db.SaveChanges();

            var tasks = new[]
            {
            new TaskItem
            {
                Title = "Разработать макеты",   Status = "InProgress", Priority = "High",
                ProjectId = projects[0].Id,     AssigneeId = users[2].Id,
                DueDate = DateTime.UtcNow.AddDays(3)
            },
            new TaskItem
            {
                Title = "Анализ конкурентов",   Status = "Done",       Priority = "Medium",
                ProjectId = projects[0].Id,     AssigneeId = users[1].Id
            },
            new TaskItem
            {
                Title = "Настроить REST API",   Status = "Todo",       Priority = "Critical",
                ProjectId = projects[1].Id,     AssigneeId = users[2].Id,
                DueDate = DateTime.UtcNow.AddDays(1)
            },
            new TaskItem
            {
                Title = "Создать контент-план", Status = "Review",     Priority = "Medium",
                ProjectId = projects[2].Id,     AssigneeId = users[1].Id
            },
        };
            db.Tasks.AddRange(tasks);
            db.SaveChanges();

            db.Comments.Add(new Comment
            {
                Content = "Первый вариант макета готов, жду правок.",
                TaskId = tasks[0].Id,
                UserId = users[2].Id
            });

            db.Documents.Add(new Document
            {
                Name = "Техническое задание.pdf",
                Category = "Contract",
                ProjectId = projects[1].Id,
                UploadedById = users[0].Id
            });

            db.SaveChanges();
        }
    }
}
