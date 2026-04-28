namespace StudentPicker.Models;

public class Student
{
    public int Number { get; set; }
    public string Name { get; set; } = string.Empty;

    public Student()
    {
        // used by FileService parsing
    }

    public Student(int number, string name)
    {
        Number = number;
        Name = name;
    }
}


