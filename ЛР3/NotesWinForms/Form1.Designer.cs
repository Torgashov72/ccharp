namespace NotesWinForms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        txtDraft = new TextBox();
        btnAdd = new Button();
        btnDelete = new Button();
        txtQuery = new TextBox();
        btnSearch = new Button();
        btnReset = new Button();
        btnSave = new Button();
        btnLoad = new Button();
        lstNotes = new ListBox();
        lblCount = new Label();
        lblSaveState = new Label();
        lblStatus = new Label();
        SuspendLayout();
        // 
        // txtDraft
        // 
        txtDraft.Location = new Point(20, 20);
        txtDraft.Name = "txtDraft";
        txtDraft.PlaceholderText = "Новая заметка";
        txtDraft.Size = new Size(560, 27);
        txtDraft.TabIndex = 0;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(590, 18);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 31);
        btnAdd.TabIndex = 1;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(690, 18);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 31);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Удалить";
        btnDelete.UseVisualStyleBackColor = true;
        // 
        // txtQuery
        // 
        txtQuery.Location = new Point(20, 60);
        txtQuery.Name = "txtQuery";
        txtQuery.PlaceholderText = "Поиск";
        txtQuery.Size = new Size(560, 27);
        txtQuery.TabIndex = 3;
        // 
        // btnSearch
        // 
        btnSearch.Location = new Point(590, 58);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(90, 31);
        btnSearch.TabIndex = 4;
        btnSearch.Text = "Найти";
        btnSearch.UseVisualStyleBackColor = true;
        // 
        // btnReset
        // 
        btnReset.Location = new Point(690, 58);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(90, 31);
        btnReset.TabIndex = 5;
        btnReset.Text = "Сброс";
        btnReset.UseVisualStyleBackColor = true;
        // 
        // btnSave
        // 
        btnSave.Location = new Point(20, 100);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 31);
        btnSave.TabIndex = 6;
        btnSave.Text = "Сохранить";
        btnSave.UseVisualStyleBackColor = true;
        // 
        // btnLoad
        // 
        btnLoad.Location = new Point(140, 100);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(110, 31);
        btnLoad.TabIndex = 7;
        btnLoad.Text = "Загрузить";
        btnLoad.UseVisualStyleBackColor = true;
        // 
        // lstNotes
        // 
        lstNotes.FormattingEnabled = true;
        lstNotes.ItemHeight = 20;
        lstNotes.Location = new Point(20, 142);
        lstNotes.Name = "lstNotes";
        lstNotes.Size = new Size(760, 384);
        lstNotes.TabIndex = 8;
        // 
        // lblCount
        // 
        lblCount.AutoSize = true;
        lblCount.Location = new Point(20, 535);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(147, 20);
        lblCount.TabIndex = 9;
        lblCount.Text = "Показано: 0. Всего: 0";
        // 
        // lblSaveState
        // 
        lblSaveState.AutoSize = true;
        lblSaveState.Location = new Point(450, 535);
        lblSaveState.Name = "lblSaveState";
        lblSaveState.Size = new Size(84, 20);
        lblSaveState.TabIndex = 10;
        lblSaveState.Text = "Сохранено";
        // 
        // lblStatus
        // 
        lblStatus.Location = new Point(20, 565);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(760, 25);
        lblStatus.TabIndex = 11;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 600);
        Controls.Add(lblStatus);
        Controls.Add(lblSaveState);
        Controls.Add(lblCount);
        Controls.Add(lstNotes);
        Controls.Add(btnLoad);
        Controls.Add(btnSave);
        Controls.Add(btnReset);
        Controls.Add(btnSearch);
        Controls.Add(txtQuery);
        Controls.Add(btnDelete);
        Controls.Add(btnAdd);
        Controls.Add(txtDraft);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Заметки пилота";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox txtDraft;
    private Button btnAdd;
    private Button btnDelete;
    private TextBox txtQuery;
    private Button btnSearch;
    private Button btnReset;
    private Button btnSave;
    private Button btnLoad;
    private ListBox lstNotes;
    private Label lblCount;
    private Label lblSaveState;
    private Label lblStatus;
}
