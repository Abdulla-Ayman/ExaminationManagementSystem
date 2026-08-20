using ExaminationManagementSystem.Models;

namespace ExaminationManagementSystem.Questions;

public class ChooseAllQuestion : Question
{
    public ChooseAllQuestion() : this("Choose All", string.Empty, 1, new AnswerList(), new int[0])
    {
    }

    public ChooseAllQuestion(string header, string body, int marks, AnswerList answers, int[] correctAnswerIds)
        : base(header, body, marks)
    {
        Answers = answers;

        foreach (int id in correctAnswerIds)
        {
            foreach (Answer answer in Answers)
            {
                if (answer.Id == id)
                {
                    CorrectAnswers.Add(answer);
                    break;
                }
            }
        }
    }

    public override void ShowQuestion()
    {
        ShowBasicData();
        Console.WriteLine("Choose more than one answer using comma, for example: 1,3");

        foreach (Answer answer in Answers)
        {
            Console.WriteLine(answer);
        }
    }
}
