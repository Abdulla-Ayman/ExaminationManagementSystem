using ExaminationManagementSystem.Exams;
using ExaminationManagementSystem.Models;
using ExaminationManagementSystem.Questions;

namespace ExaminationManagementSystem;

internal class Program
{
    static void Main(string[] args)
    {
        Subject subject = new Subject(1, "C# Basics");

        subject.AddStudent(new Student(1, "Ahmed"));
        subject.AddStudent(new Student(2, "Mariam"));

        PracticeExam practiceExam = new PracticeExam(20, subject, "practice_questions.txt");
        FinalExam finalExam = new FinalExam(30, subject, "final_questions.txt");

        AddQuestions(practiceExam);
        AddQuestions(finalExam);

        Console.WriteLine("Examination Management System");
        Console.WriteLine("1- Practice Exam");
        Console.WriteLine("2- Final Exam");
        Console.Write("Choose exam type: ");

        string choice = Console.ReadLine() ?? string.Empty;

        if (choice == "1")
        {
            practiceExam.ShowExam();
        }
        else if (choice == "2")
        {
            finalExam.ShowExam();
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }

    static void AddQuestions(Exam exam)
    {
        TrueFalseQuestion question1 = new TrueFalseQuestion(
            "True / False",
            "C# is an object-oriented programming language.",
            2,
            true);

        exam.Questions.Add(question1);

        AnswerList chooseOneAnswers = new AnswerList();
        chooseOneAnswers.Add(new Answer(1, "class"));
        chooseOneAnswers.Add(new Answer(2, "return"));
        chooseOneAnswers.Add(new Answer(3, "break"));
        chooseOneAnswers.Add(new Answer(4, "continue"));

        ChooseOneQuestion question2 = new ChooseOneQuestion(
            "Choose One",
            "Which keyword is used to create a class in C#?",
            2,
            chooseOneAnswers,
            1);

        exam.Questions.Add(question2);

        AnswerList chooseAllAnswers = new AnswerList();
        chooseAllAnswers.Add(new Answer(1, "int"));
        chooseAllAnswers.Add(new Answer(2, "bool"));
        chooseAllAnswers.Add(new Answer(3, "string"));
        chooseAllAnswers.Add(new Answer(4, "double"));

        int[] correctAnswers = { 1, 2, 4 };

        ChooseAllQuestion question3 = new ChooseAllQuestion(
            "Choose All",
            "Choose the value types:",
            3,
            chooseAllAnswers,
            correctAnswers);

        exam.Questions.Add(question3);
    }
}
