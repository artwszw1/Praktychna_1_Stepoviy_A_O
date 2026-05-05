using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;

namespace StudentGroupManagement.Models;

/// <summary>
/// Клас Student — детальне представлення студента групи.
/// Демонструє різні типи властивостей C# 11+.
/// </summary>
public class Student
{
    // =====================================================================
    // ПРИВАТНІ ПОЛЯ
    // =====================================================================
    private string _fullName = string.Empty;
    private DateTime _dateOfBirth;
    private string _recordBookNumber = string.Empty;
    private double _averageGrade;
    private string _personalEmail = string.Empty;

    // =====================================================================
    // REQUIRED + ВЛАСТИВОСТІ З ПОВНОЮ РЕАЛІЗАЦІЄЮ + ВАЛІДАЦІЯ
    // =====================================================================

    /// <summary>
    /// ПІБ студента — Required, мінімум 5 символів, не порожнє.
    /// Демонструє: Required (C# 11+) + повна реалізація + валідація.
    /// </summary>
    public required string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("ПІБ не може бути порожнім.");
            if (value.Trim().Length < 5)
                throw new ArgumentException("ПІБ повинне містити мінімум 5 символів.");
            _fullName = value.Trim();
        }
    }

    /// <summary>
    /// Номер залікової книжки — Required, рівно 8 цифр, унікальність перевіряється у групі.
    /// Демонструє: Required (C# 11+) + повна реалізація + валідація.
    /// </summary>
    public required string RecordBookNumber
    {
        get => _recordBookNumber;
        set
        {
            if (!Regex.IsMatch(value, @"^\d{8}$"))
                throw new ArgumentException("Номер залікової книжки має бути 8-значним числом.");
            _recordBookNumber = value;
        }
    }

    /// <summary>
    /// Дата народження з валідацією.
    /// Демонструє: повна реалізація + валідація.
    /// </summary>
    public DateTime DateOfBirth
    {
        get => _dateOfBirth;
        set
        {
            if (value >= DateTime.Today)
                throw new ArgumentException("Дата народження повинна бути в минулому.");
            if (value < new DateTime(1900, 1, 1))
                throw new ArgumentException("Некоректна дата народження.");
            _dateOfBirth = value;
        }
    }

    /// <summary>
    /// Email студента з валідацією формату.
    /// Демонструє: повна реалізація + валідація.
    /// </summary>
    public string PersonalEmail
    {
        get => _personalEmail;
        set
        {
            if (!string.IsNullOrEmpty(value) &&
                !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Некоректний формат email адреси.");
            _personalEmail = value ?? string.Empty;
        }
    }

    // =====================================================================
    // ВЛАСТИВІСТЬ З ПРИВАТНИМ SETTER
    // =====================================================================

    /// <summary>
    /// Середній бал — від 0 до 100, округлення до 2 знаків.
    /// Демонструє: приватний setter (змінюється тільки через UpdateAverageGrade()).
    /// </summary>
    public double AverageGrade
    {
        get => _averageGrade;
        private set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Середній бал повинен бути від 0 до 100.");
            _averageGrade = Math.Round(value, 2);
        }
    }

    // =====================================================================
    // READ-ONLY ВЛАСТИВОСТІ (тільки get)
    // =====================================================================

    /// <summary>
    /// Вік студента — обчислюється з DateOfBirth.
    /// Демонструє: read-only властивість (тільки get).
    /// </summary>
    public int Age => CalculateAge();

    /// <summary>
    /// Журнал оцінок студента — read-only (посилання не змінюється).
    /// Демонструє: read-only властивість.
    /// </summary>
    public GradeJournal GradeJournal { get; } = new GradeJournal();

    // =====================================================================
    // INIT-ONLY ВЛАСТИВОСТІ
    // =====================================================================

    /// <summary>
    /// Дата зарахування — встановлюється тільки при ініціалізації.
    /// Демонструє: init-only властивість.
    /// </summary>
    public DateTime EnrollmentDate { get; init; } = DateTime.Today;

    // =====================================================================
    // АВТО-ВЛАСТИВОСТІ
    // =====================================================================

    /// <summary>
    /// Статус студента.
    /// Демонструє: авто-властивість.
    /// </summary>
    public StudentStatus Status { get; set; } = StudentStatus.Active;

    /// <summary>
    /// Довільні нотатки про студента.
    /// Демонструє: авто-властивість.
    /// </summary>
    public string Notes { get; set; } = string.Empty;

    // =====================================================================
    // КОНСТРУКТОРИ
    // =====================================================================

    /// <summary>
    /// Конструктор без параметрів — для десеріалізації JSON.
    /// Використовує SetsRequiredMembers, щоб компілятор не вимагав ініціалізації required-властивостей
    /// (самі значення встановлюються окремо при завантаженні з файлу).
    /// </summary>
    [JsonConstructor]
    [SetsRequiredMembers]
#pragma warning disable CS8618
    public Student() { }
#pragma warning restore CS8618

    /// <summary>
    /// Основний конструктор для створення студента.
    /// Атрибут SetsRequiredMembers повідомляє компілятору, що required-властивості
    /// FullName і RecordBookNumber ініціалізуються тут.
    /// </summary>
    [SetsRequiredMembers]
    public Student(string fullName, string recordBookNumber, DateTime dateOfBirth,
                   string personalEmail, DateTime enrollmentDate)
    {
        FullName = fullName;
        RecordBookNumber = recordBookNumber;
        DateOfBirth = dateOfBirth;
        PersonalEmail = personalEmail;
        EnrollmentDate = enrollmentDate;
    }

    // =====================================================================
    // МЕТОДИ
    // =====================================================================

    /// <summary>
    /// Детальний вивід інформації про студента.
    /// </summary>
    public void ShowDetailedInfo()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine($"║  СТУДЕНТ: {FullName,-44}║");
        Console.WriteLine("╠══════════════════════════════════════════════════════╣");
        Console.ResetColor();
        Console.WriteLine($"║  Залікова книжка : {RecordBookNumber,-35}║");
        Console.WriteLine($"║  Дата народження : {DateOfBirth:dd.MM.yyyy,-35}║");
        Console.WriteLine($"║  Вік             : {Age} років{"",-29}║");
        Console.WriteLine($"║  Email           : {PersonalEmail,-35}║");
        Console.WriteLine($"║  Дата зарахування: {EnrollmentDate:dd.MM.yyyy,-35}║");
        Console.WriteLine($"║  Статус          : {GetStatusDisplay(),-35}║");
        Console.WriteLine($"║  Середній бал    : {AverageGrade,-35}║");

        string excellence = IsExcellent() ? " ★ Відмінник!" : IsFailing() ? " ✗ Неуспішний" : "";
        Console.WriteLine($"║  Успішність      : {excellence,-35}║");

        int yearsLeft = GetYearsToGraduation();
        string gradInfo = yearsLeft > 0 ? $"{yearsLeft} р. до закінчення" : "Вже закінчив / закінчить цього року";
        Console.WriteLine($"║  До закінчення   : {gradInfo,-35}║");

        if (!string.IsNullOrWhiteSpace(Notes))
            Console.WriteLine($"║  Нотатки         : {Notes,-35}║");

        // Журнал оцінок
        var grades = GradeJournal.GetGrades();
        if (grades.Count > 0)
        {
            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.WriteLine("║  ЖУРНАЛ ОЦІНОК:                                      ║");
            foreach (var (subject, grade) in grades)
                Console.WriteLine($"║    {subject,-20}: {grade,-30}║");
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    /// <summary>
    /// Оновлення середнього балу. Якщо є оцінки у журналі — перераховується з журналу,
    /// інакше встановлюється введене значення.
    /// </summary>
    public void UpdateAverageGrade(double newGrade)
    {
        if (GradeJournal.GetGrades().Count > 0)
        {
            // Пріоритет — журнал оцінок
            double journalAvg = GradeJournal.RecalculateAverage();
            AverageGrade = journalAvg;
            Console.WriteLine($"  Середній бал перераховано з журналу: {journalAvg:F2}");
        }
        else
        {
            AverageGrade = newGrade;
            Console.WriteLine($"  Середній бал оновлено: {AverageGrade}");
        }
    }

    /// <summary>
    /// Встановлює середній бал безпосередньо (використовується при десеріалізації).
    /// </summary>
    public void SetAverageGradeDirectly(double grade) => AverageGrade = grade;

    /// <summary>
    /// Перевіряє, чи є студент відмінником (середній бал >= 90).
    /// </summary>
    public bool IsExcellent() => AverageGrade >= 90;

    /// <summary>
    /// Перевіряє, чи є студент невстигаючим (середній бал < 60).
    /// </summary>
    public bool IsFailing() => AverageGrade < 60 && AverageGrade > 0;

    /// <summary>
    /// Обчислює поточний вік студента.
    /// </summary>
    public int CalculateAge()
    {
        var today = DateTime.Today;
        int age = today.Year - _dateOfBirth.Year;
        if (_dateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }

    /// <summary>
    /// Обчислює кількість років до закінчення навчання.
    /// Припускаємо, що навчання триває 4 роки від дати зарахування.
    /// </summary>
    public int GetYearsToGraduation()
    {
        const int StudyDurationYears = 4;
        DateTime graduationDate = EnrollmentDate.AddYears(StudyDurationYears);
        int yearsLeft = graduationDate.Year - DateTime.Today.Year;
        return Math.Max(0, yearsLeft);
    }

    /// <summary>
    /// Повертає локалізовану назву статусу.
    /// </summary>
    public string GetStatusDisplay() => Status switch
    {
        StudentStatus.Active        => "Активний",
        StudentStatus.AcademicLeave => "Академічна відпустка",
        StudentStatus.Expelled      => "Відрахований",
        StudentStatus.Graduated     => "Випускник",
        _                           => Status.ToString()
    };

    /// <summary>
    /// Стислий рядок для табличного виводу.
    /// </summary>
    public override string ToString() =>
        $"{RecordBookNumber,-10} {FullName,-30} {AverageGrade,6:F2}  {GetStatusDisplay()}";
}
