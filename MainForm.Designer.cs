using System.Drawing;

namespace PolyclinicApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private TabControl tabControl;
    private TabPage patientsTab;
    private TabPage doctorsTab;
    private TabPage diagnosesTab;
    private TabPage outpatientTab;
    private DataGridView patientsGrid;
    private DataGridView doctorsGrid;
    private DataGridView diagnosesGrid;
    private DataGridView outpatientGrid;
    private Button addPatientButton;
    private Button editPatientButton;
    private Button deletePatientButton;
    private Button addDoctorButton;
    private Button editDoctorButton;
    private Button deleteDoctorButton;
    private Button addDiagnosisButton;
    private Button editDiagnosisButton;
    private Button deleteDiagnosisButton;
    private Button filterOutpatientDiagnosesButton;
    private Button refreshOutpatientButton;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        components = new System.ComponentModel.Container();
        tabControl = new TabControl();
        patientsTab = new TabPage();
        doctorsTab = new TabPage();
        diagnosesTab = new TabPage();
        outpatientTab = new TabPage();
        addPatientButton = new Button();
        editPatientButton = new Button();
        deletePatientButton = new Button();
        addDoctorButton = new Button();
        editDoctorButton = new Button();
        deleteDoctorButton = new Button();
        addDiagnosisButton = new Button();
        editDiagnosisButton = new Button();
        deleteDiagnosisButton = new Button();
        filterOutpatientDiagnosesButton = new Button();
        refreshOutpatientButton = new Button();
        patientsGrid = CreateGrid();
        doctorsGrid = CreateGrid();
        diagnosesGrid = CreateGrid();
        outpatientGrid = CreateGrid();

        tabControl.SuspendLayout();
        patientsTab.SuspendLayout();
        doctorsTab.SuspendLayout();
        diagnosesTab.SuspendLayout();
        outpatientTab.SuspendLayout();
        SuspendLayout();

        // tabControl
        tabControl.Controls.Add(patientsTab);
        tabControl.Controls.Add(doctorsTab);
        tabControl.Controls.Add(diagnosesTab);
        tabControl.Controls.Add(outpatientTab);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 0);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(1100, 720);
        tabControl.TabIndex = 0;

        // patientsTab
        patientsTab.Text = "Пациенты";
        patientsTab.UseVisualStyleBackColor = true;
        patientsTab.Padding = new Padding(8);
        patientsTab.Controls.Add(BuildPatientsLayout());

        // doctorsTab
        doctorsTab.Text = "Врачи";
        doctorsTab.UseVisualStyleBackColor = true;
        doctorsTab.Padding = new Padding(8);
        doctorsTab.Controls.Add(BuildDoctorsLayout());

        // diagnosesTab
        diagnosesTab.Text = "Диагнозы";
        diagnosesTab.UseVisualStyleBackColor = true;
        diagnosesTab.Padding = new Padding(8);
        diagnosesTab.Controls.Add(BuildDiagnosesLayout());

        // outpatientTab
        outpatientTab.Text = "Амбулаторное лечение";
        outpatientTab.UseVisualStyleBackColor = true;
        outpatientTab.Padding = new Padding(8);
        outpatientTab.Controls.Add(BuildOutpatientLayout());

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 720);
        Controls.Add(tabControl);
        MinimumSize = new Size(900, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Поликлиника";
        FormClosing += MainForm_FormClosing;

        tabControl.ResumeLayout(false);
        patientsTab.ResumeLayout(false);
        doctorsTab.ResumeLayout(false);
        diagnosesTab.ResumeLayout(false);
        outpatientTab.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Control BuildPatientsLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        addPatientButton.Text = "Добавить пациента";
        addPatientButton.AutoSize = true;
        addPatientButton.Click += addPatientButton_Click;

        editPatientButton.Text = "Редактировать";
        editPatientButton.AutoSize = true;
        editPatientButton.Click += editPatientButton_Click;

        deletePatientButton.Text = "Удалить выбранных";
        deletePatientButton.AutoSize = true;
        deletePatientButton.Click += deletePatientButton_Click;

        buttons.Controls.Add(addPatientButton);
        buttons.Controls.Add(editPatientButton);
        buttons.Controls.Add(deletePatientButton);

        layout.Controls.Add(buttons, 0, 0);
        layout.Controls.Add(patientsGrid, 0, 1);

        return layout;
    }

    private Control BuildDoctorsLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        addDoctorButton.Text = "Добавить врача";
        addDoctorButton.AutoSize = true;
        addDoctorButton.Click += addDoctorButton_Click;

        editDoctorButton.Text = "Редактировать";
        editDoctorButton.AutoSize = true;
        editDoctorButton.Click += editDoctorButton_Click;

        deleteDoctorButton.Text = "Удалить выбранных";
        deleteDoctorButton.AutoSize = true;
        deleteDoctorButton.Click += deleteDoctorButton_Click;

        buttons.Controls.Add(addDoctorButton);
        buttons.Controls.Add(editDoctorButton);
        buttons.Controls.Add(deleteDoctorButton);

        layout.Controls.Add(buttons, 0, 0);
        layout.Controls.Add(doctorsGrid, 0, 1);

        return layout;
    }

    private Control BuildDiagnosesLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        addDiagnosisButton.Text = "Добавить диагноз";
        addDiagnosisButton.AutoSize = true;
        addDiagnosisButton.Click += addDiagnosisButton_Click;

        editDiagnosisButton.Text = "Редактировать";
        editDiagnosisButton.AutoSize = true;
        editDiagnosisButton.Click += editDiagnosisButton_Click;

        deleteDiagnosisButton.Text = "Удалить выбранные";
        deleteDiagnosisButton.AutoSize = true;
        deleteDiagnosisButton.Click += deleteDiagnosisButton_Click;

        filterOutpatientDiagnosesButton.Text = "Только амбулаторные";
        filterOutpatientDiagnosesButton.AutoSize = true;
        filterOutpatientDiagnosesButton.Click += filterOutpatientDiagnosesButton_Click;

        buttons.Controls.Add(addDiagnosisButton);
        buttons.Controls.Add(editDiagnosisButton);
        buttons.Controls.Add(deleteDiagnosisButton);
        buttons.Controls.Add(filterOutpatientDiagnosesButton);

        diagnosesGrid.CellFormatting += diagnosesGrid_CellFormatting;

        layout.Controls.Add(buttons, 0, 0);
        layout.Controls.Add(diagnosesGrid, 0, 1);

        return layout;
    }

    private Control BuildOutpatientLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        refreshOutpatientButton.Text = "Обновить список";
        refreshOutpatientButton.AutoSize = true;
        refreshOutpatientButton.Click += refreshOutpatientButton_Click;

        buttons.Controls.Add(refreshOutpatientButton);

        layout.Controls.Add(buttons, 0, 0);
        layout.Controls.Add(outpatientGrid, 0, 1);

        return layout;
    }

    private static DataGridView CreateGrid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
    }

    #endregion
}
