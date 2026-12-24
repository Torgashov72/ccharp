using System.Diagnostics;

namespace RaceLog;

public partial class Form1 : Form
{
    private readonly RaceTransfer _transfer = new();
    private List<RaceResult> allRows = new();
    private readonly BindingSource _source = new();
    private CancellationTokenSource? active;
    private int _pingCount;

    public Form1()
    {
        InitializeComponent();

        cmbTrack.Items.Clear();
        cmbTrack.Items.Add("Все трассы");
        cmbTrack.Items.AddRange(RaceRules.Tracks);
        cmbTrack.SelectedIndex = 0;

        gridResults.AutoGenerateColumns = false;
        gridResults.ReadOnly = true;
        gridResults.AllowUserToAddRows = false;
        gridResults.MultiSelect = false;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        _source.DataSource = allRows;
        gridResults.DataSource = _source;

        lblCount.Text = "Показано: 0. Всего: 0";
        lblPing.Text = "Нажатий: 0";
        lblStatus.Text = "Выберите источник данных";
        lblTime.Text = "";
        btnCancel.Enabled = false;
    }

    private void BeginOperation()
    {
        if (active is not null) return;

        active = new CancellationTokenSource();
        btnLoad.Enabled = false;
        btnExport.Enabled = false;
        btnChoose.Enabled = false;
        chkSlow.Enabled = false;
        btnCancel.Enabled = true;
        bar.Value = 0;
        bar.Style = ProgressBarStyle.Continuous;
        lblStatus.Text = "";
        lblTime.Text = "";
    }

    private void EndOperation(Stopwatch sw, string finalStatus)
    {
        active?.Dispose();
        active = null;
        btnLoad.Enabled = true;
        btnExport.Enabled = true;
        btnChoose.Enabled = true;
        chkSlow.Enabled = true;
        btnCancel.Enabled = false;
        lblTime.Text = $"Время: {sw.Elapsed.TotalSeconds:F2} с";
        lblStatus.Text = finalStatus;
    }

    private void ApplyFilter()
    {
        var track = cmbTrack.Text;
        List<RaceResult> visible;
        if (string.IsNullOrEmpty(track) || track == "Все трассы")
            visible = allRows;
        else
            visible = allRows.Where(r => r.Track == track).ToList();

        _source.DataSource = visible;
        gridResults.ClearSelection();
        lblCount.Text = $"Показано: {visible.Count}. Всего: {allRows.Count}";
    }

    private async void btnLoad_Click(object? sender, EventArgs e)
    {
        if (active is not null) return;
        var path = txtSource.Text.Trim();
        if (string.IsNullOrEmpty(path))
        {
            lblStatus.Text = "Укажите путь к базе";
            return;
        }

        var slow = chkSlow.Checked;
        BeginOperation();
        var runSource = active!;
        var sw = Stopwatch.StartNew();
        var progress = new Progress<WorkProgress>(p =>
        {
            if (active != runSource || runSource.IsCancellationRequested) return;
            bar.Style = p.Total == 0 ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            if (p.Total > 0) bar.Value = Math.Clamp(p.Percent, 0, 100);
            lblStatus.Text = $"{p.Stage}: {p.Done} из {p.Total}";
        });

        try
        {
            var loaded = await _transfer.LoadAsync(path, slow, progress, runSource.Token);
            runSource.Token.ThrowIfCancellationRequested();
            allRows = loaded;
            ApplyFilter();
            bar.Style = ProgressBarStyle.Continuous;
            bar.Value = 100;
            sw.Stop();
            EndOperation(sw, $"Загружено записей: {loaded.Count}");
        }
        catch (OperationCanceledException)
        {
            bar.Style = ProgressBarStyle.Continuous;
            bar.Value = 0;
            sw.Stop();
            EndOperation(sw, "Загрузка отменена");
        }
        catch (Exception ex)
        {
            bar.Style = ProgressBarStyle.Continuous;
            bar.Value = 0;
            sw.Stop();
            EndOperation(sw, "Ошибка: " + ex.Message);
        }
    }

    private async void btnExport_Click(object? sender, EventArgs e)
    {
        if (active is not null) return;
        var path = txtSource.Text.Trim();
        if (string.IsNullOrEmpty(path))
        {
            lblStatus.Text = "Укажите путь к базе";
            return;
        }

        using var dlg = new SaveFileDialog();
        dlg.Filter = "JSON|*.json";
        if (dlg.ShowDialog() != DialogResult.OK)
        {
            lblStatus.Text = "Экспорт отменён пользователем";
            return;
        }

        var target = dlg.FileName;
        var slow = chkSlow.Checked;
        BeginOperation();
        var runSource = active!;
        var sw = Stopwatch.StartNew();
        var progress = new Progress<WorkProgress>(p =>
        {
            if (active != runSource || runSource.IsCancellationRequested) return;
            bar.Style = p.Total == 0 ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            if (p.Total > 0) bar.Value = Math.Clamp(p.Percent, 0, 100);
            lblStatus.Text = p.Total == 0 ? p.Stage : $"{p.Stage}: {p.Done} из {p.Total}";
        });

        try
        {
            var exported = await _transfer.ExportAsync(path, target, slow, progress, runSource.Token);
            bar.Style = ProgressBarStyle.Continuous;
            bar.Value = 100;
            sw.Stop();
            EndOperation(sw, $"Экспортировано записей: {exported}");
        }
        catch (OperationCanceledException)
        {
            bar.Style = ProgressBarStyle.Continuous;
            bar.Value = 0;
            sw.Stop();
            EndOperation(sw, "Экспорт отменён");
        }
        catch (Exception ex)
        {
            bar.Style = ProgressBarStyle.Continuous;
            bar.Value = 0;
            sw.Stop();
            EndOperation(sw, "Ошибка: " + ex.Message);
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        active?.Cancel();
        btnCancel.Enabled = false;
        lblStatus.Text = "Ожидаем завершения отмены...";
    }

    private void btnPing_Click(object? sender, EventArgs e)
    {
        _pingCount++;
        lblPing.Text = $"Нажатий: {_pingCount}";
    }

    private void btnShow_Click(object? sender, EventArgs e)
    {
        ApplyFilter();
    }

    private void btnChoose_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog();
        dlg.Filter = "SQLite|*.db";
        string dataDir = Path.Combine(AppContext.BaseDirectory, "Данные");
        if (!Directory.Exists(dataDir))
            dataDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Данные"));
        if (!Directory.Exists(dataDir))
            dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Данные");
        if (Directory.Exists(dataDir))
            dlg.InitialDirectory = dataDir;

        if (dlg.ShowDialog() == DialogResult.OK)
        {
            txtSource.Text = dlg.FileName;
        }
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (active is null) return;
        e.Cancel = true;
        active.Cancel();
        btnCancel.Enabled = false;
        lblStatus.Text = "Дождитесь отмены и закройте окно ещё раз";
    }
}
