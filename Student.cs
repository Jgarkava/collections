namespace CollectionsApp.Models;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public int Age { get; set; }
    public string Major { get; set; }

    public Student(int id, string fullName, int age, string major)
    {
        Id = id;
        FullName = fullName;
        Age = age;
        Major = major;
    }

    public override string ToString()
    {
        return $"#{Id} - {FullName}, {Age}, {Major}";
    }
}
