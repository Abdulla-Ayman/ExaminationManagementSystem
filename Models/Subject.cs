namespace ExaminationManagementSystem.Models;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Student> Students { get; set; }

    public Subject() : this(0, string.Empty)
    {
    }

    public Subject(int id, string name)
    {
        Id = id;
        Name = name;
        Students = new List<Student>();
    }

    public void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public override string ToString()
    {
        return $"{Id} - {Name}";
    }
}
