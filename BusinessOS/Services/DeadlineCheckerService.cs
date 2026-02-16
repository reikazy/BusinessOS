using BusinessOS.Data;
using Microsoft.EntityFrameworkCore;
namespace BusinessOS.Services
{
    public class DeadlineCheckerService(
    IServiceScopeFactory scopeFactory,
    ILogger<DeadlineCheckerService> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                // Вычисляем сколько ждать до 09:00 следующего дня
                var nextRun = DateTime.Today.AddDays(1).AddHours(9);
                await Task.Delay(nextRun - DateTime.Now, ct);
                await CheckDeadlinesAsync();
            }
        }

        private async Task CheckDeadlinesAsync()
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            var tomorrow = DateTime.UtcNow.Date.AddDays(1);

            // Находим незавершённые задачи с дедлайном завтра
            var tasks = await db.Tasks
                .Include(t => t.Assignee)
                .Where(t =>
                    t.DueDate.HasValue &&
                    t.DueDate.Value.Date == tomorrow &&
                    t.Status != "Done" &&
                    t.Assignee != null)
                .ToListAsync();

            foreach (var task in tasks)
            {
                try
                {
                    await emailService.SendDeadlineReminderAsync(
                        task.Assignee!.Email,
                        task.Assignee.Name,
                        task.Title,
                        task.DueDate!.Value);

                    logger.LogInformation(
                        "Deadline reminder sent: task={Id}, email={Email}",
                        task.Id, task.Assignee.Email);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex,
                        "Failed to send deadline reminder for task {Id}", task.Id);
                }
            }
        }
    }
}
