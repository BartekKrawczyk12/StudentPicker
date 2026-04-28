using StudentPicker.Models;

namespace StudentPicker.ViewModels;

public class StudentViewModel : BaseViewModel
{
    private readonly Student _student;

    public event EventHandler? NameChanged;

    public StudentViewModel(Student student)
    {
        _student = student;
    }

    public int Number => _student.Number;
    
    public string Name
    {
        get => _student.Name;
        set
        {
            if (_student.Name != value)
            {
                _student.Name = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayText));
                NameChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public string DisplayText => $"{Number}. {Name}";
}

