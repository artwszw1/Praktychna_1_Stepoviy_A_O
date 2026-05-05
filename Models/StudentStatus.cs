namespace StudentGroupManagement.Models;

/// <summary>
/// Статус студента в групі.
/// </summary>
public enum StudentStatus
{
    /// <summary>Активний студент</summary>
    Active,

    /// <summary>Академічна відпустка</summary>
    AcademicLeave,

    /// <summary>Відрахований</summary>
    Expelled,

    /// <summary>Випускник</summary>
    Graduated
}
