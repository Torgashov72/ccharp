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
        txtSource = new TextBox();
        btnChoose = new Button();
        btnLoad = new Button();
        btnExport = new Button();
        btnCancel = new Button();
        chkSlow = new CheckBox();
        btnPing = new Button();
        lblPing = new Label();
        cmbTrack = new ComboBox();
        btnShow = new Button();
        lblCount = new Label();
        gridResults = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colDriver = new DataGridViewTextBoxColumn();
        colCar = new DataGridViewTextBoxColumn();
        colTrack = new DataGridViewTextBoxColumn();
        colLapSeconds = new DataGridViewTextBoxColumn();
        bar = new ProgressBar();
        lblStatus = new Label();
        lblTime = new Label();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();
        // 
        // txtSource
        // 
        txtSource.Location = new Point(20, 18);
        txtSource.Name = "txtSource";
        txtSource.PlaceholderText = "Путь к базе данных SQLite (*.db)";
        txtSource.Size = new Size(900, 27);
        txtSource.TabIndex = 0;
        // 
        // btnChoose
        // 
        btnChoose.Location = new Point(930, 16);
        btnChoose.Name = "btnChoose";
        btnChoose.Size = new Size(150, 31);
        btnChoose.TabIndex = 1;
        btnChoose.Text = "Выбрать источник";
        btnChoose.UseVisualStyleBackColor = true;
        this.btnChoose.Click += new System.EventHandler(this.btnChoose_Click);
        // 
        // btnLoad
        // 
        btnLoad.Location = new Point(20, 58);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(130, 32);
        btnLoad.TabIndex = 2;
        btnLoad.Text = "Загрузить";
        btnLoad.UseVisualStyleBackColor = true;
        this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
        // 
        // btnExport
        // 
        btnExport.Location = new Point(160, 58);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(150, 32);
        btnExport.TabIndex = 3;
        btnExport.Text = "Экспорт в JSON";
        btnExport.UseVisualStyleBackColor = true;
        this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
        // 
        // btnCancel
        // 
        btnCancel.Enabled = false;
        btnCancel.Location = new Point(320, 58);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 32);
        btnCancel.TabIndex = 4;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        // 
        // chkSlow
        // 
        chkSlow.AutoSize = true;
        chkSlow.Location = new Point(445, 63);
        chkSlow.Name = "chkSlow";
        chkSlow.Size = new Size(165, 23);
        chkSlow.TabIndex = 5;
        chkSlow.Text = "Учебная задержка";
        chkSlow.UseVisualStyleBackColor = true;
        // 
        // btnPing
        // 
        btnPing.Location = new Point(640, 58);
        btnPing.Name = "btnPing";
        btnPing.Size = new Size(160, 32);
        btnPing.TabIndex = 6;
        btnPing.Text = "Проверить отклик";
        btnPing.UseVisualStyleBackColor = true;
        this.btnPing.Click += new System.EventHandler(this.btnPing_Click);
        // 
        // lblPing
        // 
        lblPing.AutoSize = true;
        lblPing.Location = new Point(810, 64);
        lblPing.Name = "lblPing";
        lblPing.Size = new Size(85, 19);
        lblPing.TabIndex = 7;
        lblPing.Text = "Нажатий: 0";
        // 
        // cmbTrack
        // 
        cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrack.FormattingEnabled = true;
        cmbTrack.Location = new Point(20, 102);
        cmbTrack.Name = "cmbTrack";
        cmbTrack.Size = new Size(220, 27);
        cmbTrack.TabIndex = 8;
        // 
        // btnShow
        // 
        btnShow.Location = new Point(250, 100);
        btnShow.Name = "btnShow";
        btnShow.Size = new Size(110, 31);
        btnShow.TabIndex = 9;
        btnShow.Text = "Показать";
        btnShow.UseVisualStyleBackColor = true;
        this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
        // 
        // lblCount
        // 
        lblCount.AutoSize = true;
        lblCount.Location = new Point(375, 106);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(147, 19);
        lblCount.TabIndex = 10;
        lblCount.Text = "Показано: 0. Всего: 0";
        // 
        // gridResults
        // 
        gridResults.AllowUserToAddRows = false;
        gridResults.AllowUserToDeleteRows = false;
        gridResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridResults.Columns.AddRange(new DataGridViewColumn[] { colId, colDriver, colCar, colTrack, colLapSeconds });
        gridResults.Location = new Point(20, 144);
        gridResults.MultiSelect = false;
        gridResults.Name = "gridResults";
        gridResults.ReadOnly = true;
        gridResults.RowHeadersVisible = false;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.Size = new Size(1060, 450);
        gridResults.TabIndex = 11;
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
        // bar
        // 
        bar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        bar.Location = new Point(20, 606);
        bar.Maximum = 100;
        bar.Minimum = 0;
        bar.Name = "bar";
        bar.Size = new Size(1060, 24);
        bar.TabIndex = 12;
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.BorderStyle = BorderStyle.FixedSingle;
        lblStatus.Location = new Point(20, 638);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(840, 42);
        lblStatus.TabIndex = 13;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTime
        // 
        lblTime.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblTime.BorderStyle = BorderStyle.FixedSingle;
        lblTime.Location = new Point(870, 638);
        lblTime.Name = "lblTime";
        lblTime.Size = new Size(210, 42);
        lblTime.TabIndex = 14;
        lblTime.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(lblTime);
        Controls.Add(lblStatus);
        Controls.Add(bar);
        Controls.Add(gridResults);
        Controls.Add(lblCount);
        Controls.Add(btnShow);
        Controls.Add(cmbTrack);
        Controls.Add(lblPing);
        Controls.Add(btnPing);
        Controls.Add(chkSlow);
        Controls.Add(btnCancel);
        Controls.Add(btnExport);
        Controls.Add(btnLoad);
        Controls.Add(btnChoose);
        Controls.Add(txtSource);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Журнал заездов";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox txtSource;
    private Button btnChoose;
    private Button btnLoad;
    private Button btnExport;
    private Button btnCancel;
    private CheckBox chkSlow;
    private Button btnPing;
    private Label lblPing;
    private ComboBox cmbTrack;
    private Button btnShow;
    private Label lblCount;
    private DataGridView gridResults;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colDriver;
    private DataGridViewTextBoxColumn colCar;
    private DataGridViewTextBoxColumn colTrack;
    private DataGridViewTextBoxColumn colLapSeconds;
    private ProgressBar bar;
    private Label lblStatus;
    private Label lblTime;
}
