using System.ComponentModel;
using System.Drawing;

namespace PolyclinicApp;

public class AddDiagnosisForm : Form
{
    private ComboBox patientBox = null!;
    private ComboBox doctorBox = null!;
    private TextBox diagnosisBox = null!;
    private CheckBox outpatientCheckBox = null!;
    private NumericUpDown workLossInput = null!;
    private CheckBox onRecordCheckBox = null!;
    private DateTimePicker startDatePicker = null!;
    private Button okButton = null!;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Diagnosis CurrentDiagnosis
    {
        get => new()
        {
            PatientId = ((Patient)patientBox.SelectedItem!).Id,
            DoctorId = ((Doctor)doctorBox.SelectedItem!).Id,
            DiagnosisName = diagnosisBox.Text.Trim(),
            RequiresOutpatient = outpatientCheckBox.Checked,
            WorkLossDays = (int)workLossInput.Value,
            OnDispensary = onRecordCheckBox.Checked,
            StartDate = startDatePicker.Value.Date
        };
        set
        {
            // пациент
            for (int i = 0; i < patientBox.Items.Count; i++)
            {
                if (patientBox.Items[i] is Patient p && p.Id == value.PatientId)
                {
                    patientBox.SelectedIndex = i;
                    break;
                }
            }

            // врач
            for (int i = 0; i < doctorBox.Items.Count; i++)
            {
                if (doctorBox.Items[i] is Doctor d && d.Id == value.DoctorId)
                {
                    doctorBox.SelectedIndex = i;
                    break;
                }
            }

            diagnosisBox.Text = value.DiagnosisName;
            outpatientCheckBox.Checked = value.RequiresOutpatient;
            workLossInput.Value = Math.Max(workLossInput.Minimum, Math.Min(workLossInput.Maximum, value.WorkLossDays));
            onRecordCheckBox.Checked = value.OnDispensary;
            startDatePicker.Value = value.StartDate;
        }
    }

    public AddDiagnosisForm(IList<Patient> patients, IList<Doctor> doctors)
    {
        InitializeComponent();
        patientBox.DataSource = patients;
        patientBox.DisplayMember = nameof(Patient.FullName);
        patientBox.ValueMember = nameof(Patient.Id);

        doctorBox.DataSource = doctors;
        doctorBox.DisplayMember = nameof(Doctor.DisplayName);
        doctorBox.ValueMember = nameof(Doctor.Id);
    }

    private void InitializeComponent()
    {
        Text = "Добавить диагноз";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(560, 360);
        Padding = new Padding(10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 8
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 6; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        patientBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        doctorBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        diagnosisBox = new TextBox { Dock = DockStyle.Fill };
        outpatientCheckBox = new CheckBox { Text = "Требуется амбулаторное лечение", AutoSize = true, Anchor = AnchorStyles.Left };
        workLossInput = new NumericUpDown
        {
            Dock = DockStyle.Left,
            Minimum = 0,
            Maximum = 365,
            Width = 80
        };
        onRecordCheckBox = new CheckBox { Text = "Состоит на диспансерном учете", AutoSize = true, Anchor = AnchorStyles.Left };
        startDatePicker = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };

        layout.Controls.Add(new Label { Text = "Пациент", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(patientBox, 1, 0);
        layout.Controls.Add(new Label { Text = "Врач", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(doctorBox, 1, 1);
        layout.Controls.Add(new Label { Text = "Диагноз", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        layout.Controls.Add(diagnosisBox, 1, 2);
        layout.Controls.Add(new Label { Text = "Амбулаторное лечение", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
        layout.Controls.Add(outpatientCheckBox, 1, 3);
        layout.Controls.Add(new Label { Text = "Срок потери трудоспособности (дн.)", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
        layout.Controls.Add(workLossInput, 1, 4);
        layout.Controls.Add(new Label { Text = "Диспансерный учет", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 5);
        layout.Controls.Add(onRecordCheckBox, 1, 5);
        layout.Controls.Add(new Label { Text = "Дата начала лечения", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 6);
        layout.Controls.Add(startDatePicker, 1, 6);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true
        };
        okButton = new Button { Text = "ОК", AutoSize = true };
        okButton.Click += OkButton_Click;

        var cancelButton = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };

        buttons.Controls.Add(okButton);
        buttons.Controls.Add(cancelButton);

        layout.Controls.Add(buttons, 0, 7);
        layout.SetColumnSpan(buttons, 2);

        Controls.Add(layout);

        AcceptButton = okButton;
        CancelButton = cancelButton;
    }

    private void OkButton_Click(object? sender, EventArgs e)
    {
        if (patientBox.SelectedItem == null || doctorBox.SelectedItem == null)
        {
            MessageBox.Show(
                "Выберите пациента и врача.",
                "Недостаточно данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(diagnosisBox.Text))
        {
            MessageBox.Show(
                "Введите диагноз.",
                "Недостаточно данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
