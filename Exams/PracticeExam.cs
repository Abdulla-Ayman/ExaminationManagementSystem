using ExaminationManagementSystem.Models;
using ExaminationManagementSystem.Questions;

namespace ExaminationManagementSystem.Exams;

public class PracticeExam : Exam
{
    public PracticeExam() : base()
    {
    }

    public PracticeExam(int time, Subject subject, string fileName)
        : base(time, subject, fileName)
    {
    }

    public override void ShowExam()
    {
        Console.WriteLine();
        Console.WriteLine("===== Practice Exam =====");
        Console.WriteLine($"Subject: {Subject.Name}");
        Console.WriteLine($"Time: {Time} minutes");

        ChangeMode(ExamMode.Starting);
        StartExam();
        ChangeMode(ExamMode.Finished);

        Console.WriteLine();
        Console.WriteLine($"Your Grade: {CalculateGrade()} / {GetTotalMarks()}");
        Console.WriteLine("Correct Answers:");

        foreach (Question question in Questions)
        {
            Console.Write($"{question.Body}: ");

            foreach (Answer answer in question.CorrectAnswers)
            {
                Console.Write($"{answer.Text} ");
            }

            Console.WriteLine();
        }
    }
}
