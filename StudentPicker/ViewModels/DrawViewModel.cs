using System.Windows.Input;
using StudentPicker.Models;
using StudentPicker.Services;

namespace StudentPicker.ViewModels;

// ViewModel responsible for the "Losowanie"
public class DrawViewModel : BaseViewModel
{
    private readonly FileService _fileService;
    private readonly RandomService _randomService;

    private SchoolClass? _currentClass;

    private Student? _drawnStudent;
    private string _statusMessage = string.Empty;

    public event EventHandler? DrawCompleted;

    public DrawViewModel(FileService fileService, RandomService randomService)
    {
        _fileService = fileService;
        _randomService = randomService;

        DrawStudentCommand = new RelayCommand(DrawStudent);
    }

    public Student? DrawnStudent
    {
        get => _drawnStudent;
        private set
        {
            if (SetProperty(ref _drawnStudent, value))
            {
                OnPropertyChanged(nameof(DrawnStudentDisplay));
                OnPropertyChanged(nameof(DrawnStudentName));
                OnPropertyChanged(nameof(DrawnStudentNumber));
            }
        }
    }

    public string DrawnStudentDisplay
    {
        get
        {
            if (_drawnStudent != null)
                return $"{_drawnStudent.Name}\n(Nr {_drawnStudent.Number})";

            if (_currentClass == null || _currentClass.Students.Count == 0)
                return "Najpierw dodaj uczniow do klasy";

            List<Student> available = _randomService.GetAvailableStudents(_currentClass);
            if (available.Count == 0)
                return "Brak uczniow do losowania";

            return "Kliknij przycisk ponizej";
        }
    }

    public string DrawnStudentName
    {
        get
        {
            if (_drawnStudent != null) return _drawnStudent.Name;
            if (_currentClass == null || _currentClass.Students.Count == 0)
                return "Najpierw dodaj uczniow do klasy";
            List<Student> available = _randomService.GetAvailableStudents(_currentClass);
            if (available.Count == 0)
                return "Brak dostepnych uczniow!";
            return "Kliknij przycisk ponizej";
        }
    }

    public string DrawnStudentNumber
    {
        get
        {
            if (_drawnStudent != null) return $"(Nr {_drawnStudent.Number})";
            if (_currentClass == null || _currentClass.Students.Count == 0)
                return " ";
            List<Student> available = _randomService.GetAvailableStudents(_currentClass);
            if (available.Count == 0)
                return "Brak uczniow do losowania";
            return " ";
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ICommand DrawStudentCommand { get; }

    // called by MainViewModel when selected class changes
    public void SetClass(SchoolClass? schoolClass)
    {
        _currentClass = schoolClass;
        DrawnStudent = null;
        OnPropertyChanged(nameof(DrawnStudentDisplay));
        OnPropertyChanged(nameof(DrawnStudentName));
        OnPropertyChanged(nameof(DrawnStudentNumber));
    }

    private void DrawStudent()
    {
        if (_currentClass == null)
        {
            StatusMessage = "Najpierw wybierz klase!";
            return;
        }

        Student? selected = _randomService.SelectRandomStudent(_currentClass);
        if (selected == null)
        {
            StatusMessage = "Brak dostepnych uczniow do losowania!";
            DrawnStudent = null;
            return;
        }

        _fileService.SaveClass(_currentClass);
        DrawnStudent = selected;
        StatusMessage = $"Wylosowano: {selected.Name} (nr {selected.Number})";
        DrawCompleted?.Invoke(this, EventArgs.Empty);
    }
}


