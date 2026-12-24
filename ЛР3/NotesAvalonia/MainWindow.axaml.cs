using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using PilotNotes.Core;

namespace NotesAvalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PilotNotes", "Avalonia");
        var store = new JsonNoteStore(folder);
        var vm = new NotesViewModel(store);
        DataContext = vm;
        vm.InitialLoad();
    }
}
