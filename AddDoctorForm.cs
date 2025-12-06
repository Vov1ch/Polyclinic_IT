using System.ComponentModel;
using System.Drawing;

namespace PolyclinicApp;

public class AddDoctorForm : Form
{
    private TextBox fullNameBox = null!;
    private TextBox positionBox = null!;
    private TextBox qualificationBox = null!;
    private TextBox specializationBox = null!;
    private Button okButton = null!;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Doctor Doctor
    {
        get => new()
        {
            FullName = fullNameBox.Text.Trim(),
            Position = positionBox.Text.Trim(),
            Qualification = qualificationBox.Text.Trim(),
            Specialization = specializationBox.Text.Trim()
        };
        set
        {
            fullNameBox.Text = value.FullName;
            positionBox.Text = value.Position;
            qualificationBox.Text = value.Qualification;
            specializationBox.Text = value.Specialization;
        }
    }

    public AddDoctorForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Добавить врача";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 260);
        Padding = new Padding(10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 5
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 3; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        fullNameBox = new TextBox { Dock = DockStyle.Fill };
        positionBox = new TextBox { Dock = DockStyle.Fill };
        qualificationBox = new TextBox { Dock = DockStyle.Fill };
        specializationBox = new TextBox { Dock = DockStyle.Fill };

        layout.Controls.Add(new Label { Text = "ФИО", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(fullNameBox, 1, 0);
        layout.Controls.Add(new Label { Text = "Должность", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(positionBox, 1, 1);
        layout.Controls.Add(new Label { Text = "Квалификация", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        layout.Controls.Add(qualificationBox, 1, 2);
        layout.Controls.Add(new Label { Text = "Специализация", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
        layout.Controls.Add(specializationBox, 1, 3);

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

        layout.Controls.Add(buttons, 0, 4);
        layout.SetColumnSpan(buttons, 2);

        Controls.Add(layout);

        AcceptButton = okButton;
        CancelButton = cancelButton;
    }

    private void OkButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(fullNameBox.Text))
        {
            MessageBox.Show(
                "Введите ФИО врача.",
                "Недостаточно данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
