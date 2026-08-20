using ExaminationManagementSystem.Models;
using ExaminationManagementSystem.Questions;

namespace ExaminationManagementSystem.Exams;

public delegate void ExamStartedHandler(Exam exam);

public abstract class Exam : ICloneable, IComparable<Exam>
{
    public int Time { get; set; }
    public int NumberOfQuestions
    {
        get { return Questions.Count; }
    }

    public Subject Subject { get; set; }
    public QuestionList<Question> Questions { get; set; }
    public Dictionary<Question, AnswerList> QuestionAnswerDictionary { get; set; }
    public ExamMode Mode { get; private set; }

    public event ExamStartedHandler? OnExamStarted;

    public Exam() : this(30, new Subject(), "questions.txt")
    {
    }

    public Exam(int time, Subject subject, string fileName)
    {
        Time = time;
        Subject = subject;
        Questions = new QuestionList<Question>(fileName);
        QuestionAnswerDictionary = new Dictionary<Question, AnswerList>();
        Mode = ExamMode.Queued;

        SubscribeStudents();
    }

    private void SubscribeStudents()
    {
        foreach (Student student in Subject.Students)
        {
            OnExamStarted += student.ExamStarted;
        }
    }

    public void ChangeMode(ExamMode mode)
    {
        Mode = mode;

        if (Mode == ExamMode.Starting && OnExamStarted != null)
        {
            OnExamStarted(this);
        }
    }

    protected void StartExam()
    {
        QuestionAnswerDictionary.Clear();

        foreach (Question question in Questions)
        {
            question.ShowQuestion();
            AnswerList studentAnswers = ReadStudentAnswers(question);
            QuestionAnswerDictionary.Add(question, studentAnswers);
        }
    }

    private AnswerList ReadStudentAnswers(Question question)
    {
        AnswerList selectedAnswers = new AnswerList();

        Console.Write("Your answer: ");
        string input = Console.ReadLine() ?? string.Empty;
        string[] values = input.Split(',');

        foreach (string value in values)
        {
            int answerId;

            if (int.TryParse(value.Trim(), out answerId))
            {
                foreach (Answer answer in question.Answers)
                {
                    if (answer.Id == answerId)
                    {
                        selectedAnswers.Add(answer);
                        break;
                    }
                }
            }
        }

        return selectedAnswers;
    }

    protected int CalculateGrade()
    {
        int grade = 0;

        foreach (KeyValuePair<Question, AnswerList> item in QuestionAnswerDictionary)
        {
            if (item.Key.CheckAnswer(item.Value))
            {
                grade += item.Key.Marks;
            }
        }

        return grade;
    }

    protected int GetTotalMarks()
    {
        int totalMarks = 0;

        foreach (Question question in Questions)
        {
            totalMarks += question.Marks;
        }

        return totalMarks;
    }

    public abstract void ShowExam();

    public object Clone()
    {
        return MemberwiseClone();
    }

    public int CompareTo(Exam? other)
    {
        if (other == null)
        {
            return 1;
        }

        return Time.CompareTo(other.Time);
    }

    public override string ToString()
    {
        return $"{GetType().Name} - {Subject.Name} - {NumberOfQuestions} Questions";
    }

    public override bool Equals(object? obj)
    {
        Exam? other = obj as Exam;

        if (other == null)
        {
            return false;
        }

        return Time == other.Time && Subject.Id == other.Subject.Id && GetType() == other.GetType();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Time, Subject.Id, GetType());
    }
}
