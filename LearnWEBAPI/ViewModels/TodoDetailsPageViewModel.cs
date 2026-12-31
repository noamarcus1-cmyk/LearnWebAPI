using System.Windows.Input;
using LearnWebAPI.Models;
using LearnWebAPI.Services;

namespace LearnWebAPI.ViewModels;

public class TodoDetailsPageViewModel : BaseViewModel
{
    private readonly TodoApiService _todoService;
    private string _todoIdText = string.Empty;
    private Todo? _selectedTodo;
    private bool _hasResult;

    public TodoDetailsPageViewModel(TodoApiService todoService)
    {
        _todoService = todoService;
        LoadTodoCommand = new Command(async () => await ExecuteLoadTodoAsync());
    }

    public string TodoIdText
    {
        get => _todoIdText;
        set
        {
            if (_todoIdText == value) return;
            _todoIdText = value;
            OnPropertyChanged();
        }
    }

    public Todo? SelectedTodo
    {
        get => _selectedTodo;
        set
        {
            if (_selectedTodo == value) return;
            _selectedTodo = value;
            OnPropertyChanged();
        }
    }

    public bool HasResult
    {
        get => _hasResult;
        set
        {
            if (_hasResult == value) return;
            _hasResult = value;
            OnPropertyChanged();
        }
    }

    public ICommand LoadTodoCommand { get; }

    private async Task ExecuteLoadTodoAsync()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
        HasResult = false;
        SelectedTodo = null;

        if (!int.TryParse(TodoIdText, out int id) || id <= 0)
        {
            ErrorMessage = "נא להזין מספר מזהה (ID) תקין וחיובי.";
            return;
        }

        IsLoading = true;
        try
        {
            var todo = await _todoService.GetTodoByIdAsync(id);
            if (todo == null)
            {
                ErrorMessage = $"לא נמצאה משימה עם מזהה {id}.";
                return;
            }

            SelectedTodo = todo;
            HasResult = true;
            StatusMessage = $"המשימה #{todo.Id} נטענה בהצלחה!";
        }
        finally
        {
            IsLoading = false;
        }
    }
}