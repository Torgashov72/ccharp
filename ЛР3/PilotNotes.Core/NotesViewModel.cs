namespace PilotNotes.Core;

using System.ComponentModel;
using System.Collections.ObjectModel;

public class NotesViewModel : INotifyPropertyChanged
{
    private readonly INoteStore _store;
    private List<Note> allNotes = new();
    private string draft = "";
    private string query = "";
    private Note? selectedNote;
    private string status = "";
    private bool isDirty = false;

    public NotesViewModel(INoteStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        AddCommand = new RelayCommand(Add, () => !string.IsNullOrWhiteSpace(Draft));
        DeleteCommand = new RelayCommand(Delete, () => SelectedNote is not null);
        SearchCommand = new RelayCommand(Search, () => true);
        ResetSearchCommand = new RelayCommand(ResetSearch, () => true);
        SaveCommand = new RelayCommand(Save, () => true);
        LoadCommand = new RelayCommand(Load, () => !IsDirty);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string Draft
    {
        get => draft;
        set
        {
            if (draft == value) return;
            draft = value ?? "";
            Changed(nameof(Draft));
            AddCommand.Refresh();
        }
    }

    public string Query
    {
        get => query;
        set
        {
            if (query == value) return;
            query = value ?? "";
            Changed(nameof(Query));
        }
    }

    public Note? SelectedNote
    {
        get => selectedNote;
        set
        {
            if (selectedNote == value) return;
            selectedNote = value;
            Changed(nameof(SelectedNote));
            DeleteCommand.Refresh();
        }
    }

    public string Status
    {
        get => status;
        set
        {
            if (status == value) return;
            status = value ?? "";
            Changed(nameof(Status));
        }
    }

    public bool IsDirty
    {
        get => isDirty;
        private set
        {
            if (isDirty == value) return;
            isDirty = value;
            Changed(nameof(IsDirty));
            Changed(nameof(SaveState));
            LoadCommand.Refresh();
        }
    }

    public string CountText => $"Показано: {VisibleNotes.Count}. Всего: {allNotes.Count}";
    public string SaveState => IsDirty ? "Есть несохранённые изменения" : "Сохранено";

    public ObservableCollection<Note> VisibleNotes { get; } = new();

    public RelayCommand AddCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand SearchCommand { get; }
    public RelayCommand ResetSearchCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand LoadCommand { get; }

    public void RebuildVisible()
    {
        var visible = NoteRules.Find(allNotes, Query);
        SelectedNote = null;
        VisibleNotes.Clear();
        foreach (var n in visible) VisibleNotes.Add(n);
        Changed(nameof(CountText));
    }

    public void Add()
    {
        try
        {
            var clean = NoteRules.CleanText(Draft);
            var note = new Note { Id = NoteRules.NextId(allNotes), Text = clean };
            allNotes.Add(note);
            Draft = "";
            IsDirty = true;
            RebuildVisible();
            Status = $"Добавлено. Id={note.Id}. Всего: {allNotes.Count}";
        }
        catch (Exception ex)
        {
            Status = ex.Message;
        }
    }

    public void Delete()
    {
        if (SelectedNote is null) { Status = "Выберите заметку"; return; }
        var target = allNotes.FirstOrDefault(n => n.Id == SelectedNote.Id);
        if (target is null) { Status = "Заметка не найдена"; return; }
        allNotes.Remove(target);
        SelectedNote = null;
        IsDirty = true;
        RebuildVisible();
        Status = $"Удалено. Всего: {allNotes.Count}";
    }

    public void Search() => RebuildVisible();

    public void ResetSearch()
    {
        Query = "";
        Changed(nameof(Query));
        RebuildVisible();
    }

    public void Save()
    {
        try
        {
            _store.Save(allNotes);
            IsDirty = false;
            Status = $"Сохранено: {allNotes.Count} заметок";
        }
        catch (Exception ex)
        {
            Status = "Ошибка записи: " + ex.Message;
        }
    }

    public void Load()
    {
        if (IsDirty) { Status = "Сначала сохраните изменения"; return; }
        try
        {
            var loaded = _store.Load();
            allNotes = loaded;
            Query = "";
            Draft = "";
            Changed(nameof(Query));
            Changed(nameof(Draft));
            RebuildVisible();
            Status = $"Загружено: {allNotes.Count} заметок";
        }
        catch (Exception ex)
        {
            Status = "Ошибка чтения: " + ex.Message;
        }
    }

    // Начальная загрузка (вызывается один раз при старте).
    public void InitialLoad()
    {
        try
        {
            allNotes = _store.Load();
        }
        catch
        {
            allNotes = new List<Note>();
        }
        RebuildVisible();
        Status = $"Загружено: {allNotes.Count} заметок";
    }
}
