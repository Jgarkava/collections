using CollectionsApp.Models;
using System.Linq;

Student st1 = new Student(101, "Ana Lopez", 20, "Computer Science");
Student st2 = new Student(102, "Luis Perez", 22, "Mathematics");
Student st3 = new Student(103, "Sara Kim", 21, "Computer Science");
Student st4 = new Student(104, "Omar Diaz", 23, "Engineering");
Student st5 = new Student(105, "Mia Chen", 19, "Biology");


/*
var Students = new List<Student>();
Students.Add(st1);
Students.Add(st2);
Students.AddRange([st3, st4]);

Console.WriteLine($"Student count: {Students.Count}"); 
Console.WriteLine($"First student: {Students[0]}");
Console.WriteLine($"Another way to obtain the first student: {Students.First()}");
Console.WriteLine($"Last student: {Students[Students.Count - 2]}");
Console.WriteLine($"Another way to obtain the last student: {Students.Last()}");

ShowAllStudents();

Students.Insert(1, st5);
Console.WriteLine("New student was inserted");
ShowAllStudents();


Student css = Students.Find(s => s.Major == "Computer Science");


if (css is not null)
    Console.WriteLine($"Found: {css}");


List <Student> OlderStudents = Students.FindAll(s => s.Age >20);
foreach (var s in OlderStudents)
    Console.WriteLine($"Old student found: {s}");


bool hasEngineeringStudent = Students.Exists(s => s.Major.ToLower() == "engineering");
Console.WriteLine($"D0 we have a student with major in Engineering? {hasEngineeringStudent}");

var sortedStudents = Students.OrderBy(s => s.Age).ToList();
Console.WriteLine("Students sorted by age:");

foreach(var s in sortedStudents)
    Console.WriteLine(s);


Students.RemoveAt(0);
ShowAllStudents();

Students.Clear();
ShowAllStudents();

void ShowAllStudents()
{
    Console.WriteLine("All students:");
    foreach(var s in Students)
    {
        Console.WriteLine(s);
    }
}
*/



Queue<Student> Students = new Queue<Student>();


Students.Enqueue(st1);
Students.Enqueue(st2);
Students.Enqueue(st3);

Console.WriteLine($"Queue size: {Students.Count}");


var Sara = Students.Contains(st3);
Console.WriteLine($"Is Sara in the queue? {Sara}");


if(Students.TryPeek(out Student? nextStudent))
{
    Console.WriteLine($"Next student that will be processed: {nextStudent}");
    Console.WriteLine($"Queue size: {Students.Count}");
}else { Console.WriteLine ("The queue is empty"); }

var processedStudent = Students.Dequeue();
Console.WriteLine($"Student that is being processed: {processedStudent}");
Console.WriteLine($"Queue size: {Students.Count}");


Students.Clear();
Console.WriteLine($"Queue size: {Students.Count}");