using System.Collections.ObjectModel;
using System.Windows.Input;
using StudentPicker.Models;
using StudentPicker.Services;

namespace StudentPicker.ViewModels;

public class ClassViewModel : BaseViewModel
{
    private readonly FileService _fileService;

    private string _newClassName = string.Empty;
    private string _selectedClassName = string.Empty;
    private string _newSelectedClassName = string.Empty;
    private bool _isClassSelected;
    private string _statusMessage = string.Empty;

    // fired when the selected class changes so other ViewModels can react
    public event EventHandler<SchoolClass?>? ClassChanged;
    public event Action? ClassListChanged;

    public ClassViewModel(FileService fileService)
    {
        _fileService = fileService;

        CreateClassCommand = new RelayCommand(CreateClass);
        DeleteClassCommand = new RelayCommand(DeleteClass);
        RenameClassCommand = new RelayCommand(RenameClass);

        LoadClassNames();
    }

    public ObservableCollection<string> ClassNames { get; } = new();

    public string NewClassName
    {
        get => _newClassName;
        set => SetProperty(ref _newClassName, value);
    }

    public string SelectedClassName
    {
        get => _selectedClassName;
        set
        {
            if (SetProperty(ref _selectedClassName, value))
                LoadClass();
        }
    }

    public string NewSelectedClassName
    {
        get => _newSelectedClassName;
        set => SetProperty(ref _newSelectedClassName, value);
    }

    public bool IsClassSelected
    {
        get => _isClassSelected;
        set => SetProperty(ref _isClassSelected, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ICommand CreateClassCommand { get; }
    public ICommand DeleteClassCommand { get; }
    public ICommand RenameClassCommand { get; }

    public void LoadClassNames()
    {
        ClassNames.Clear();
        foreach (string name in _fileService.GetAllClassNames())
            ClassNames.Add(name);
    }

    private void LoadClass()
    {
        if (string.IsNullOrWhiteSpace(SelectedClassName))
        {
            IsClassSelected = false;
            ClassChanged?.Invoke(this, null);
            return;
        }

        SchoolClass? loaded = _fileService.LoadClass(SelectedClassName);
        IsClassSelected = loaded != null;
        StatusMessage = loaded != null
            ? $"Zaladowano klase: {loaded.ClassName}"
            : "Nie udalo sie zaladowac klasy!";

        ClassChanged?.Invoke(this, loaded);
    }

    private void CreateClass()
    {
        if (string.IsNullOrWhiteSpace(NewClassName))
        {
            StatusMessage = "Podaj nazwe klasy!";
            return;
        }

        if (_fileService.ClassExists(NewClassName))
        {
            StatusMessage = "Klasa o tej nazwie juz istnieje!";
            return;
        }

        SchoolClass newClass = new SchoolClass(NewClassName);
        _fileService.SaveClass(newClass);
        ClassNames.Add(NewClassName);
        SelectedClassName = NewClassName;
        NewClassName = string.Empty;
        StatusMessage = $"Utworzono klase: {newClass.ClassName}";
        ClassListChanged?.Invoke();
    }

    private void DeleteClass()
    {
        if (string.IsNullOrWhiteSpace(SelectedClassName))
        {
            StatusMessage = "Wybierz klase do usuniecia!";
            return;
        }

        _fileService.DeleteClass(SelectedClassName);
        ClassNames.Remove(SelectedClassName);
        SelectedClassName = string.Empty;
        IsClassSelected = false;
        StatusMessage = "Usunieto klase";
        ClassChanged?.Invoke(this, null);
        ClassListChanged?.Invoke();
    }

    private void RenameClass()
    {
        if (string.IsNullOrWhiteSpace(SelectedClassName))
        {
            StatusMessage = "Wybierz klase do zmiany nazwy!";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewSelectedClassName))
        {
            StatusMessage = "Podaj nowa nazwe klasy!";
            return;
        }

        if (_fileService.ClassExists(NewSelectedClassName))
        {
            StatusMessage = "Klasa o takiej nazwie juz istnieje!";
            return;
        }

        SchoolClass? loaded = _fileService.LoadClass(SelectedClassName);
        if (loaded == null)
        {
            StatusMessage = "Nie udalo sie zaladowac klasy do zmiany nazwy";
            return;
        }

        string oldName = loaded.ClassName;
        loaded.ClassName = NewSelectedClassName;
        _fileService.SaveClass(loaded);
        _fileService.DeleteClass(oldName);

        int idx = ClassNames.IndexOf(SelectedClassName);
        if (idx >= 0)
            ClassNames[idx] = NewSelectedClassName;

        SelectedClassName = NewSelectedClassName;
        NewSelectedClassName = string.Empty;
        StatusMessage = $"Zmieniono nazwe klasy na: {SelectedClassName}";
        ClassListChanged?.Invoke();
    }
}


