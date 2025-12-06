using System.ComponentModel;
using System.Drawing;

namespace PolyclinicApp;

public class AddPatientForm : Form
{
    private TextBox lastNameBox = null!;
    private TextBox firstNameBox = null!;
    private TextBox middleNameBox = null!;
    private DateTimePicker birthDatePicker = null!;
    private TextBox statusBox = null!;
    private TextBox conditionBox = null!;
    private Button okButton = null!;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Patient Patient
    {
        get => new()
        {
            LastName = lastNameBox.Text.Trim(),
            FirstName = firstNameBox.Text.Trim(),
            MiddleName = middleNameBox.Text.Trim(),
            BirthDate = birthDatePicker.Value.Date,
            SocialStatus = statusBox.Text.Trim(),
            CurrentCondition = conditionBox.Text.Trim()
        };
        set
        {
            lastNameBox.Text = value.LastName;
            firstNameBox.Text = value.FirstName;
            middleNameBox.Text = value.MiddleName;
            birthDatePicker.Value = value.BirthDate;
            statusBox.Text = value.SocialStatus;
            conditionBox.Text = value.CurrentCondition;
        }
    }

    public AddPatientForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Добавить пациента";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 320);
        Padding = new Padding(10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 7
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 5; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        lastNameBox = new TextBox { Dock = DockStyle.Fill };
        firstNameBox = new TextBox { Dock = DockStyle.Fill };
        middleNameBox = new TextBox { Dock = DockStyle.Fill };
        birthDatePicker = new DateTimePicker
        {
            Dock = DockStyle.Fill,
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Today.AddYears(-25)
        };
        statusBox = new TextBox { Dock = DockStyle.Fill };
        conditionBox = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 60, ScrollBars = ScrollBars.Vertical };

        layout.Controls.Add(new Label { Text = "Фамилия", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(lastNameBox, 1, 0);
        layout.Controls.Add(new Label { Text = "Имя", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(firstNameBox, 1, 1);
        layout.Controls.Add(new Label { Text = "Отчество", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        layout.Controls.Add(middleNameBox, 1, 2);
        layout.Controls.Add(new Label { Text = "Дата рождения", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
        layout.Controls.Add(birthDatePicker, 1, 3);
        layout.Controls.Add(new Label { Text = "Социальный статус", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
        layout.Controls.Add(statusBox, 1, 4);
        layout.Controls.Add(new Label { Text = "Текущее состояние", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 5);
        layout.Controls.Add(conditionBox, 1, 5);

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

        layout.Controls.Add(buttons, 0, 6);
        layout.SetColumnSpan(buttons, 2);

        Controls.Add(layout);

        AcceptButton = okButton;
        CancelButton = cancelButton;
    }

    private void OkButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(lastNameBox.Text) || string.IsNullOrWhiteSpace(firstNameBox.Text))
        {
            MessageBox.Show(
                "Введите фамилию и имя пациента.",
                "Недостаточно данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
