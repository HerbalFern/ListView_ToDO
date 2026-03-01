using System.Collections.ObjectModel;
using apptesttt.Models;

namespace apptesttt;

public partial class MainPage : ContentPage
{
    public ObservableCollection<TodoItem> TodoItems { get; set; } = new();
    private int _nextId = 1;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;

        TodoItems.Add(new TodoItem { Id = _nextId++, Title = "Test Run" });
        TodoItems.Add(new TodoItem { Id = _nextId++, Title = "Run Test" });
    }

    
    private void OnAddClicked(object sender, EventArgs e)
    {
        var text = TaskEntry.Text?.Trim();
        if (string.IsNullOrEmpty(text)) return;

        TodoItems.Add(new TodoItem { Id = _nextId++, Title = text });
        TaskEntry.Text = string.Empty;
    }

    
    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not TodoItem item) return;

        var result = await DisplayPromptAsync(
            title: "Edit Task",
            message: "Update your task:",
            initialValue: item.Title,
            placeholder: "Task title...",
            accept: "Save",
            cancel: "Cancel");

        if (result is null) return;          
        var trimmed = result.Trim();
        if (string.IsNullOrEmpty(trimmed)) return;

        var index = TodoItems.IndexOf(item);
        if (index >= 0)
        {
            TodoItems[index] = new TodoItem
            {
                Id = item.Id,
                Title = trimmed,
                IsCompleted = item.IsCompleted
            };
        }
    }

    
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not TodoItem item) return;

        bool confirmed = await DisplayAlert(
            "Delete Task",
            $"Are you sure you want to delete \"{item.Title}\"?",
            "Delete",
            "Cancel");

        if (confirmed)
            TodoItems.Remove(item);
    }

    // ── Checkbox toggle ───────────────────────────────────────────────────────
    private void OnCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        // The two-way binding on IsCompleted handles the state update automatically.
        // This handler exists in case you want to add extra logic (e.g., sorting).
    }
}