namespace ToDoList_Marbella;

using System.Collections.ObjectModel;

public partial class MainPage : ContentPage
{
    // ObservableCollection automatically notifies ListView of changes
    private ObservableCollection<ToDoClass> _toDoList = new ObservableCollection<ToDoClass>();

    // Tracks the item currently being edited (null = not editing)
    private ToDoClass? _editingItem = null;

    // Auto-increment ID counter
    private int _nextId = 1;

    public MainPage()
    {
        InitializeComponent();

        // Bind the ListView's source to our ObservableCollection
        todoLV.ItemsSource = _toDoList;

        // Set initial empty state
        RefreshEmptyState();
    }

    // ─────────────────────────────────────────────
    // ADD
    // ─────────────────────────────────────────────
    private void AddToDoItem(object sender, EventArgs e)
    {
        string title  = titleEntry.Text?.Trim() ?? string.Empty;
        string detail = detailsEditor.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(title))
        {
            DisplayAlert("Oops!", "Please enter a title for your task.", "OK");
            return;
        }

        var newItem = new ToDoClass
        {
            id     = _nextId++,
            title  = title,
            detail = detail
        };

        _toDoList.Add(newItem);
        ClearInputs();
        RefreshEmptyState();
    }

    // ─────────────────────────────────────────────
    // SELECT — deselect immediately to avoid highlight
    // ─────────────────────────────────────────────
    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        todoLV.SelectedItem = null;
    }

    // ─────────────────────────────────────────────
    // TAP — load item into inputs for editing
    // ─────────────────────────────────────────────
    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is not ToDoClass tapped) return;

        _editingItem = tapped;

        titleEntry.Text    = tapped.title;
        detailsEditor.Text = tapped.detail;

        // Switch to edit mode buttons
        addBtn.IsVisible    = false;
        editBtn.IsVisible   = true;
        cancelBtn.IsVisible = true;
    }

    // ─────────────────────────────────────────────
    // EDIT (Save)
    // ─────────────────────────────────────────────
    private void EditToDoItem(object sender, EventArgs e)
    {
        if (_editingItem is null) return;

        string title  = titleEntry.Text?.Trim() ?? string.Empty;
        string detail = detailsEditor.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(title))
        {
            DisplayAlert("Oops!", "Title cannot be empty.", "OK");
            return;
        }

        // INotifyPropertyChanged propagates update to the ListView automatically
        _editingItem.title  = title;
        _editingItem.detail = detail;

        _editingItem = null;
        ClearInputs();
        ResetButtons();
        RefreshEmptyState();
    }

    // ─────────────────────────────────────────────
    // CANCEL EDIT
    // ─────────────────────────────────────────────
    private void CancelEdit(object sender, EventArgs e)
    {
        _editingItem = null;
        ClearInputs();
        ResetButtons();
    }

    // ─────────────────────────────────────────────
    // DELETE
    // ─────────────────────────────────────────────
    private async void DeleteToDoItem(object sender, EventArgs e)
    {
        if (sender is not Button btn) return;

        if (!int.TryParse(btn.ClassId, out int itemId)) return;

        var itemToDelete = _toDoList.FirstOrDefault(t => t.id == itemId);
        if (itemToDelete is null) return;

        bool confirmed = await DisplayAlert(
            "Delete Task",
            $"Delete \"{itemToDelete.title}\"?",
            "Delete", "Cancel");

        if (!confirmed) return;

        // If we were editing this item, cancel edit mode first
        if (_editingItem?.id == itemId)
        {
            _editingItem = null;
            ClearInputs();
            ResetButtons();
        }

        _toDoList.Remove(itemToDelete);
        RefreshEmptyState();
    }

    // ─────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────

    // Shows the empty state label when there are no tasks,
    // and shows the ListView when there is at least one task.
    private void RefreshEmptyState()
    {
        bool hasItems = _toDoList.Count > 0;
        todoLV.IsVisible    = hasItems;
        emptyState.IsVisible = !hasItems;
    }

    private void ClearInputs()
    {
        titleEntry.Text    = string.Empty;
        detailsEditor.Text = string.Empty;
    }

    private void ResetButtons()
    {
        addBtn.IsVisible    = true;
        editBtn.IsVisible   = false;
        cancelBtn.IsVisible = false;
    }
}