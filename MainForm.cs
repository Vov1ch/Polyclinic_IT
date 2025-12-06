using System.ComponentModel;

namespace PolyclinicApp;

public partial class MainForm : Form
{
    private readonly DataStore _store = new();
    private readonly BindingSource _patientsSource = new();
    private readonly BindingSource _doctorsSource = new();
    private readonly BindingSource _diagnosesSource = new();
    private readonly BindingSource _outpatientSource = new();
    private bool _showOnlyOutpatientDiagnoses;

    public MainForm()
    {
        InitializeComponent();
        InitializeBindings();
    }

    private void InitializeBindings()
    {
        _patientsSource.DataSource = _store.Patients;
        patientsGrid.DataSource = _patientsSource;
        ConfigurePatientColumns();

        _doctorsSource.DataSource = _store.Doctors;
        doctorsGrid.DataSource = _doctorsSource;
        ConfigureDoctorColumns();

        _diagnosesSource.DataSource = _store.Diagnoses;
        diagnosesGrid.DataSource = _diagnosesSource;
        ConfigureDiagnosisColumns();

        outpatientGrid.AutoGenerateColumns = true;
        RefreshOutpatientView();
    }

    private void ConfigurePatientColumns()
    {
        patientsGrid.Columns.Clear();
        patientsGrid.AutoGenerateColumns = false;

        patientsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Patient.Id),
            HeaderText = "ID",
            FillWeight = 8
        });
        patientsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Patient.LastName),
            HeaderText = "Фамилия",
            FillWeight = 18
        });
        patientsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Patient.FirstName),
            HeaderText = "Имя",
            FillWeight = 18
        });
        patientsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Patient.MiddleName),
            HeaderText = "Отчество",
            FillWeight = 18
        });
        patientsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Patient.BirthDate),
            HeaderText = "Дата рождения",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "d" },
            FillWeight = 15
        });
        patientsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Patient.SocialStatus),
            HeaderText = "Социальный статус",
            FillWeight = 18
        });
        patientsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Patient.CurrentCondition),
            HeaderText = "Текущее состояние",
            FillWeight = 25
        });
    }

    private void ConfigureDoctorColumns()
    {
        doctorsGrid.Columns.Clear();
        doctorsGrid.AutoGenerateColumns = false;

        doctorsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Doctor.Id),
            HeaderText = "ID",
            FillWeight = 8
        });
        doctorsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Doctor.FullName),
            HeaderText = "ФИО",
            FillWeight = 28
        });
        doctorsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Doctor.Position),
            HeaderText = "Должность",
            FillWeight = 16
        });
        doctorsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Doctor.Qualification),
            HeaderText = "Квалификация",
            FillWeight = 18
        });
        doctorsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Doctor.Specialization),
            HeaderText = "Специализация",
            FillWeight = 22
        });
    }

    private void ConfigureDiagnosisColumns()
    {
        diagnosesGrid.Columns.Clear();
        diagnosesGrid.AutoGenerateColumns = false;

        diagnosesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DiagnosisIdColumn",
            DataPropertyName = nameof(Diagnosis.Id),
            HeaderText = "ID",
            FillWeight = 8
        });
        diagnosesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "PatientColumn",
            DataPropertyName = nameof(Diagnosis.PatientId),
            HeaderText = "Пациент",
            FillWeight = 18
        });
        diagnosesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DoctorColumn",
            DataPropertyName = nameof(Diagnosis.DoctorId),
            HeaderText = "Врач",
            FillWeight = 18
        });
        diagnosesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Diagnosis.DiagnosisName),
            HeaderText = "Диагноз",
            FillWeight = 24
        });
        diagnosesGrid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(Diagnosis.RequiresOutpatient),
            HeaderText = "Амбулаторное лечение",
            FillWeight = 14
        });
        diagnosesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Diagnosis.WorkLossDays),
            HeaderText = "Срок потери трудоспособности (дн.)",
            FillWeight = 20
        });
        diagnosesGrid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(Diagnosis.OnDispensary),
            HeaderText = "Диспансерное наблюдение",
            FillWeight = 16
        });
        diagnosesGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Diagnosis.StartDate),
            HeaderText = "Дата начала лечения",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "d" },
            FillWeight = 18
        });
    }

    private void RefreshOutpatientView()
    {
        _outpatientSource.DataSource = _store.GetOutpatientPatients().ToList();
        outpatientGrid.DataSource = _outpatientSource;

        SetHeader(outpatientGrid, nameof(OutpatientRow.DiagnosisId), "ID диагноза", 10);
        SetHeader(outpatientGrid, nameof(OutpatientRow.Patient), "Пациент", 22);
        SetHeader(outpatientGrid, nameof(OutpatientRow.Doctor), "Врач", 22);
        SetHeader(outpatientGrid, nameof(OutpatientRow.Diagnosis), "Диагноз", 24);
        SetHeader(outpatientGrid, nameof(OutpatientRow.StartDate), "Дата начала лечения", 14, "d");
        SetHeader(outpatientGrid, nameof(OutpatientRow.WorkLossDays), "Потеря трудоспособности (дн.)", 14);
        SetHeader(outpatientGrid, nameof(OutpatientRow.OnDispensary), "Диспансерное наблюдение", 14);
    }

    private static void SetHeader(DataGridView grid, string columnName, string header, float fillWeight, string? format = null)
    {
        if (grid.Columns[columnName] is { } column)
        {
            column.HeaderText = header;
            column.FillWeight = fillWeight;
            if (!string.IsNullOrWhiteSpace(format))
            {
                column.DefaultCellStyle = new DataGridViewCellStyle { Format = format };
            }
        }
    }

    private void addPatientButton_Click(object? sender, EventArgs e) => AddPatient();
    private void editPatientButton_Click(object? sender, EventArgs e) => EditSelectedPatient();
    private void deletePatientButton_Click(object? sender, EventArgs e) => DeleteSelectedPatients();
    private void addDoctorButton_Click(object? sender, EventArgs e) => AddDoctor();
    private void editDoctorButton_Click(object? sender, EventArgs e) => EditSelectedDoctor();
    private void deleteDoctorButton_Click(object? sender, EventArgs e) => DeleteSelectedDoctors();
    private void addDiagnosisButton_Click(object? sender, EventArgs e) => AddDiagnosis();
    private void editDiagnosisButton_Click(object? sender, EventArgs e) => EditSelectedDiagnosis();
    private void deleteDiagnosisButton_Click(object? sender, EventArgs e) => DeleteSelectedDiagnoses();
    private void filterOutpatientDiagnosesButton_Click(object? sender, EventArgs e) => ToggleOutpatientDiagnoses();
    private void refreshOutpatientButton_Click(object? sender, EventArgs e) => RefreshOutpatientView();

    private void AddPatient()
    {
        using var dialog = new AddPatientForm();
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _store.AddPatient(dialog.Patient);
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void DeleteSelectedPatients()
    {
        var toRemove = patientsGrid.SelectedRows
            .Cast<DataGridViewRow>()
            .Select(r => r.DataBoundItem)
            .OfType<Patient>()
            .ToList();

        if (toRemove.Count == 0)
        {
            return;
        }

        _store.DeletePatients(toRemove.Select(p => p.Id));
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void EditSelectedPatient()
    {
        if (patientsGrid.CurrentRow?.DataBoundItem is not Patient patient)
        {
            return;
        }

        using var dialog = new AddPatientForm();
        dialog.Patient = new Patient
        {
            Id = patient.Id,
            LastName = patient.LastName,
            FirstName = patient.FirstName,
            MiddleName = patient.MiddleName,
            BirthDate = patient.BirthDate,
            SocialStatus = patient.SocialStatus,
            CurrentCondition = patient.CurrentCondition
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var updated = dialog.Patient;
        updated.Id = patient.Id;

        _store.UpdatePatient(updated);
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void AddDoctor()
    {
        using var dialog = new AddDoctorForm();
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _store.AddDoctor(dialog.Doctor);
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void DeleteSelectedDoctors()
    {
        var toRemove = doctorsGrid.SelectedRows
            .Cast<DataGridViewRow>()
            .Select(r => r.DataBoundItem)
            .OfType<Doctor>()
            .ToList();

        if (toRemove.Count == 0)
        {
            return;
        }

        _store.DeleteDoctors(toRemove.Select(d => d.Id));
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void EditSelectedDoctor()
    {
        if (doctorsGrid.CurrentRow?.DataBoundItem is not Doctor doctor)
        {
            return;
        }

        using var dialog = new AddDoctorForm();
        dialog.Doctor = new Doctor
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Position = doctor.Position,
            Qualification = doctor.Qualification,
            Specialization = doctor.Specialization
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var updated = dialog.Doctor;
        updated.Id = doctor.Id;

        _store.UpdateDoctor(updated);
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void AddDiagnosis()
    {
        if (_store.Patients.Count == 0 || _store.Doctors.Count == 0)
        {
            MessageBox.Show(
                "Чтобы добавить диагноз, сначала добавьте хотя бы одного пациента и врача.",
                "Недостаточно данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var dialog = new AddDiagnosisForm(_store.Patients.ToList(), _store.Doctors.ToList());
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _store.AddDiagnosis(dialog.CurrentDiagnosis);
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void DeleteSelectedDiagnoses()
    {
        var toRemove = diagnosesGrid.SelectedRows
            .Cast<DataGridViewRow>()
            .Select(r => r.DataBoundItem)
            .OfType<Diagnosis>()
            .ToList();

        if (toRemove.Count == 0)
        {
            return;
        }

        _store.DeleteDiagnoses(toRemove.Select(d => d.Id));
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void EditSelectedDiagnosis()
    {
        if (diagnosesGrid.CurrentRow?.DataBoundItem is not Diagnosis diagnosis)
        {
            return;
        }

        using var dialog = new AddDiagnosisForm(_store.Patients.ToList(), _store.Doctors.ToList());
        dialog.CurrentDiagnosis = new Diagnosis
        {
            Id = diagnosis.Id,
            PatientId = diagnosis.PatientId,
            DoctorId = diagnosis.DoctorId,
            DiagnosisName = diagnosis.DiagnosisName,
            RequiresOutpatient = diagnosis.RequiresOutpatient,
            WorkLossDays = diagnosis.WorkLossDays,
            OnDispensary = diagnosis.OnDispensary,
            StartDate = diagnosis.StartDate
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var updated = dialog.CurrentDiagnosis;
        updated.Id = diagnosis.Id;

        _store.UpdateDiagnosis(updated);
        RefreshBindings();
        RefreshOutpatientView();
    }

    private void diagnosesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= diagnosesGrid.Rows.Count)
        {
            return;
        }

        if (diagnosesGrid.Rows[e.RowIndex].DataBoundItem is not Diagnosis diag)
        {
            return;
        }

        var columnName = diagnosesGrid.Columns[e.ColumnIndex].Name;
        if (columnName == "PatientColumn")
        {
            var patient = _store.Patients.FirstOrDefault(p => p.Id == diag.PatientId);
            e.Value = patient?.FullName ?? $"Пациент #{diag.PatientId}";
            e.FormattingApplied = true;
        }
        else if (columnName == "DoctorColumn")
        {
            var doctor = _store.Doctors.FirstOrDefault(d => d.Id == diag.DoctorId);
            e.Value = doctor?.DisplayName ?? $"Врач #{diag.DoctorId}";
            e.FormattingApplied = true;
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
    }

    private void RefreshBindings()
    {
        _patientsSource.ResetBindings(false);
        _doctorsSource.ResetBindings(false);

        if (_showOnlyOutpatientDiagnoses)
        {
            _diagnosesSource.DataSource = _store.Diagnoses.Where(d => d.RequiresOutpatient).ToList();
        }
        else
        {
            _diagnosesSource.DataSource = _store.Diagnoses;
        }

        _diagnosesSource.ResetBindings(false);
    }

    private void ToggleOutpatientDiagnoses()
    {
        _showOnlyOutpatientDiagnoses = !_showOnlyOutpatientDiagnoses;
        RefreshBindings();

        filterOutpatientDiagnosesButton.Text = _showOnlyOutpatientDiagnoses
            ? "Показать все диагнозы"
            : "Только амбулаторные";
    }
}
