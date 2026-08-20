using ExaminationManagementSystem.Models;

namespace ExaminationManagementSystem.Questions;

public abstract class Question : ICloneable, IComparable<Question>
{
    public string Header { get; set; }
    public string Body { get; set; }
    public int Marks { get; set; }
    public AnswerList Answers { get; set; }
    public AnswerList CorrectAnswers { get; set; }

    public Question() : this("Question", string.Empty, 1)
    {
    }

    public Question(string header, string body, int marks)
    {
        Header = header;
        Body = body;
        Marks = marks;
        Answers = new AnswerList();
        CorrectAnswers = new AnswerList();
    }

    public abstract void ShowQuestion();

    public bool CheckAnswer(AnswerList studentAnswers)
    {
        if (studentAnswers.Count != CorrectAnswers.Count)
        {
            return false;
        }

        for (int i = 0; i < CorrectAnswers.Count; i++)
        {
            bool found = false;

            for (int j = 0; j < studentAnswers.Count; j++)
            {
                if (CorrectAnswers[i].Id == studentAnswers[j].Id)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                return false;
            }
        }

        return true;
    }

    protected void ShowBasicData()
    {
        Console.WriteLine();
        Console.WriteLine(Header);
        Console.WriteLine(Body);
        Console.WriteLine($"Marks: {Marks}");
    }

    public object Clone()
    {
        return MemberwiseClone();
    }

    public int CompareTo(Question? other)
    {
        if (other == null)
        {
            return 1;
        }

        return Marks.CompareTo(other.Marks);
    }

    public override string ToString()
    {
        return $"{Header} - {Body} - Marks: {Marks}";
    }

    public override bool Equals(object? obj)
    {
        Question? other = obj as Question;

        if (other == null)
        {
            return false;
        }

        return Header == other.Header && Body == other.Body && Marks == other.Marks;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Header, Body, Marks);
    }
}
