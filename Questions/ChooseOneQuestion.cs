using ExaminationManagementSystem.Models;

namespace ExaminationManagementSystem.Questions;

public class ChooseOneQuestion : Question
{
    public ChooseOneQuestion() : this("Choose One", string.Empty, 1, new AnswerList(), 0)
    {
    }

    public ChooseOneQuestion(string header, string body, int marks, AnswerList answers, int correctAnswerId)
        : base(header, body, marks)
    {
        Answers = answers;

        foreach (Answer answer in Answers)
        {
            if (answer.Id == correctAnswerId)
            {
                CorrectAnswers.Add(answer);
                break;
            }
        }
    }

    public override void ShowQuestion()
    {
        ShowBasicData();

        foreach (Answer answer in Answers)
        {
            Console.WriteLine(answer);
        }
    }
}
