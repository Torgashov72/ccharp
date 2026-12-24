using PilotNotes.Core;

namespace NotesMaui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        var folder = Path.Combine(FileSystem.Current.AppDataDirectory, "PilotNotes", "Maui");
        var store = new JsonNoteStore(folder);
        var vm = new NotesViewModel(store);
        BindingContext = vm;
        vm.InitialLoad();
    }
}
