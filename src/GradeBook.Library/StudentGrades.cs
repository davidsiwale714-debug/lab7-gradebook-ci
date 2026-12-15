namespace GradeBook.Library;

/// <summary>Stores the marks of one student (2 to 5) and calculates the results.</summary>
public class StudentGrades
{
    private readonly List<int> _marks = [];

    public StudentGrades(string studentName)
    {
        if (string.IsNullOrWhiteSpace(studentName))
            throw new ArgumentException("Имя студента не задано.", nameof(studentName));
        StudentName = studentName;
    }

    public string StudentName { get; }

    public IReadOnlyList<int> Marks => _marks;

    /// <summary>Adds a mark from 2 to 5.</summary>
    public void Add(int mark)
    {
        if (mark is < 2 or > 5)
            throw new ArgumentOutOfRangeException(nameof(mark), "Оценка должна быть от 2 до 5.");
        _marks.Add(mark);
    }

    /// <summary>Average mark; an empty grade book has no average.</summary>
    public double Average()
    {
        if (_marks.Count == 0)
            throw new InvalidOperationException("Оценок пока нет.");
        return _marks.Average();
    }

    /// <summary>The session is passed when there are marks and none of them is 2.</summary>
    public bool IsPassed() => _marks.Count > 0 && _marks.All(m => m > 2);
}
