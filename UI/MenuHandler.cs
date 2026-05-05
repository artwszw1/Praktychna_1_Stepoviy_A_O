using StudentGroupManagement.Models;

namespace StudentGroupManagement.UI;

/// <summary>
/// Інтерактивне меню програми управління навчальною групою.
/// </summary>
public class MenuHandler
{
    private StudentGroup _group;
    private const string DefaultSaveFile = "group_data.json";

    public MenuHandler(StudentGroup group)
    {
        _group = group;
    }

    // =====================================================================
    // ГОЛОВНЕ МЕНЮ
    // =====================================================================

    public void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding  = System.Text.Encoding.UTF8;

        while (true)
        {
            PrintHeader();
            PrintMainMenu();
            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1": AddStudent();        break;
                case "2": RemoveStudent();     break;
                case "3": ListAllStudents();   break;
                case "4": SearchStudent();     break;
                case "5": EditStudent();       break;
                case "6": FilterStudents();    break;
                case "7": _group.PrintStatistics(); PausePrompt(); break;
                case "8": FileMenu();          break;
                case "9": ManageGrades();      break;
                case "0":
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("  До побачення!");
                    Console.ResetColor();
                    return;
                default:
                    Warn("Невідома команда. Спробуйте ще раз.");
                    break;
            }
        }
    }

    // =====================================================================
    // ВИВІД ЗАГОЛОВКУ
    // =====================================================================

    private void PrintHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║       СИСТЕМА УПРАВЛІННЯ НАВЧАЛЬНОЮ ГРУПОЮ           ║");
        Console.WriteLine($"║  Група: {_group.GroupName,-20} Курс: {_group.Course}   Студентів: {_group.GroupSize,-4}║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    private void PrintMainMenu()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine("  1  — Додати студента");
        Console.WriteLine("  2  — Видалити студента");
        Console.WriteLine("  3  — Вивести всіх студентів");
        Console.WriteLine("  4  — Пошук студента");
        Console.WriteLine("  5  — Редагування даних студента");
        Console.WriteLine("  6  — Відмінники / Невстигаючі");
        Console.WriteLine("  7  — Статистика групи");
        Console.WriteLine("  8  — Зберегти / Завантажити файл");
        Console.WriteLine("  9  — Журнал оцінок студента");
        Console.WriteLine("  0  — Вийти");
        Console.ResetColor();
        Console.Write("\n  Оберіть пункт: ");
    }

    // =====================================================================
    // 1. ДОДАТИ СТУДЕНТА
    // =====================================================================

    private void AddStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДОДАТИ СТУДЕНТА ───");
        Console.ResetColor();

        try
        {
            string fullName        = ReadRequired("  ПІБ студента             : ");
            string recordBook      = ReadRequired("  Номер залікової (8 цифр) : ");
            DateTime dob           = ReadDate    ("  Дата народження (ДД.ММ.РРРР): ");
            string email           = ReadLine    ("  Email (можна порожнє)    : ");
            DateTime enrollment    = ReadDate    ("  Дата зарахування (ДД.ММ.РРРР): ", DateTime.Today);
            double grade           = ReadDouble  ("  Початковий середній бал  : ", 0, 100);
            string notes           = ReadLine    ("  Нотатки (можна порожнє)  : ");

            var student = new Student(fullName, recordBook, dob, email, enrollment)
            {
                Notes = notes
            };
            student.UpdateAverageGrade(grade);

            _group.AddStudent(student);
            Success($"  Студента '{fullName}' успішно додано!");
        }
        catch (Exception ex)
        {
            Warn($"  Помилка: {ex.Message}");
        }
        PausePrompt();
    }

    // =====================================================================
    // 2. ВИДАЛИТИ СТУДЕНТА
    // =====================================================================

    private void RemoveStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ВИДАЛИТИ СТУДЕНТА ───");
        Console.ResetColor();

        string recordBook = ReadRequired("  Номер залікової: ");
        var found = _group.FindStudent(recordBook);
        if (found == null)
        {
            Warn("  Студента не знайдено.");
            PausePrompt();
            return;
        }

        Console.WriteLine($"  Знайдено: {found.FullName}");
        Console.Write("  Підтвердити видалення? (т/н): ");
        if (Console.ReadLine()?.Trim().ToLower() == "т")
        {
            _group.RemoveStudent(recordBook);
            Success("  Студента видалено.");
        }
        else
            Console.WriteLine("  Скасовано.");

        PausePrompt();
    }

    // =====================================================================
    // 3. ВИВЕСТИ ВСІХ СТУДЕНТІВ (пагінація по 10)
    // =====================================================================

    private void ListAllStudents()
    {
        var students = _group.GetAllStudents();
        if (students.Count == 0)
        {
            Warn("  Група порожня.");
            PausePrompt();
            return;
        }

        const int pageSize = 10;
        int totalPages = (students.Count + pageSize - 1) / pageSize;
        int page = 0;

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  ─── СПИСОК СТУДЕНТІВ (стор. {page + 1}/{totalPages}) ───");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  {"№",-4} {"Залікова",-10} {"ПІБ",-30} {"Бал",6}  Статус");
            Console.WriteLine($"  {"─".PadRight(70, '─')}");
            Console.ResetColor();

            var pageItems = students.Skip(page * pageSize).Take(pageSize).ToList();
            for (int i = 0; i < pageItems.Count; i++)
            {
                var s = pageItems[i];
                int idx = page * pageSize + i + 1;
                Console.ForegroundColor = s.IsExcellent() ? ConsoleColor.Green :
                                          s.IsFailing()   ? ConsoleColor.Red   :
                                                            ConsoleColor.White;
                Console.WriteLine($"  {idx,-4} {s}");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.Write("  [←/→] Навігація, [Enter] Повернутись: ");
            var key = Console.ReadKey(intercept: true).Key;
            Console.WriteLine();

            if (key == ConsoleKey.RightArrow && page < totalPages - 1) page++;
            else if (key == ConsoleKey.LeftArrow && page > 0) page--;
            else if (key == ConsoleKey.Enter) break;
        }
    }

    // =====================================================================
    // 4. ПОШУК СТУДЕНТА
    // =====================================================================

    private void SearchStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ПОШУК СТУДЕНТА ───");
        Console.ResetColor();
        Console.WriteLine("  1 — За ПІБ (частина)");
        Console.WriteLine("  2 — За номером залікової");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        if (opt == "1")
        {
            string name = ReadRequired("  Частина ПІБ: ");
            var results = _group.FindStudent(name, searchByName: true);
            PrintStudentList("Результати пошуку за ПІБ", results);
        }
        else if (opt == "2")
        {
            string rb = ReadRequired("  Номер залікової: ");
            var found = _group.FindStudent(rb);
            if (found != null)
                found.ShowDetailedInfo();
            else
                Warn("  Студента не знайдено.");
        }
        else
            Warn("  Невірний вибір.");

        PausePrompt();
    }

    // =====================================================================
    // 5. РЕДАГУВАННЯ ДАНИХ СТУДЕНТА
    // =====================================================================

    private void EditStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── РЕДАГУВАННЯ СТУДЕНТА ───");
        Console.ResetColor();

        string rb = ReadRequired("  Номер залікової: ");
        var student = _group.FindStudent(rb);
        if (student == null)
        {
            Warn("  Студента не знайдено.");
            PausePrompt();
            return;
        }

        Console.WriteLine($"  Редагування: {student.FullName}");
        Console.WriteLine("  (залиште поле порожнім щоб не змінювати)");
        Console.WriteLine();

        try
        {
            // ПІБ
            Console.Write($"  ПІБ [{student.FullName}]: ");
            string? newName = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(newName)) student.FullName = newName;

            // Email
            Console.Write($"  Email [{student.PersonalEmail}]: ");
            string? newEmail = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(newEmail)) student.PersonalEmail = newEmail;

            // Статус
            Console.WriteLine("  Статус: 1-Активний, 2-Акад.відпустка, 3-Відрахований, 4-Випускник");
            Console.Write($"  Статус [{student.GetStatusDisplay()}]: ");
            string? statusInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(statusInput))
            {
                student.Status = statusInput switch
                {
                    "1" => StudentStatus.Active,
                    "2" => StudentStatus.AcademicLeave,
                    "3" => StudentStatus.Expelled,
                    "4" => StudentStatus.Graduated,
                    _   => student.Status
                };
            }

            // Нотатки
            Console.Write($"  Нотатки [{student.Notes}]: ");
            string? newNotes = Console.ReadLine();
            if (newNotes != null && newNotes.Trim().Length > 0)
                student.Notes = newNotes.Trim();

            // Середній бал
            Console.Write($"  Новий середній бал [{student.AverageGrade}] (0 = не змінювати): ");
            string? gradeInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(gradeInput) && double.TryParse(gradeInput, out double newGrade) && newGrade > 0)
                student.UpdateAverageGrade(newGrade);

            Success("  Дані студента оновлено!");
        }
        catch (Exception ex)
        {
            Warn($"  Помилка: {ex.Message}");
        }
        PausePrompt();
    }

    // =====================================================================
    // 6. ВІДМІННИКИ / НЕВСТИГАЮЧІ
    // =====================================================================

    private void FilterStudents()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ФІЛЬТР СТУДЕНТІВ ───");
        Console.ResetColor();
        Console.WriteLine("  1 — Відмінники (≥ 90 балів)");
        Console.WriteLine("  2 — Невстигаючі (< 60 балів)");
        Console.WriteLine("  3 — За статусом");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        if (opt == "1")
            PrintStudentList("Відмінники", _group.GetExcellentStudents());
        else if (opt == "2")
            PrintStudentList("Невстигаючі", _group.GetFailingStudents());
        else if (opt == "3")
        {
            Console.WriteLine("  1-Активні, 2-Акад.відпустка, 3-Відраховані, 4-Випускники");
            Console.Write("  Статус: ");
            string? s = Console.ReadLine()?.Trim();
            var status = s switch
            {
                "1" => StudentStatus.Active,
                "2" => StudentStatus.AcademicLeave,
                "3" => StudentStatus.Expelled,
                "4" => StudentStatus.Graduated,
                _   => StudentStatus.Active
            };
            PrintStudentList($"Студенти зі статусом '{status}'", _group.GetStudentsByStatus(status));
        }
        else
            Warn("  Невірний вибір.");

        PausePrompt();
    }

    // =====================================================================
    // 8. ФАЙЛ: ЗБЕРЕЖЕННЯ / ЗАВАНТАЖЕННЯ
    // =====================================================================

    private void FileMenu()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ФАЙЛ ───");
        Console.ResetColor();
        Console.WriteLine("  1 — Зберегти дані");
        Console.WriteLine("  2 — Завантажити дані");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        Console.Write($"  Шлях до файлу [{DefaultSaveFile}]: ");
        string? path = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(path)) path = DefaultSaveFile;

        try
        {
            if (opt == "1")
            {
                _group.SaveToFile(path);
                Success($"  Дані збережено у '{path}'.");
            }
            else if (opt == "2")
            {
                _group.LoadFromFile(path);
                Success($"  Дані завантажено з '{path}'.");
            }
            else
                Warn("  Невірний вибір.");
        }
        catch (Exception ex)
        {
            Warn($"  Помилка: {ex.Message}");
        }
        PausePrompt();
    }

    // =====================================================================
    // 9. ЖУРНАЛ ОЦІНОК СТУДЕНТА
    // =====================================================================

    private void ManageGrades()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ЖУРНАЛ ОЦІНОК ───");
        Console.ResetColor();

        string rb = ReadRequired("  Номер залікової студента: ");
        var student = _group.FindStudent(rb);
        if (student == null)
        {
            Warn("  Студента не знайдено.");
            PausePrompt();
            return;
        }

        Console.WriteLine($"  Студент: {student.FullName}");
        Console.WriteLine();
        student.GradeJournal.PrintJournal();
        Console.WriteLine();
        Console.WriteLine("  1 — Додати/Оновити оцінку");
        Console.WriteLine("  2 — Видалити оцінку");
        Console.WriteLine("  3 — Перерахувати середній бал");
        Console.WriteLine("  0 — Назад");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        try
        {
            switch (opt)
            {
                case "1":
                    string subject = ReadRequired("  Предмет: ");
                    double grade   = ReadDouble  ("  Оцінка (0–100): ", 0, 100);
                    student.GradeJournal.AddGrade(subject, grade);
                    double avg = student.GradeJournal.RecalculateAverage();
                    student.UpdateAverageGrade(avg);
                    Success($"  Оцінку додано. Новий середній бал: {student.AverageGrade}");
                    break;
                case "2":
                    string subjectDel = ReadRequired("  Предмет для видалення: ");
                    bool removed = student.GradeJournal.RemoveGrade(subjectDel);
                    if (removed)
                    {
                        double newAvg = student.GradeJournal.RecalculateAverage();
                        student.UpdateAverageGrade(newAvg);
                        Success("  Оцінку видалено.");
                    }
                    else
                        Warn("  Предмет не знайдено.");
                    break;
                case "3":
                    double recalc = student.GradeJournal.RecalculateAverage();
                    student.UpdateAverageGrade(recalc);
                    Success($"  Середній бал перераховано: {student.AverageGrade}");
                    break;
            }
        }
        catch (Exception ex)
        {
            Warn($"  Помилка: {ex.Message}");
        }
        PausePrompt();
    }

    // =====================================================================
    // ДОПОМІЖНІ МЕТОДИ
    // =====================================================================

    private void PrintStudentList(string title, List<Student> list)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine($"\n  ─── {title.ToUpper()} ───");
        Console.ResetColor();

        if (list.Count == 0)
        {
            Console.WriteLine("  Список порожній.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  {"№",-4} {"Залікова",-10} {"ПІБ",-30} {"Бал",6}  Статус");
        Console.WriteLine($"  {"─".PadRight(70, '─')}");
        Console.ResetColor();

        for (int i = 0; i < list.Count; i++)
        {
            var s = list[i];
            Console.ForegroundColor = s.IsExcellent() ? ConsoleColor.Green :
                                      s.IsFailing()   ? ConsoleColor.Red   :
                                                        ConsoleColor.White;
            Console.WriteLine($"  {i + 1,-4} {s}");
            Console.ResetColor();
        }
        Console.WriteLine($"\n  Всього: {list.Count}");
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? val = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(val)) return val;
            Warn("  Це поле обов'язкове.");
        }
    }

    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static DateTime ReadDate(string prompt, DateTime? defaultValue = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input) && defaultValue.HasValue) return defaultValue.Value;
            if (DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dt))
                return dt;
            Warn("  Невірний формат дати. Введіть ДД.ММ.РРРР.");
        }
    }

    private static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (double.TryParse(input, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double val)
                && val >= min && val <= max)
                return val;
            Warn($"  Введіть число від {min} до {max}.");
        }
    }

    private static void Success(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    private static void Warn(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    private static void PausePrompt()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("\n  Натисніть Enter для продовження...");
        Console.ResetColor();
        Console.ReadLine();
    }
}
