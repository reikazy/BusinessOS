using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;

namespace BusinessOS.Services
{
    

    public class SmtpSettings
    {
        public string Host { get; set; } = "";
        public int Port { get; set; } = 587;
        public string User { get; set; } = "";
        public string Password { get; set; } = "";
        public string From { get; set; } = "";
    }

    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string html);
        Task SendTaskAssignedAsync(string to, string name, string title, string project);
        Task SendDeadlineReminderAsync(string to, string name, string title, DateTime due);
        Task SendStatusChangedAsync(string to, string name, string title, string status);
        Task SendCommentNotificationAsync(string to, string name, string title, string comment);
    }

    public class EmailService(IOptions<SmtpSettings> opts) : IEmailService
    {
        private readonly SmtpSettings _cfg = opts.Value;

        // Базовый метод отправки
        public async Task SendAsync(string to, string subject, string html)
        {
            var msg = new MimeMessage();
            msg.From.Add(MailboxAddress.Parse(_cfg.From));
            msg.To.Add(MailboxAddress.Parse(to));
            msg.Subject = subject;
            msg.Body = new TextPart("html") { Text = html };

            using var client = new SmtpClient();
            await client.ConnectAsync(_cfg.Host, _cfg.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_cfg.User, _cfg.Password);
            await client.SendAsync(msg);
            await client.DisconnectAsync(true);
        }

        // ── Специализированные методы ──────────────────────────────

        // «include» — назначение задачи (всегда)
        public Task SendTaskAssignedAsync(string to, string name, string title, string project) =>
            SendAsync(to, $"[BusinessOS] Назначена задача: {title}",
                Html(name, $"Вам назначена задача <b>«{title}»</b>",
                           $"Проект: {project}",
                           "Войдите в систему для просмотра деталей."));

        // BackgroundService — дедлайн завтра
        public Task SendDeadlineReminderAsync(string to, string name, string title, DateTime due) =>
            SendAsync(to, $"[BusinessOS] Дедлайн завтра: {title}",
                Html(name, $"Завтра истекает срок задачи <b>«{title}»</b>",
                           $"Дедлайн: {due:dd.MM.yyyy}",
                           "Пожалуйста, завершите задачу вовремя."));

        // «extend» — смена статуса (опционально)
        public Task SendStatusChangedAsync(string to, string name, string title, string status) =>
            SendAsync(to, $"[BusinessOS] Статус изменён: {title}",
                Html(name, $"Статус задачи <b>«{title}»</b> изменён",
                           $"Новый статус: <b>{status}</b>",
                           "Войдите в систему для подробностей."));

        // «extend» — новый комментарий (опционально)
        public Task SendCommentNotificationAsync(string to, string name, string title, string comment) =>
            SendAsync(to, $"[BusinessOS] Новый комментарий: {title}",
                Html(name, $"Новый комментарий к задаче <b>«{title}»</b>",
                           $"<i>{comment}</i>",
                           "Войдите в систему чтобы ответить."));

        // HTML-шаблон письма
        private static string Html(string name, string headline, string detail, string cta) => $"""
        <div style="font-family:Arial,sans-serif;max-width:560px;margin:0 auto;
                    border:1px solid #e0e0e0;border-radius:8px;overflow:hidden">
          <div style="background:#0D1420;padding:18px 24px">
            <span style="color:#F0C040;font-size:18px;font-weight:bold">BusinessOS</span>
          </div>
          <div style="padding:24px">
            <p>Здравствуйте, <b>{name}</b>!</p>
            <p style="font-size:16px">{headline}</p>
            <p style="color:#555">{detail}</p>
            <p style="color:#999;font-size:13px">{cta}</p>
          </div>
          <div style="background:#f5f5f5;padding:10px 24px;text-align:center;
                      font-size:12px;color:#aaa">
            BusinessOS · Корпоративная система управления
          </div>
        </div>
        """;
    }
}
