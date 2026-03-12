using BusinessOS.Models;

namespace BusinessOS.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            if (db.Users.Any()) return;

            // ════════════════════════════════════════
            //  USERS  (30)
            // ════════════════════════════════════════
            var users = new[]
            {
                new User { Name = "Алексей Смирнов",    Email = "a.smirnov@company.ru",   Role = "Admin"    },
                new User { Name = "Мария Иванова",       Email = "m.ivanova@company.ru",   Role = "Manager"  },
                new User { Name = "Дмитрий Козлов",      Email = "d.kozlov@company.ru",    Role = "Employee" },
                new User { Name = "Екатерина Новикова",  Email = "e.novikova@company.ru",  Role = "Manager"  },
                new User { Name = "Сергей Морозов",      Email = "s.morozov@company.ru",   Role = "Employee" },
                new User { Name = "Анна Волкова",        Email = "a.volkova@company.ru",   Role = "Employee" },
                new User { Name = "Павел Лебедев",       Email = "p.lebedev@company.ru",   Role = "Employee" },
                new User { Name = "Ольга Соколова",      Email = "o.sokolova@company.ru",  Role = "Manager"  },
                new User { Name = "Иван Попов",          Email = "i.popov@company.ru",     Role = "Employee" },
                new User { Name = "Наталья Зайцева",     Email = "n.zajceva@company.ru",   Role = "Employee" },
                new User { Name = "Андрей Семёнов",      Email = "a.semenov@company.ru",   Role = "Employee" },
                new User { Name = "Юлия Голубева",       Email = "y.golubeva@company.ru",  Role = "Manager"  },
                new User { Name = "Михаил Орлов",        Email = "m.orlov@company.ru",     Role = "Employee" },
                new User { Name = "Татьяна Белова",      Email = "t.belova@company.ru",    Role = "Employee" },
                new User { Name = "Роман Крылов",        Email = "r.krylov@company.ru",    Role = "Employee" },
                new User { Name = "Валерия Кузнецова",   Email = "v.kuznecova@company.ru", Role = "Manager"  },
                new User { Name = "Денис Фролов",        Email = "d.frolov@company.ru",    Role = "Employee" },
                new User { Name = "Светлана Макарова",   Email = "s.makarova@company.ru",  Role = "Employee" },
                new User { Name = "Никита Щербаков",     Email = "n.scherbakov@company.ru",Role = "Employee" },
                new User { Name = "Елена Рябова",        Email = "e.ryabova@company.ru",   Role = "Employee" },
                new User { Name = "Константин Тихонов",  Email = "k.tihonov@company.ru",   Role = "Manager"  },
                new User { Name = "Ирина Пономарёва",    Email = "i.ponomareva@company.ru",Role = "Employee" },
                new User { Name = "Владимир Соловьёв",   Email = "v.solovev@company.ru",   Role = "Employee" },
                new User { Name = "Людмила Громова",     Email = "l.gromova@company.ru",   Role = "Employee" },
                new User { Name = "Артём Захаров",       Email = "a.zaharov@company.ru",   Role = "Employee" },
                new User { Name = "Марина Некрасова",    Email = "m.nekrasova@company.ru", Role = "Manager"  },
                new User { Name = "Геннадий Виноградов", Email = "g.vinogradov@company.ru",Role = "Employee" },
                new User { Name = "Оксана Медведева",    Email = "o.medvedeva@company.ru", Role = "Employee" },
                new User { Name = "Борис Тарасов",       Email = "b.tarasov@company.ru",   Role = "Employee" },
                new User { Name = "Зоя Федорова",        Email = "z.fedorova@company.ru",  Role = "Employee" },
            };
            db.Users.AddRange(users);
            db.SaveChanges();

            // ════════════════════════════════════════
            //  PROJECTS  (30)
            // ════════════════════════════════════════
            var projects = new[]
            {
                new Project { Name = "Редизайн корпоративного сайта",   Status = "Active",    OwnerId = users[0].Id },
                new Project { Name = "CRM-интеграция с 1С",             Status = "Active",    OwnerId = users[1].Id },
                new Project { Name = "Маркетинговая кампания Q2",       Status = "OnHold",    OwnerId = users[1].Id },
                new Project { Name = "Мобильное приложение iOS",        Status = "Active",    OwnerId = users[3].Id },
                new Project { Name = "Мобильное приложение Android",    Status = "Active",    OwnerId = users[3].Id },
                new Project { Name = "Внедрение ERP-системы",           Status = "Active",    OwnerId = users[7].Id },
                new Project { Name = "Переход на микросервисы",         Status = "OnHold",    OwnerId = users[0].Id },
                new Project { Name = "Автоматизация склада",            Status = "Active",    OwnerId = users[11].Id },
                new Project { Name = "Портал самообслуживания",         Status = "Active",    OwnerId = users[7].Id },
                new Project { Name = "BI-аналитика и дашборды",         Status = "Active",    OwnerId = users[15].Id },
                new Project { Name = "Система уведомлений",             Status = "Completed", OwnerId = users[0].Id },
                new Project { Name = "Рефакторинг легаси-кода",         Status = "Active",    OwnerId = users[0].Id },
                new Project { Name = "SEO-оптимизация",                 Status = "Completed", OwnerId = users[1].Id },
                new Project { Name = "Email-маркетинг 2025",            Status = "Active",    OwnerId = users[25].Id },
                new Project { Name = "Онбординг новых сотрудников",     Status = "Active",    OwnerId = users[11].Id },
                new Project { Name = "Корпоративная база знаний",       Status = "Active",    OwnerId = users[20].Id },
                new Project { Name = "Аудит информационной безопасности",Status="OnHold",     OwnerId = users[0].Id },
                new Project { Name = "Интеграция с платёжным шлюзом",   Status = "Active",    OwnerId = users[3].Id },
                new Project { Name = "Оптимизация БД",                  Status = "Completed", OwnerId = users[0].Id },
                new Project { Name = "Чат-поддержка клиентов",          Status = "Active",    OwnerId = users[7].Id },
                new Project { Name = "Программа лояльности",            Status = "Active",    OwnerId = users[25].Id },
                new Project { Name = "Обновление дизайн-системы",       Status = "Active",    OwnerId = users[15].Id },
                new Project { Name = "Интеграция с маркетплейсами",     Status = "OnHold",    OwnerId = users[1].Id },
                new Project { Name = "HR-автоматизация",                Status = "Active",    OwnerId = users[11].Id },
                new Project { Name = "Видеоконференц-платформа",        Status = "OnHold",    OwnerId = users[20].Id },
                new Project { Name = "Корпоративный блог",              Status = "Completed", OwnerId = users[25].Id },
                new Project { Name = "A/B-тестирование лендингов",      Status = "Active",    OwnerId = users[15].Id },
                new Project { Name = "Мониторинг серверов",             Status = "Active",    OwnerId = users[0].Id },
                new Project { Name = "Автоматические отчёты для ФНС",   Status = "Active",    OwnerId = users[20].Id },
                new Project { Name = "Детское мобильное приложение",    Status = "OnHold",    OwnerId = users[3].Id },
            };
            db.Projects.AddRange(projects);
            db.SaveChanges();

            // ════════════════════════════════════════
            //  TASKS  (30 × 2 = 60, по ~2 на проект)
            // ════════════════════════════════════════
            var now = DateTime.UtcNow;
            var tasks = new[]
            {
                // Project 0 — Редизайн сайта
                new TaskItem { Title="Разработать макеты главной страницы",    Status="InProgress", Priority="High",     ProjectId=projects[0].Id, AssigneeId=users[2].Id,  DueDate=now.AddDays(4)  },
                new TaskItem { Title="Утвердить цветовую палитру",             Status="Done",       Priority="Medium",   ProjectId=projects[0].Id, AssigneeId=users[5].Id                           },
                // Project 1 — CRM
                new TaskItem { Title="Настроить REST API для 1С",              Status="Todo",       Priority="Critical", ProjectId=projects[1].Id, AssigneeId=users[2].Id,  DueDate=now.AddDays(1)  },
                new TaskItem { Title="Маппинг справочников",                   Status="InProgress", Priority="High",     ProjectId=projects[1].Id, AssigneeId=users[4].Id,  DueDate=now.AddDays(6)  },
                // Project 2 — Маркетинг
                new TaskItem { Title="Создать контент-план на Q2",             Status="Review",     Priority="Medium",   ProjectId=projects[2].Id, AssigneeId=users[1].Id                           },
                new TaskItem { Title="Согласовать бюджет рекламы",             Status="Todo",       Priority="High",     ProjectId=projects[2].Id, AssigneeId=users[25].Id, DueDate=now.AddDays(2)  },
                // Project 3 — iOS
                new TaskItem { Title="Экран авторизации (iOS)",                Status="InProgress", Priority="High",     ProjectId=projects[3].Id, AssigneeId=users[6].Id,  DueDate=now.AddDays(7)  },
                new TaskItem { Title="Push-уведомления",                       Status="Todo",       Priority="Medium",   ProjectId=projects[3].Id, AssigneeId=users[8].Id                           },
                // Project 4 — Android
                new TaskItem { Title="Экран авторизации (Android)",            Status="InProgress", Priority="High",     ProjectId=projects[4].Id, AssigneeId=users[9].Id,  DueDate=now.AddDays(7)  },
                new TaskItem { Title="Интеграция Firebase",                    Status="Todo",       Priority="Critical", ProjectId=projects[4].Id, AssigneeId=users[10].Id, DueDate=now.AddDays(3)  },
                // Project 5 — ERP
                new TaskItem { Title="Анализ бизнес-процессов",                Status="Done",       Priority="High",     ProjectId=projects[5].Id, AssigneeId=users[7].Id                           },
                new TaskItem { Title="Тестирование модуля закупок",            Status="Review",     Priority="Critical", ProjectId=projects[5].Id, AssigneeId=users[12].Id, DueDate=now.AddDays(2)  },
                // Project 6 — Микросервисы
                new TaskItem { Title="Декомпозиция монолита",                  Status="Todo",       Priority="High",     ProjectId=projects[6].Id, AssigneeId=users[0].Id,  DueDate=now.AddDays(14) },
                new TaskItem { Title="Настроить API Gateway",                  Status="Todo",       Priority="Critical", ProjectId=projects[6].Id, AssigneeId=users[2].Id                           },
                // Project 7 — Склад
                new TaskItem { Title="Интеграция со сканерами штрих-кодов",    Status="InProgress", Priority="High",     ProjectId=projects[7].Id, AssigneeId=users[13].Id, DueDate=now.AddDays(5)  },
                new TaskItem { Title="Модуль инвентаризации",                  Status="Todo",       Priority="Medium",   ProjectId=projects[7].Id, AssigneeId=users[14].Id                          },
                // Project 8 — Портал
                new TaskItem { Title="Личный кабинет пользователя",            Status="InProgress", Priority="High",     ProjectId=projects[8].Id, AssigneeId=users[16].Id, DueDate=now.AddDays(8)  },
                new TaskItem { Title="Форма заявки на отпуск",                 Status="Review",     Priority="Low",      ProjectId=projects[8].Id, AssigneeId=users[17].Id                          },
                // Project 9 — BI
                new TaskItem { Title="Дашборд продаж (Power BI)",              Status="InProgress", Priority="High",     ProjectId=projects[9].Id, AssigneeId=users[15].Id, DueDate=now.AddDays(10) },
                new TaskItem { Title="ETL-пайплайн из PostgreSQL",             Status="Todo",       Priority="Critical", ProjectId=projects[9].Id, AssigneeId=users[18].Id, DueDate=now.AddDays(4)  },
                // Project 10 — Уведомления
                new TaskItem { Title="Email-шаблоны",                          Status="Done",       Priority="Medium",   ProjectId=projects[10].Id,AssigneeId=users[19].Id                          },
                new TaskItem { Title="SMS-провайдер",                          Status="Done",       Priority="High",     ProjectId=projects[10].Id,AssigneeId=users[2].Id                           },
                // Project 11 — Легаси
                new TaskItem { Title="Покрыть юнит-тестами модуль платежей",   Status="InProgress", Priority="High",     ProjectId=projects[11].Id,AssigneeId=users[2].Id,  DueDate=now.AddDays(9)  },
                new TaskItem { Title="Удалить устаревшие API v1",               Status="Todo",       Priority="Medium",   ProjectId=projects[11].Id,AssigneeId=users[4].Id                           },
                // Project 12 — SEO
                new TaskItem { Title="Оптимизация мета-тегов",                 Status="Done",       Priority="Medium",   ProjectId=projects[12].Id,AssigneeId=users[5].Id                           },
                new TaskItem { Title="Ускорение загрузки страниц",             Status="Done",       Priority="High",     ProjectId=projects[12].Id,AssigneeId=users[6].Id                           },
                // Project 13 — Email-маркетинг
                new TaskItem { Title="Сегментация базы подписчиков",           Status="InProgress", Priority="Medium",   ProjectId=projects[13].Id,AssigneeId=users[25].Id, DueDate=now.AddDays(5)  },
                new TaskItem { Title="A/B-тест темы письма",                   Status="Todo",       Priority="Low",      ProjectId=projects[13].Id,AssigneeId=users[21].Id                          },
                // Project 14 — Онбординг
                new TaskItem { Title="Написать welcome-book",                  Status="InProgress", Priority="Medium",   ProjectId=projects[14].Id,AssigneeId=users[22].Id, DueDate=now.AddDays(3)  },
                new TaskItem { Title="Чек-лист для HR",                        Status="Review",     Priority="Low",      ProjectId=projects[14].Id,AssigneeId=users[23].Id                          },
                // Extra tasks
                new TaskItem { Title="Обновить SSL-сертификаты",               Status="Todo",       Priority="Critical", ProjectId=projects[27].Id,AssigneeId=users[0].Id,  DueDate=now.AddDays(1)  },
                new TaskItem { Title="Настроить Grafana-алерты",               Status="InProgress", Priority="High",     ProjectId=projects[27].Id,AssigneeId=users[2].Id,  DueDate=now.AddDays(6)  },
                new TaskItem { Title="Локализация приложения на EN",           Status="Todo",       Priority="Medium",   ProjectId=projects[3].Id, AssigneeId=users[8].Id                           },
                new TaskItem { Title="Написать документацию API",              Status="Review",     Priority="Medium",   ProjectId=projects[1].Id, AssigneeId=users[4].Id                           },
                new TaskItem { Title="Провести нагрузочное тестирование",      Status="Todo",       Priority="Critical", ProjectId=projects[6].Id, AssigneeId=users[0].Id,  DueDate=now.AddDays(2)  },
                new TaskItem { Title="Настроить CI/CD pipeline",               Status="Done",       Priority="High",     ProjectId=projects[11].Id,AssigneeId=users[2].Id                           },
                new TaskItem { Title="Обновить зависимости NuGet",             Status="InProgress", Priority="Low",      ProjectId=projects[11].Id,AssigneeId=users[4].Id                           },
                new TaskItem { Title="Дизайн экрана профиля",                  Status="InProgress", Priority="Medium",   ProjectId=projects[3].Id, AssigneeId=users[5].Id,  DueDate=now.AddDays(5)  },
                new TaskItem { Title="Интеграция Google Analytics",            Status="Todo",       Priority="Medium",   ProjectId=projects[0].Id, AssigneeId=users[6].Id                           },
                new TaskItem { Title="Тестирование на мобильных устройствах",  Status="Review",     Priority="High",     ProjectId=projects[4].Id, AssigneeId=users[9].Id,  DueDate=now.AddDays(3)  },
                // overdue tasks
                new TaskItem { Title="Исправить критический баг авторизации",  Status="InProgress", Priority="Critical", ProjectId=projects[1].Id, AssigneeId=users[2].Id,  DueDate=now.AddDays(-2) },
                new TaskItem { Title="Обновить политику конфиденциальности",   Status="Todo",       Priority="High",     ProjectId=projects[16].Id,AssigneeId=users[0].Id,  DueDate=now.AddDays(-1) },
                new TaskItem { Title="Мигрировать данные в новую схему БД",    Status="Todo",       Priority="Critical", ProjectId=projects[18].Id,AssigneeId=users[2].Id,  DueDate=now.AddDays(-3) },
            };
            db.Tasks.AddRange(tasks);
            db.SaveChanges();

            // ════════════════════════════════════════
            //  COMMENTS  (30+)
            // ════════════════════════════════════════
            var comments = new[]
            {
                new Comment { Content="Первый вариант макета готов, жду правок от дизайнера.",          TaskId=tasks[0].Id,  UserId=users[2].Id,  CreatedAt=now.AddDays(-3) },
                new Comment { Content="Замечания отправил на почту, посмотри пожалуйста.",              TaskId=tasks[0].Id,  UserId=users[1].Id,  CreatedAt=now.AddDays(-2) },
                new Comment { Content="Правки внёс, финальная версия в Figma.",                        TaskId=tasks[0].Id,  UserId=users[2].Id,  CreatedAt=now.AddDays(-1) },
                new Comment { Content="Документация по API 1С получена, начинаем маппинг.",            TaskId=tasks[2].Id,  UserId=users[4].Id,  CreatedAt=now.AddDays(-5) },
                new Comment { Content="Нужен доступ к тестовому стенду 1С.",                           TaskId=tasks[2].Id,  UserId=users[2].Id,  CreatedAt=now.AddDays(-4) },
                new Comment { Content="Доступ выдан, пароль в LastPass.",                              TaskId=tasks[2].Id,  UserId=users[0].Id,  CreatedAt=now.AddDays(-3) },
                new Comment { Content="Контент-план прикреплён, жду согласования.",                   TaskId=tasks[4].Id,  UserId=users[1].Id,  CreatedAt=now.AddDays(-6) },
                new Comment { Content="Согласовано, можно запускать.",                                 TaskId=tasks[4].Id,  UserId=users[3].Id,  CreatedAt=now.AddDays(-5) },
                new Comment { Content="Push работают только на iOS 16+, нужно проверить 15.",          TaskId=tasks[7].Id,  UserId=users[8].Id,  CreatedAt=now.AddDays(-2) },
                new Comment { Content="Завтра проведу тест на реальных устройствах.",                  TaskId=tasks[7].Id,  UserId=users[6].Id,  CreatedAt=now.AddDays(-1) },
                new Comment { Content="Firebase SDK подключён, осталось настроить темы.",              TaskId=tasks[9].Id,  UserId=users[10].Id, CreatedAt=now.AddDays(-4) },
                new Comment { Content="Все бизнес-процессы задокументированы в Confluence.",           TaskId=tasks[10].Id, UserId=users[7].Id,  CreatedAt=now.AddDays(-7) },
                new Comment { Content="Нашёл 3 критических ошибки в модуле закупок, создал баг-репорт.",TaskId=tasks[11].Id,UserId=users[12].Id, CreatedAt=now.AddDays(-2) },
                new Comment { Content="Баги переданы команде разработки.",                             TaskId=tasks[11].Id, UserId=users[7].Id,  CreatedAt=now.AddDays(-1) },
                new Comment { Content="Покрытие тестами — 74%, нужно ещё 6%.",                        TaskId=tasks[22].Id, UserId=users[2].Id,  CreatedAt=now.AddDays(-3) },
                new Comment { Content="Мета-теги обновлены для 120 страниц.",                         TaskId=tasks[24].Id, UserId=users[5].Id,  CreatedAt=now.AddDays(-8) },
                new Comment { Content="PageSpeed вырос с 48 до 87.",                                  TaskId=tasks[25].Id, UserId=users[6].Id,  CreatedAt=now.AddDays(-6) },
                new Comment { Content="Сегменты: VIP, Активные, Спящие — готовы.",                    TaskId=tasks[26].Id, UserId=users[25].Id, CreatedAt=now.AddDays(-2) },
                new Comment { Content="Welcome-book согласован с HR-директором.",                     TaskId=tasks[28].Id, UserId=users[22].Id, CreatedAt=now.AddDays(-1) },
                new Comment { Content="SSL истекает 14 марта! Нужно продлить срочно.",                TaskId=tasks[30].Id, UserId=users[2].Id,  CreatedAt=now.AddDays(-1) },
                new Comment { Content="Подал заявку в Selectel, жду подтверждения.",                  TaskId=tasks[30].Id, UserId=users[0].Id,  CreatedAt=now.AddHours(-6)},
                new Comment { Content="Grafana alerts настроены для CPU > 85% и RAM > 90%.",          TaskId=tasks[31].Id, UserId=users[2].Id,  CreatedAt=now.AddDays(-2) },
                new Comment { Content="Документация API написана, review через Swagger.",             TaskId=tasks[33].Id, UserId=users[4].Id,  CreatedAt=now.AddDays(-1) },
                new Comment { Content="CI/CD настроен на GitLab, деплой ~4 мин.",                     TaskId=tasks[35].Id, UserId=users[2].Id,  CreatedAt=now.AddDays(-10)},
                new Comment { Content="Автотесты прогоняются при каждом merge request.",              TaskId=tasks[35].Id, UserId=users[0].Id,  CreatedAt=now.AddDays(-9) },
                new Comment { Content="Профиль: чистый дизайн, одобрено.",                            TaskId=tasks[37].Id, UserId=users[3].Id,  CreatedAt=now.AddDays(-1) },
                new Comment { Content="Баг с авторизацией воспроизводится на Android 14.",            TaskId=tasks[40].Id, UserId=users[2].Id,  CreatedAt=now.AddDays(-2) },
                new Comment { Content="Фикс в ветке hotfix/auth, нужен merge.",                       TaskId=tasks[40].Id, UserId=users[4].Id,  CreatedAt=now.AddDays(-1) },
                new Comment { Content="GDPR-команда уже ждёт обновлённый текст.",                     TaskId=tasks[41].Id, UserId=users[0].Id,  CreatedAt=now.AddDays(-3) },
                new Comment { Content="Юристы дали правки — финализируем на этой неделе.",            TaskId=tasks[41].Id, UserId=users[1].Id,  CreatedAt=now.AddDays(-1) },
                new Comment { Content="Скрипт миграции написан, нужен прогон на staging.",            TaskId=tasks[42].Id, UserId=users[2].Id,  CreatedAt=now.AddDays(-4) },
                new Comment { Content="Staging прошёл успешно, планируем прод в воскресенье.",        TaskId=tasks[42].Id, UserId=users[0].Id,  CreatedAt=now.AddDays(-2) },
            };
            db.Comments.AddRange(comments);

            // ════════════════════════════════════════
            //  DOCUMENTS  (30)
            // ════════════════════════════════════════
            var documents = new[]
            {
                new Document { Name="Техническое задание — Редизайн сайта.pdf",      Category="General",  ProjectId=projects[0].Id,  UploadedById=users[0].Id,  CreatedAt=now.AddDays(-30) },
                new Document { Name="Договор с подрядчиком Designify.pdf",            Category="Contract", ProjectId=projects[0].Id,  UploadedById=users[0].Id,  CreatedAt=now.AddDays(-28) },
                new Document { Name="Счёт № 2025-0134.pdf",                           Category="Invoice",  ProjectId=projects[0].Id,  UploadedById=users[1].Id,  CreatedAt=now.AddDays(-20) },
                new Document { Name="Техническое задание — CRM.docx",                Category="General",  ProjectId=projects[1].Id,  UploadedById=users[0].Id,  CreatedAt=now.AddDays(-25) },
                new Document { Name="Договор 1С-поддержка 2025.pdf",                 Category="Contract", ProjectId=projects[1].Id,  UploadedById=users[0].Id,  CreatedAt=now.AddDays(-22) },
                new Document { Name="API-документация 1С (v8.3).pdf",                Category="Report",   ProjectId=projects[1].Id,  UploadedById=users[2].Id,  CreatedAt=now.AddDays(-18) },
                new Document { Name="Контент-план Q2 2025.xlsx",                     Category="Report",   ProjectId=projects[2].Id,  UploadedById=users[25].Id, CreatedAt=now.AddDays(-15) },
                new Document { Name="Бюджет маркетинга Q2.xlsx",                     Category="Invoice",  ProjectId=projects[2].Id,  UploadedById=users[1].Id,  CreatedAt=now.AddDays(-14) },
                new Document { Name="Mockup iOS v1.2.fig",                            Category="General",  ProjectId=projects[3].Id,  UploadedById=users[5].Id,  CreatedAt=now.AddDays(-12) },
                new Document { Name="Техническое задание — iOS app.pdf",             Category="General",  ProjectId=projects[3].Id,  UploadedById=users[3].Id,  CreatedAt=now.AddDays(-20) },
                new Document { Name="Договор с App Store Connect.pdf",               Category="Contract", ProjectId=projects[3].Id,  UploadedById=users[0].Id,  CreatedAt=now.AddDays(-19) },
                new Document { Name="Отчёт о внедрении ERP (Q1).pdf",               Category="Report",   ProjectId=projects[5].Id,  UploadedById=users[7].Id,  CreatedAt=now.AddDays(-10) },
                new Document { Name="Договор с SAP-партнёром.pdf",                   Category="Contract", ProjectId=projects[5].Id,  UploadedById=users[0].Id,  CreatedAt=now.AddDays(-35) },
                new Document { Name="Архитектурная схема микросервисов.drawio",       Category="General",  ProjectId=projects[6].Id,  UploadedById=users[0].Id,  CreatedAt=now.AddDays(-8)  },
                new Document { Name="Отчёт о производительности склада.xlsx",        Category="Report",   ProjectId=projects[7].Id,  UploadedById=users[7].Id,  CreatedAt=now.AddDays(-7)  },
                new Document { Name="Инструкция для кладовщиков.pdf",                Category="General",  ProjectId=projects[7].Id,  UploadedById=users[11].Id, CreatedAt=now.AddDays(-6)  },
                new Document { Name="Wireframes портала самообслуживания.pdf",       Category="General",  ProjectId=projects[8].Id,  UploadedById=users[5].Id,  CreatedAt=now.AddDays(-11) },
                new Document { Name="Технический отчёт BI-аналитики.pdf",            Category="Report",   ProjectId=projects[9].Id,  UploadedById=users[15].Id, CreatedAt=now.AddDays(-5)  },
                new Document { Name="Схема ETL-пайплайна.drawio",                    Category="General",  ProjectId=projects[9].Id,  UploadedById=users[18].Id, CreatedAt=now.AddDays(-4)  },
                new Document { Name="Итоговый отчёт — Система уведомлений.pdf",      Category="Report",   ProjectId=projects[10].Id, UploadedById=users[19].Id, CreatedAt=now.AddDays(-3)  },
                new Document { Name="Гайдлайн по рефакторингу.md",                  Category="General",  ProjectId=projects[11].Id, UploadedById=users[0].Id,  CreatedAt=now.AddDays(-9)  },
                new Document { Name="Отчёт SEO-аудита (мартовский).pdf",             Category="Report",   ProjectId=projects[12].Id, UploadedById=users[5].Id,  CreatedAt=now.AddDays(-16) },
                new Document { Name="Стратегия email-маркетинга 2025.pptx",          Category="General",  ProjectId=projects[13].Id, UploadedById=users[25].Id, CreatedAt=now.AddDays(-13) },
                new Document { Name="Welcome Book для новых сотрудников v2.pdf",     Category="General",  ProjectId=projects[14].Id, UploadedById=users[22].Id, CreatedAt=now.AddDays(-2)  },
                new Document { Name="Договор с поставщиком облачных услуг.pdf",      Category="Contract", ProjectId=projects[27].Id, UploadedById=users[0].Id,  CreatedAt=now.AddDays(-40) },
                new Document { Name="Регламент ИБ 2025.pdf",                         Category="Contract", ProjectId=projects[16].Id, UploadedById=users[0].Id,  CreatedAt=now.AddDays(-21) },
                new Document { Name="Схема интеграции платёжного шлюза.pdf",         Category="General",  ProjectId=projects[17].Id, UploadedById=users[3].Id,  CreatedAt=now.AddDays(-17) },
                new Document { Name="Отчёт об оптимизации БД.pdf",                  Category="Report",   ProjectId=projects[18].Id, UploadedById=users[0].Id,  CreatedAt=now.AddDays(-23) },
                new Document { Name="Концепция программы лояльности.pptx",           Category="General",  ProjectId=projects[20].Id, UploadedById=users[25].Id, CreatedAt=now.AddDays(-18) },
                new Document { Name="Счёт за хостинг март 2025.pdf",                 Category="Invoice",  ProjectId=null,            UploadedById=users[0].Id,  CreatedAt=now.AddDays(-1)  },
            };
            db.Documents.AddRange(documents);

            db.SaveChanges();
        }
    }
}