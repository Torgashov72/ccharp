using System.Collections.Specialized;
using PilotNotes.Core;

namespace NotesWinForms;

public partial class Form1 : Form
{
    private readonly NotesViewModel _vm;
    private bool _updatingDraftFromVm;

    public Form1()
    {
        InitializeComponent();

        lstNotes.DisplayMember = nameof(Note.Text);

        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var folder = Path.Combine(appData, "PilotNotes", "WinForms");
        var store = new JsonNoteStore(folder);
        _vm = new NotesViewModel(store);

        _vm.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(_vm.CountText))
            {
                lblCount.Text = _vm.CountText;
                UpdateList();
            }
            else if (e.PropertyName == nameof(_vm.SaveState))
            {
                lblSaveState.Text = _vm.SaveState;
            }
            else if (e.PropertyName == nameof(_vm.Status))
            {
                lblStatus.Text = _vm.Status;
            }
            else if (e.PropertyName == nameof(_vm.Draft))
            {
                if (txtDraft.Text != _vm.Draft)
                {
                    _updatingDraftFromVm = true;
                    txtDraft.Text = _vm.Draft;
                    _updatingDraftFromVm = false;
                }
            }
            UpdateButtonsState();
        };

        _vm.VisibleNotes.CollectionChanged += (s, e) => UpdateList();

        btnAdd.Click += (s, e) => _vm.Add();
        btnDelete.Click += (s, e) => _vm.Delete();
        btnSearch.Click += (s, e) => { _vm.Query = txtQuery.Text; _vm.Search(); };
        btnReset.Click += (s, e) => { _vm.ResetSearch(); txtQuery.Text = ""; };
        btnSave.Click += (s, e) => _vm.Save();
        btnLoad.Click += (s, e) => _vm.Load();

        lstNotes.SelectedIndexChanged += (s, e) =>
        {
            if (lstNotes.SelectedItem is Note n)
                _vm.SelectedNote = n;
            else
                _vm.SelectedNote = null;
            UpdateButtonsState();
        };

        txtDraft.TextChanged += (s, e) =>
        {
            if (!_updatingDraftFromVm)
                _vm.Draft = txtDraft.Text;
            UpdateButtonsState();
        };

        _vm.InitialLoad();
        UpdateButtonsState();
    }

    private void UpdateList()
    {
        var items = _vm.VisibleNotes.ToList();
        lstNotes.DataSource = null;
        lstNotes.DataSource = items;
        lstNotes.DisplayMember = nameof(Note.Text);
        lstNotes.ClearSelected();
        _vm.SelectedNote = null;
        UpdateButtonsState();
    }

    private void UpdateButtonsState()
    {
        btnAdd.Enabled = _vm.AddCommand.CanExecute(null);
        btnDelete.Enabled = _vm.DeleteCommand.CanExecute(null);
        btnLoad.Enabled = _vm.LoadCommand.CanExecute(null);
    }
}
