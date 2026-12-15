using GradeBook.Library;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Usage: GradeBook.App <name> <mark> <mark> ...
if (args.Length < 2)
{
    Console.Error.WriteLine("Использование: GradeBook.App <имя> <оценка> [<оценка> ...]");
    return 1;
}

var grades = new StudentGrades(args[0]);
foreach (var text in args.Skip(1))
{
    if (!int.TryParse(text, out var mark) || mark is < 2 or > 5)
    {
        Console.Error.WriteLine($"Неверная оценка: {text}");
        return 2;
    }
    grades.Add(mark);
}

Console.WriteLine($"Студент: {grades.StudentName}");
Console.WriteLine($"Оценки: {string.Join(", ", grades.Marks)}");
Console.WriteLine($"Средний балл: {grades.Average():F2}");
Console.WriteLine(grades.IsPassed() ? "Сессия сдана" : "Есть задолженности");
return 0;
