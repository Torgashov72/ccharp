namespace RaceLog;

public partial class Form1 : Form
{
    private readonly string _dbPath;
    private readonly RaceRepository _repository;
    private List<RaceResult> _allResults = new();
    private readonly BindingSource _source = new();

    public Form1()
    {
        InitializeComponent();

        string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string folder = Path.Combine(appData, "RaceLogLab2");
        Directory.CreateDirectory(folder);
        _dbPath = Path.Combine(folder, "racelog.db");
        lblStorage.Text = $"База данных: {_dbPath}";

        _repository = new RaceRepository(_dbPath);

        cmbCar.Items.Clear();
        cmbCar.Items.AddRange(RaceRules.Cars);
        cmbCar.SelectedIndex = 0;

        cmbTrack.Items.Clear();
        cmbTrack.Items.AddRange(RaceRules.Tracks);
        cmbTrack.SelectedIndex = 0;

        cmbTrackFilter.Items.Clear();
        cmbTrackFilter.Items.Add("Все трассы");
        cmbTrackFilter.Items.AddRange(RaceRules.Tracks);
        cmbTrackFilter.SelectedIndex = 0;

        gridResults.AutoGenerateColumns = false;
        gridResults.ReadOnly = true;
        gridResults.AllowUserToAddRows = false;
        gridResults.MultiSelect = false;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        _source.DataSource = _allResults;
        gridResults.DataSource = _source;

        Reload();
    }

    private void Reload()
    {
        _allResults = _repository.GetAll();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var visible = RaceQuery.Apply(_allResults, txtSearch.Text, cmbTrackFilter.Text);
        _source.DataSource = visible;
        gridResults.ClearSelection();
        lblStatus.Text = $"Показано: {visible.Count}. Всего: {_allResults.Count}";
    }

    private void ResetFilterAndReload()
    {
        txtSearch.Clear();
        cmbTrackFilter.SelectedIndex = 0;
        Reload();
    }

    private RaceResult ReadInput(long id)
    {
        string driver = txtDriver.Text.Trim();
        string car = cmbCar.Text;
        string track = cmbTrack.Text;

        if (!int.TryParse(txtSeconds.Text.Trim(), out int lapSeconds))
        {
            throw new ArgumentException("Время должно быть целым числом");
        }

        return new RaceResult
        {
            Id = id,
            Driver = driver,
            Car = car,
            Track = track,
            LapSeconds = lapSeconds
        };
    }

    private void ClearInput()
    {
        txtDriver.Clear();
        txtSeconds.Clear();
        cmbCar.SelectedIndex = 0;
        cmbTrack.SelectedIndex = 0;
        gridResults.ClearSelection();
        txtDriver.Focus();
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            var row = ReadInput(0);
            long newId = _repository.Add(row);
            Reload();
            ClearInput();
            lblStatus.Text = $"Добавлено. Id={newId}. Всего: {_allResults.Count}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (gridResults.SelectedRows.Count == 0 || gridResults.CurrentRow?.DataBoundItem is not RaceResult selected)
        {
            lblStatus.Text = "Выберите запись";
            return;
        }

        try
        {
            var row = ReadInput(selected.Id);
            _repository.Update(row);
            Reload();
            ClearInput();
            lblStatus.Text = $"Обновлено. Id={row.Id}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (gridResults.SelectedRows.Count == 0 || gridResults.CurrentRow?.DataBoundItem is not RaceResult selected)
        {
            lblStatus.Text = "Выберите запись";
            return;
        }

        var answer = MessageBox.Show(
            $"Удалить запись Id={selected.Id} ({selected.Driver})?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes) return;

        try
        {
            _repository.Delete(selected.Id);
            Reload();
            ClearInput();
            lblStatus.Text = $"Удалено. Всего: {_allResults.Count}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearInput();
        lblStatus.Text = "Поля очищены";
    }

    private void btnReload_Click(object? sender, EventArgs e)
    {
        Reload();
    }

    private void btnFilter_Click(object? sender, EventArgs e)
    {
        ApplyFilter();
    }

    private void btnResetFilter_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbTrackFilter.SelectedIndex = 0;
        ApplyFilter();
    }

    private void SaveExport(bool isJson)
    {
        using var dlg = new SaveFileDialog();
        dlg.Filter = isJson ? "JSON|*.json" : "XML|*.xml";
        if (dlg.ShowDialog() != DialogResult.OK) return;

        if (Path.GetFullPath(dlg.FileName).Equals(Path.GetFullPath(_dbPath), StringComparison.OrdinalIgnoreCase))
        {
            lblStatus.Text = "Нельзя перезаписать базу данных";
            return;
        }

        try
        {
            var all = _repository.GetAll();
            if (isJson)
                RaceTransfer.SaveJson(dlg.FileName, all);
            else
                RaceTransfer.SaveXml(dlg.FileName, all);

            lblStatus.Text = $"Сохранено: {all.Count} записей";
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
        }
    }

    private void LoadImport(bool isJson)
    {
        using var dlg = new OpenFileDialog();
        dlg.Filter = isJson ? "JSON|*.json" : "XML|*.xml";
        if (dlg.ShowDialog() != DialogResult.OK) return;

        List<RaceResult> imported;
        try
        {
            imported = isJson ? RaceTransfer.LoadJson(dlg.FileName) : RaceTransfer.LoadXml(dlg.FileName);
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка чтения: " + ex.Message;
            return;
        }

        try
        {
            RaceRules.ValidateImport(imported);
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка данных: " + ex.Message;
            return;
        }

        var confirm = MessageBox.Show(
            $"Заменить весь журнал ({_allResults.Count} записей) на импортируемый ({imported.Count} записей)?",
            "Подтверждение замены",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        try
        {
            _repository.ReplaceAll(imported);
            ResetFilterAndReload();
            lblStatus.Text = $"Восстановлено: {imported.Count} записей";
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
        }
    }

    private void btnSaveJson_Click(object? sender, EventArgs e) => SaveExport(true);

    private void btnSaveXml_Click(object? sender, EventArgs e) => SaveExport(false);

    private void btnLoadJson_Click(object? sender, EventArgs e) => LoadImport(true);

    private void btnLoadXml_Click(object? sender, EventArgs e) => LoadImport(false);

    private void gridResults_SelectionChanged(object? sender, EventArgs e)
    {
        if (gridResults.SelectedRows.Count > 0 && gridResults.CurrentRow?.DataBoundItem is RaceResult row)
        {
            txtDriver.Text = row.Driver;
            cmbCar.Text = row.Car;
            cmbTrack.Text = row.Track;
            txtSeconds.Text = row.LapSeconds.ToString();
        }
    }
}
