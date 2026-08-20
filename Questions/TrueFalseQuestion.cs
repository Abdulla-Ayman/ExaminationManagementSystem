using ExaminationManagementSystem.Models;

namespace ExaminationManagementSystem.Questions;

public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion() : this("True / False", string.Empty, 1, true)
    {
    }

    public TrueFalseQuestion(string header, string body, int marks, bool correctAnswer)
        : base(header, body, marks)
    {
        Answer trueAnswer = new Answer(1, "True");
        Answer falseAnswer = new Answer(2, "False");

        Answers.Add(trueAnswer);
        Answers.Add(falseAnswer);

        if (correctAnswer)
        {
            CorrectAnswers.Add(trueAnswer);
        }
        else
        {
            CorrectAnswers.Add(falseAnswer);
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
