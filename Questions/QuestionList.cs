namespace ExaminationManagementSystem.Questions;

public class QuestionList<T> : List<T> where T : Question
{
    private string fileName;

    public QuestionList(string fileName)
    {
        this.fileName = fileName;
    }

    public new void Add(T question)
    {
        base.Add(question);

        using (TextWriter writer = new StreamWriter(fileName, true))
        {
            writer.WriteLine(question.ToString());
        }
    }

    public string ReadQuestionsFromFile()
    {
        if (!File.Exists(fileName))
        {
            return string.Empty;
        }

        using (TextReader reader = new StreamReader(fileName))
        {
            return reader.ReadToEnd();
        }
    }
}
