using ExaminationManagementSystem.Exams;

namespace ExaminationManagementSystem.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Student() : this(0, string.Empty)
    {
    }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void ExamStarted(Exam exam)
    {
        Console.WriteLine($"Notification for {Name}: {exam.Subject.Name} exam has started.");
    }

    public override string ToString()
    {
        return $"{Id} - {Name}";
    }
}
