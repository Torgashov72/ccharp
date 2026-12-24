namespace RaceLog;

partial class Form1
{
    /// <summary>
    ///  Обязательная переменная конструктора.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Освободить все используемые ресурсы.
    /// </summary>
    /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    /// <summary>
    ///  Требуемый метод для поддержки конструктора — не изменяйте 
    ///  содержимое этого метода с помощью редактора кода.
    /// </summary>
    private void InitializeComponent()
    {
        lblDriver = new Label();
        txtDriver = new TextBox();
        lblCar = new Label();
        cmbCar = new ComboBox();
        lblTrack = new Label();
        cmbTrack = new ComboBox();
        lblSeconds = new Label();
        txtSeconds = new TextBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblFilter = new Label();
        cmbTrackFilter = new ComboBox();
        btnFilter = new Button();
        btnResetFilter = new Button();
        gridResults = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colDriver = new DataGridViewTextBoxColumn();
        colCar = new DataGridViewTextBoxColumn();
        colTrack = new DataGridViewTextBoxColumn();
        colLapSeconds = new DataGridViewTextBoxColumn();
        btnSaveJson = new Button();
        btnLoadJson = new Button();
        btnSaveXml = new Button();
        btnLoadXml = new Button();
        btnReload = new Button();
        lblStatus = new Label();
        lblStorage = new Label();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();
        // 
        // lblDriver
        // 
        lblDriver.AutoSize = true;
        lblDriver.Location = new Point(20, 20);
        lblDriver.Name = "lblDriver";
        lblDriver.Size = new Size(50, 19);
        lblDriver.TabIndex = 0;
        lblDriver.Text = "Пилот:";
        // 
        // txtDriver
        // 
        txtDriver.Location = new Point(75, 17);
        txtDriver.Name = "txtDriver";
        txtDriver.Size = new Size(180, 25);
        txtDriver.TabIndex = 1;
        // 
        // lblCar
        // 
        lblCar.AutoSize = true;
        lblCar.Location = new Point(270, 20);
        lblCar.Name = "lblCar";
        lblCar.Size = new Size(90, 19);
        lblCar.TabIndex = 2;
        lblCar.Text = "Автомобиль:";
        // 
        // cmbCar
        // 
        cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCar.FormattingEnabled = true;
        cmbCar.Location = new Point(365, 17);
        cmbCar.Name = "cmbCar";
        cmbCar.Size = new Size(140, 25);
        cmbCar.TabIndex = 3;
        // 
        // lblTrack
        // 
        lblTrack.AutoSize = true;
        lblTrack.Location = new Point(520, 20);
        lblTrack.Name = "lblTrack";
        lblTrack.Size = new Size(54, 19);
        lblTrack.TabIndex = 4;
        lblTrack.Text = "Трасса:";
        // 
        // cmbTrack
        // 
        cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrack.FormattingEnabled = true;
        cmbTrack.Location = new Point(580, 17);
        cmbTrack.Name = "cmbTrack";
        cmbTrack.Size = new Size(160, 25);
        cmbTrack.TabIndex = 5;
        // 
        // lblSeconds
        // 
        lblSeconds.AutoSize = true;
        lblSeconds.Location = new Point(755, 20);
        lblSeconds.Name = "lblSeconds";
        lblSeconds.Size = new Size(67, 19);
        lblSeconds.TabIndex = 6;
        lblSeconds.Text = "Время, с:";
        // 
        // txtSeconds
        // 
        txtSeconds.Location = new Point(830, 17);
        txtSeconds.Name = "txtSeconds";
        txtSeconds.Size = new Size(90, 25);
        txtSeconds.TabIndex = 7;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(20, 56);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(120, 32);
        btnAdd.TabIndex = 8;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += new EventHandler(btnAdd_Click);
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(150, 56);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(150, 32);
        btnUpdate.TabIndex = 9;
        btnUpdate.Text = "Сохранить правку";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += new EventHandler(btnUpdate_Click);
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(310, 56);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(160, 32);
        btnDelete.TabIndex = 10;
        btnDelete.Text = "Удалить выбранную";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += new EventHandler(btnDelete_Click);
        // 
        // btnClear
        // 
        btnClear.Location = new Point(480, 56);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(140, 32);
        btnClear.TabIndex = 11;
        btnClear.Text = "Очистить поля";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += new EventHandler(btnClear_Click);
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(20, 105);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(51, 19);
        lblSearch.TabIndex = 12;
        lblSearch.Text = "Поиск:";
        // 
        // txtSearch
        // 
        txtSearch.Location = new Point(75, 102);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(200, 25);
        txtSearch.TabIndex = 13;
        // 
        // lblFilter
        // 
        lblFilter.AutoSize = true;
        lblFilter.Location = new Point(290, 105);
        lblFilter.Name = "lblFilter";
        lblFilter.Size = new Size(54, 19);
        lblFilter.TabIndex = 14;
        lblFilter.Text = "Трасса:";
        // 
        // cmbTrackFilter
        // 
        cmbTrackFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrackFilter.FormattingEnabled = true;
        cmbTrackFilter.Location = new Point(350, 102);
        cmbTrackFilter.Name = "cmbTrackFilter";
        cmbTrackFilter.Size = new Size(170, 25);
        cmbTrackFilter.TabIndex = 15;
        // 
        // btnFilter
        // 
        btnFilter.Location = new Point(535, 100);
        btnFilter.Name = "btnFilter";
        btnFilter.Size = new Size(100, 32);
        btnFilter.TabIndex = 16;
        btnFilter.Text = "Найти";
        btnFilter.UseVisualStyleBackColor = true;
        btnFilter.Click += new EventHandler(btnFilter_Click);
        // 
        // btnResetFilter
        // 
        btnResetFilter.Location = new Point(645, 100);
        btnResetFilter.Name = "btnResetFilter";
        btnResetFilter.Size = new Size(130, 32);
        btnResetFilter.TabIndex = 17;
        btnResetFilter.Text = "Сброс поиска";
        btnResetFilter.UseVisualStyleBackColor = true;
        btnResetFilter.Click += new EventHandler(btnResetFilter_Click);
        // 
        // gridResults
        // 
        gridResults.AllowUserToAddRows = false;
        gridResults.AllowUserToDeleteRows = false;
        gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridResults.Columns.AddRange(new DataGridViewColumn[] { colId, colDriver, colCar, colTrack, colLapSeconds });
        gridResults.Location = new Point(20, 146);
        gridResults.MultiSelect = false;
        gridResults.Name = "gridResults";
        gridResults.ReadOnly = true;
        gridResults.RowHeadersVisible = false;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.Size = new Size(1060, 420);
        gridResults.TabIndex = 18;
        gridResults.SelectionChanged += new EventHandler(gridResults_SelectionChanged);
        // 
        // colId
        // 
        colId.DataPropertyName = "Id";
        colId.HeaderText = "Id";
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.Width = 80;
        // 
        // colDriver
        // 
        colDriver.DataPropertyName = "Driver";
        colDriver.HeaderText = "Пилот";
        colDriver.Name = "colDriver";
        colDriver.ReadOnly = true;
        colDriver.Width = 260;
        // 
        // colCar
        // 
        colCar.DataPropertyName = "Car";
        colCar.HeaderText = "Автомобиль";
        colCar.Name = "colCar";
        colCar.ReadOnly = true;
        colCar.Width = 200;
        // 
        // colTrack
        // 
        colTrack.DataPropertyName = "Track";
        colTrack.HeaderText = "Трасса";
        colTrack.Name = "colTrack";
        colTrack.ReadOnly = true;
        colTrack.Width = 240;
        // 
        // colLapSeconds
        // 
        colLapSeconds.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colLapSeconds.DataPropertyName = "LapSeconds";
        colLapSeconds.HeaderText = "Время, с";
        colLapSeconds.Name = "colLapSeconds";
        colLapSeconds.ReadOnly = true;
        // 
        // btnSaveJson
        // 
        btnSaveJson.Location = new Point(20, 578);
        btnSaveJson.Name = "btnSaveJson";
        btnSaveJson.Size = new Size(120, 34);
        btnSaveJson.TabIndex = 19;
        btnSaveJson.Text = "В JSON";
        btnSaveJson.UseVisualStyleBackColor = true;
        btnSaveJson.Click += new EventHandler(btnSaveJson_Click);
        // 
        // btnLoadJson
        // 
        btnLoadJson.Location = new Point(150, 578);
        btnLoadJson.Name = "btnLoadJson";
        btnLoadJson.Size = new Size(120, 34);
        btnLoadJson.TabIndex = 20;
        btnLoadJson.Text = "Из JSON";
        btnLoadJson.UseVisualStyleBackColor = true;
        btnLoadJson.Click += new EventHandler(btnLoadJson_Click);
        // 
        // btnSaveXml
        // 
        btnSaveXml.Location = new Point(290, 578);
        btnSaveXml.Name = "btnSaveXml";
        btnSaveXml.Size = new Size(120, 34);
        btnSaveXml.TabIndex = 21;
        btnSaveXml.Text = "В XML";
        btnSaveXml.UseVisualStyleBackColor = true;
        btnSaveXml.Click += new EventHandler(btnSaveXml_Click);
        // 
        // btnLoadXml
        // 
        btnLoadXml.Location = new Point(420, 578);
        btnLoadXml.Name = "btnLoadXml";
        btnLoadXml.Size = new Size(120, 34);
        btnLoadXml.TabIndex = 22;
        btnLoadXml.Text = "Из XML";
        btnLoadXml.UseVisualStyleBackColor = true;
        btnLoadXml.Click += new EventHandler(btnLoadXml_Click);
        // 
        // btnReload
        // 
        btnReload.Location = new Point(560, 578);
        btnReload.Name = "btnReload";
        btnReload.Size = new Size(120, 34);
        btnReload.TabIndex = 23;
        btnReload.Text = "Обновить";
        btnReload.UseVisualStyleBackColor = true;
        btnReload.Click += new EventHandler(btnReload_Click);
        // 
        // lblStatus
        // 
        lblStatus.BorderStyle = BorderStyle.FixedSingle;
        lblStatus.Location = new Point(20, 622);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1060, 38);
        lblStatus.TabIndex = 24;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblStorage
        // 
        lblStorage.Location = new Point(20, 664);
        lblStorage.Name = "lblStorage";
        lblStorage.Size = new Size(1060, 26);
        lblStorage.TabIndex = 25;
        lblStorage.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(lblStorage);
        Controls.Add(lblStatus);
        Controls.Add(btnReload);
        Controls.Add(btnLoadXml);
        Controls.Add(btnSaveXml);
        Controls.Add(btnLoadJson);
        Controls.Add(btnSaveJson);
        Controls.Add(gridResults);
        Controls.Add(btnResetFilter);
        Controls.Add(btnFilter);
        Controls.Add(cmbTrackFilter);
        Controls.Add(lblFilter);
        Controls.Add(txtSearch);
        Controls.Add(lblSearch);
        Controls.Add(btnClear);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnAdd);
        Controls.Add(txtSeconds);
        Controls.Add(lblSeconds);
        Controls.Add(cmbTrack);
        Controls.Add(lblTrack);
        Controls.Add(cmbCar);
        Controls.Add(lblCar);
        Controls.Add(txtDriver);
        Controls.Add(lblDriver);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Журнал заездов";
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblDriver;
    private TextBox txtDriver;
    private Label lblCar;
    private ComboBox cmbCar;
    private Label lblTrack;
    private ComboBox cmbTrack;
    private Label lblSeconds;
    private TextBox txtSeconds;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Label lblSearch;
    private TextBox txtSearch;
    private Label lblFilter;
    private ComboBox cmbTrackFilter;
    private Button btnFilter;
    private Button btnResetFilter;
    private DataGridView gridResults;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colDriver;
    private DataGridViewTextBoxColumn colCar;
    private DataGridViewTextBoxColumn colTrack;
    private DataGridViewTextBoxColumn colLapSeconds;
    private Button btnSaveJson;
    private Button btnLoadJson;
    private Button btnSaveXml;
    private Button btnLoadXml;
    private Button btnReload;
    private Label lblStatus;
    private Label lblStorage;
}
