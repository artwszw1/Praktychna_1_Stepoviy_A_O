using StudentGroupManagement.Models;
using StudentGroupManagement.UI;

// =============================================================================
// ТОЧКА ВХОДУ — Student Group Management System
// =============================================================================

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding  = System.Text.Encoding.UTF8;

// Ініціалізація групи з тестовими студентами
var group = new StudentGroup("КН-21", "Комп'ютерні науки", course: 2);

// Додаємо декілька демонстраційних студентів
SeedDemoData(group);

// Запускаємо меню
var menu = new MenuHandler(group);
menu.Run();

// ─────────────────────────────────────────────────────────────────────────────
// ДЕМОНСТРАЦІЙНІ ДАНІ
// ─────────────────────────────────────────────────────────────────────────────
static void SeedDemoData(StudentGroup group)
{
    var students = new[]
    {
        CreateStudent("Іванченко Олександр Петрович", "12345678",
            new DateTime(2003, 5, 15), "ivan@example.com",
            new DateTime(2022, 9, 1), 94.5),

        CreateStudent("Петренко Марія Василівна", "23456789",
            new DateTime(2002, 11, 20), "maria@example.com",
            new DateTime(2022, 9, 1), 78.0),

        CreateStudent("Коваленко Дмитро Андрійович", "34567890",
            new DateTime(2004, 3, 7), "dmytro@example.com",
            new DateTime(2023, 9, 1), 55.0),

        CreateStudent("Шевченко Анна Ігорівна", "45678901",
            new DateTime(2003, 8, 25), "anna@example.com",
            new DateTime(2022, 9, 1), 91.0),

        CreateStudent("Бондаренко Сергій Олегович", "56789012",
            new DateTime(2001, 12, 10), "serhii@example.com",
            new DateTime(2021, 9, 1), 45.0, StudentStatus.AcademicLeave),
    };

    foreach (var s in students)
        group.AddStudent(s);

    // Додаємо оцінки у журнал першому студенту
    students[0].GradeJournal.AddGrade("Математика",      96);
    students[0].GradeJournal.AddGrade("Програмування",   93);
    students[0].GradeJournal.AddGrade("Фізика",          94);
    students[0].UpdateAverageGrade(students[0].GradeJournal.RecalculateAverage());
}

static Student CreateStudent(string name, string rb, DateTime dob, string email,
                              DateTime enroll, double grade,
                              StudentStatus status = StudentStatus.Active)
{
    var s = new Student(name, rb, dob, email, enroll) { Status = status };
    s.SetAverageGradeDirectly(grade);
    return s;
}
