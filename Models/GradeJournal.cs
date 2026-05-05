namespace StudentGroupManagement.Models;

/// <summary>
/// Журнал оцінок студента по предметах.
/// Зберігає Dictionary&lt;string, double&gt; предмет → оцінка.
/// </summary>
public class GradeJournal
{
    // =====================================================================
    // ПРИВАТНЕ ПОЛЕ
    // =====================================================================
    private readonly Dictionary<string, double> _grades = new(StringComparer.OrdinalIgnoreCase);

    // =====================================================================
    // ВЛАСТИВОСТІ
    // =====================================================================

    /// <summary>
    /// Кількість предметів у журналі (read-only).
    /// </summary>
    public int SubjectCount => _grades.Count;

    /// <summary>
    /// Чи є оцінки в журналі (read-only).
    /// </summary>
    public bool HasGrades => _grades.Count > 0;

    // =====================================================================
    // МЕТОДИ
    // =====================================================================

    /// <summary>
    /// Додає або оновлює оцінку по предмету.
    /// </summary>
    /// <param name="subject">Назва предмету</param>
    /// <param name="grade">Оцінка (0–100)</param>
    public void AddGrade(string subject, double grade)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Назва предмету не може бути порожньою.");
        if (grade < 0 || grade > 100)
            throw new ArgumentOutOfRangeException(nameof(grade), "Оцінка повинна бути від 0 до 100.");

        _grades[subject.Trim()] = Math.Round(grade, 2);
    }

    /// <summary>
    /// Видаляє оцінку по предмету.
    /// </summary>
    public bool RemoveGrade(string subject) => _grades.Remove(subject.Trim());

    /// <summary>
    /// Перераховує середній бал по всіх предметах.
    /// </summary>
    /// <returns>Середній бал або 0, якщо журнал порожній</returns>
    public double RecalculateAverage()
    {
        if (_grades.Count == 0) return 0;
        return Math.Round(_grades.Values.Average(), 2);
    }

    /// <summary>
    /// Повертає список (предмет, оцінка) для виводу.
    /// </summary>
    public List<(string Subject, double Grade)> GetGrades()
        => _grades.Select(kv => (kv.Key, kv.Value)).OrderBy(x => x.Key).ToList();

    /// <summary>
    /// Повертає словник для серіалізації/десеріалізації.
    /// </summary>
    public Dictionary<string, double> GetGradesDictionary()
        => new(_grades);

    /// <summary>
    /// Завантажує оцінки зі словника (для десеріалізації).
    /// </summary>
    public void LoadFromDictionary(Dictionary<string, double> data)
    {
        _grades.Clear();
        foreach (var (subject, grade) in data)
            _grades[subject] = grade;
    }

    /// <summary>
    /// Виводить журнал оцінок у консоль.
    /// </summary>
    public void PrintJournal()
    {
        if (_grades.Count == 0)
        {
            Console.WriteLine("  Журнал оцінок порожній.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  {"Предмет",-30} {"Оцінка",8}");
        Console.WriteLine($"  {"─".PadRight(40, '─')}");
        Console.ResetColor();

        foreach (var (subject, grade) in GetGrades())
        {
            Console.ForegroundColor = grade >= 90 ? ConsoleColor.Green :
                                      grade < 60  ? ConsoleColor.Red   :
                                                    ConsoleColor.White;
            Console.WriteLine($"  {subject,-30} {grade,8:F2}");
        }

        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  {"─".PadRight(40, '─')}");
        Console.WriteLine($"  {"Середній бал:",30} {RecalculateAverage(),8:F2}");
        Console.ResetColor();
    }
}
