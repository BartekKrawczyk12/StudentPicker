using System.ComponentModel;
using StudentPicker.Services;

namespace StudentPicker.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly FileService _fileService = new FileService();
    private readonly RandomService _randomService = new RandomService();

    private string _statusMessage = "Wybierz lub utworz klase";

    public MainViewModel()
    {
        Class = new ClassViewModel(_fileService);
        StudentList = new StudentListViewModel(_fileService);
        Draw = new DrawViewModel(_fileService, _randomService);

        Class.ClassChanged += (_, schoolClass) =>
        {
            StudentList.SetClass(schoolClass);
            Draw.SetClass(schoolClass);
            StatusMessage = Class.StatusMessage;
        };

        Class.PropertyChanged += OnChildViewModelPropertyChanged;
        StudentList.PropertyChanged += OnChildViewModelPropertyChanged;
        Draw.PropertyChanged += OnChildViewModelPropertyChanged;

        Draw.DrawCompleted += (_, _) => { StatusMessage = Draw.StatusMessage; };
    }

    public ClassViewModel Class { get; }
    public StudentListViewModel StudentList { get; }
    public DrawViewModel Draw { get; }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    private void OnChildViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ClassViewModel.StatusMessage) &&
            e.PropertyName != nameof(StudentListViewModel.StatusMessage) &&
            e.PropertyName != nameof(DrawViewModel.StatusMessage))
        {
            return;
        }

        switch (sender)
        {
            case ClassViewModel classViewModel:
                StatusMessage = classViewModel.StatusMessage;
                break;
            case StudentListViewModel studentListViewModel:
                StatusMessage = studentListViewModel.StatusMessage;
                break;
            case DrawViewModel drawViewModel:
                StatusMessage = drawViewModel.StatusMessage;
                break;
        }
    }
}

