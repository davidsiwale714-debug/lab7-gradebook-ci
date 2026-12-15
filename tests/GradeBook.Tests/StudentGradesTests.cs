using GradeBook.Library;

namespace GradeBook.Tests;

public class StudentGradesTests
{
    [Theory]
    [InlineData(new[] { 5, 4, 3 }, 4.0)]
    [InlineData(new[] { 5 }, 5.0)]
    [InlineData(new[] { 3, 4 }, 3.5)]
    public void Average_ReturnsMean(int[] marks, double expected)
    {
        var grades = Create(marks);
        Assert.Equal(expected, grades.Average(), 3);
    }

    [Fact]
    public void Average_WithoutMarks_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Create().Average());

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    public void Add_MarkOutOfRange_Throws(int mark) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().Add(mark));

    [Fact]
    public void IsPassed_AllMarksPositive_ReturnsTrue() => Assert.True(Create(3, 4, 5).IsPassed());

    [Fact]
    public void IsPassed_WithTwo_ReturnsFalse() => Assert.False(Create(5, 2).IsPassed());

    [Fact]
    public void IsPassed_WithoutMarks_ReturnsFalse() => Assert.False(Create().IsPassed());

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyName_Throws(string name) =>
        Assert.Throws<ArgumentException>(() => new StudentGrades(name));

    private static StudentGrades Create(params int[] marks)
    {
        var grades = new StudentGrades("Тест");
        foreach (var mark in marks)
            grades.Add(mark);
        return grades;
    }
}
