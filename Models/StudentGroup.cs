using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentGroupManagement.Models;

// DTO для серіалізації студента (обходить init/private setter)
internal class StudentDto
{
    public string FullName { get; set; } = string.Empty;
    public string RecordBookNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string PersonalEmail { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
    public StudentStatus Status { get; set; }
    public double AverageGrade { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Dictionary<string, double> Grades { get; set; } = new();
}

// DTO для серіалізації групи
internal class StudentGroupDto
{
    public string GroupName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Course { get; set; }
    public List<StudentDto> Students { get; set; } = new();
}

/// <summary>
/// Клас StudentGroup — управляє навчальною групою студентів.
/// </summary>
public class StudentGroup
{
    // =====================================================================
    // ПРИВАТНЕ ПОЛЕ
    // =====================================================================
    private readonly List<Student> _students = new();

    // =====================================================================
    // ВЛАСТИВОСТІ
    // =====================================================================

    /// <summary>Назва групи</summary>
    public string GroupName { get; set; }

    /// <summary>Спеціальність</summary>
    public string Specialty { get; set; }

    /// <summary>Курс</summary>
    public int Course { get; set; }

    /// <summary>Кількість студентів у групі (read-only, обчислювана)</summary>
    public int GroupSize => _students.Count;

    /// <summary>Середній бал групи (read-only, обчислювана)</summary>
    public double AverageGroupGrade =>
        _students.Count == 0 ? 0
        : Math.Round(_students.Average(s => s.AverageGrade), 2);

    // =====================================================================
    // КОНСТРУКТОР
    // =====================================================================

    public StudentGroup(string groupName, string specialty, int course)
    {
        if (string.IsNullOrWhiteSpace(groupName))
            throw new ArgumentException("Назва групи не може бути порожньою.");
        if (course is < 1 or > 6)
            throw new ArgumentOutOfRangeException(nameof(course), "Курс повинен бути від 1 до 6.");

        GroupName = groupName;
        Specialty = specialty;
        Course    = course;
    }

    // =====================================================================
    // МЕТОДИ УПРАВЛІННЯ СТУДЕНТАМИ
    // =====================================================================

    /// <summary>
    /// Додає студента до групи. Перевіряє унікальність номера залікової.
    /// </summary>
    public void AddStudent(Student s)
    {
        ArgumentNullException.ThrowIfNull(s);
        if (_students.Any(x => x.RecordBookNumber == s.RecordBookNumber))
            throw new InvalidOperationException(
                $"Студент з номером залікової '{s.RecordBookNumber}' вже існує в групі.");
        _students.Add(s);
    }

    /// <summary>
    /// Видаляє студента з групи за номером залікової книжки.
    /// </summary>
    public bool RemoveStudent(string recordBookNumber)
    {
        var student = _students.FirstOrDefault(s => s.RecordBookNumber == recordBookNumber);
        if (student == null) return false;
        _students.Remove(student);
        return true;
    }

    // =====================================================================
    // ПЕРЕВАНТАЖЕНІ МЕТОДИ ПОШУКУ
    // =====================================================================

    /// <summary>
    /// Пошук студента за номером залікової (точне співпадіння).
    /// </summary>
    public Student? FindStudent(string recordBookNumber)
        => _students.FirstOrDefault(s =>
            s.RecordBookNumber == recordBookNumber);

    /// <summary>
    /// Пошук студентів за частиною ПІБ (нечутливо до регістру).
    /// </summary>
    public List<Student> FindStudent(string namePart, bool searchByName)
        => _students
            .Where(s => s.FullName.Contains(namePart, StringComparison.OrdinalIgnoreCase))
            .ToList();

    /// <summary>
    /// Пошук студентів за статусом.
    /// </summary>
    public List<Student> FindStudent(StudentStatus status)
        => _students.Where(s => s.Status == status).ToList();

    // =====================================================================
    // ФІЛЬТРАЦІЯ
    // =====================================================================

    /// <summary>Повертає список відмінників (середній бал >= 90).</summary>
    public List<Student> GetExcellentStudents()
        => _students.Where(s => s.IsExcellent()).OrderByDescending(s => s.AverageGrade).ToList();

    /// <summary>Повертає список невстигаючих (середній бал < 60).</summary>
    public List<Student> GetFailingStudents()
        => _students.Where(s => s.IsFailing()).OrderBy(s => s.AverageGrade).ToList();

    /// <summary>Повертає студентів за статусом.</summary>
    public List<Student> GetStudentsByStatus(StudentStatus status)
        => _students.Where(s => s.Status == status).ToList();

    /// <summary>Повертає всіх студентів (копія списку).</summary>
    public List<Student> GetAllStudents()
        => new List<Student>(_students);

    // =====================================================================
    // ЗБЕРЕЖЕННЯ / ЗАВАНТАЖЕННЯ (JSON)
    // =====================================================================

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Зберігає дані групи у JSON-файл.
    /// </summary>
    public void SaveToFile(string filePath)
    {
        var dto = new StudentGroupDto
        {
            GroupName = GroupName,
            Specialty = Specialty,
            Course    = Course,
            Students  = _students.Select(s => new StudentDto
            {
                FullName         = s.FullName,
                RecordBookNumber = s.RecordBookNumber,
                DateOfBirth      = s.DateOfBirth,
                PersonalEmail    = s.PersonalEmail,
                EnrollmentDate   = s.EnrollmentDate,
                Status           = s.Status,
                AverageGrade     = s.AverageGrade,
                Notes            = s.Notes,
                Grades           = s.GradeJournal.GetGradesDictionary()
            }).ToList()
        };

        string json = JsonSerializer.Serialize(dto, _jsonOptions);
        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// Завантажує дані групи з JSON-файлу.
    /// </summary>
    public void LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл '{filePath}' не знайдено.");

        string json = File.ReadAllText(filePath);
        var dto = JsonSerializer.Deserialize<StudentGroupDto>(json, _jsonOptions)
                  ?? throw new InvalidDataException("Не вдалося прочитати дані з файлу.");

        GroupName = dto.GroupName;
        Specialty = dto.Specialty;
        Course    = dto.Course;
        _students.Clear();

        foreach (var sd in dto.Students)
        {
            var student = new Student
            {
                FullName         = sd.FullName,
                RecordBookNumber = sd.RecordBookNumber,
                DateOfBirth      = sd.DateOfBirth,
                PersonalEmail    = sd.PersonalEmail,
                EnrollmentDate   = sd.EnrollmentDate,
                Status           = sd.Status,
                Notes            = sd.Notes
            };
            student.SetAverageGradeDirectly(sd.AverageGrade);
            if (sd.Grades.Count > 0)
                student.GradeJournal.LoadFromDictionary(sd.Grades);
            _students.Add(student);
        }
    }

    // =====================================================================
    // СТАТИСТИКА
    // =====================================================================

    /// <summary>
    /// Виводить статистику групи.
    /// </summary>
    public void PrintStatistics()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine($"║  СТАТИСТИКА ГРУПИ: {GroupName,-35}║");
        Console.WriteLine("╠══════════════════════════════════════════════════════╣");
        Console.ResetColor();
        Console.WriteLine($"║  Спеціальність  : {Specialty,-36}║");
        Console.WriteLine($"║  Курс           : {Course,-36}║");
        Console.WriteLine($"║  Кількість студ.: {GroupSize,-36}║");
        Console.WriteLine($"║  Середній бал   : {AverageGroupGrade,-36:F2}║");

        int excellent = GetExcellentStudents().Count;
        int failing   = GetFailingStudents().Count;
        double pctExc = GroupSize > 0 ? Math.Round((double)excellent / GroupSize * 100, 1) : 0;
        double pctFail = GroupSize > 0 ? Math.Round((double)failing / GroupSize * 100, 1) : 0;

        Console.WriteLine($"║  Відмінників    : {excellent} ({pctExc}%){"",-27}║");
        Console.WriteLine($"║  Невстигаючих   : {failing} ({pctFail}%){"",-27}║");

        // Статуси
        foreach (StudentStatus st in Enum.GetValues<StudentStatus>())
        {
            int count = GetStudentsByStatus(st).Count;
            string label = st switch
            {
                StudentStatus.Active        => "Активних",
                StudentStatus.AcademicLeave => "Акад. відпустка",
                StudentStatus.Expelled      => "Відрахованих",
                StudentStatus.Graduated     => "Випускників",
                _                           => st.ToString()
            };
            Console.WriteLine($"║  {label,-17}: {count,-36}║");
        }

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }
}
