using StudentPicker.Models;

namespace StudentPicker.Services;

public class RandomService
{
    private readonly Random _random;

    public RandomService()
    {
        _random = new Random();
    }
    
    public Student? SelectRandomStudent(SchoolClass schoolClass)
    {
        List<Student> availableStudents = GetAvailableStudents(schoolClass);
        
        if (availableStudents.Count == 0)
        {
            return null;
        }

        int index = _random.Next(availableStudents.Count);
        return availableStudents[index];
    }
    
    public List<Student> GetAvailableStudents(SchoolClass schoolClass)
    {
        return schoolClass.Students.ToList();
    }
}

