using ExaminationManagementSystem.Models;

namespace ExaminationManagementSystem.Exams;

public class FinalExam : Exam
{
    public FinalExam() : base()
    {
    }

    public FinalExam(int time, Subject subject, string fileName)
        : base(time, subject, fileName)
    {
    }

    public override void ShowExam()
    {
        Console.WriteLine();
        Console.WriteLine("===== Final Exam =====");
        Console.WriteLine($"Subject: {Subject.Name}");
        Console.WriteLine($"Time: {Time} minutes");

        ChangeMode(ExamMode.Starting);
        StartExam();
        ChangeMode(ExamMode.Finished);

        Console.WriteLine();
        Console.WriteLine("Final Exam Finished.");
    }
}
