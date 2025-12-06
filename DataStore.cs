using System.ComponentModel;
using Microsoft.Data.SqlClient;

namespace PolyclinicApp;

public class Patient
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-30);
    public string SocialStatus { get; set; } = string.Empty;
    public string CurrentCondition { get; set; } = string.Empty;

    public string FullName =>
        string.Join(" ", new[] { LastName, FirstName, MiddleName }.Where(x => !string.IsNullOrWhiteSpace(x)));
}

public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;

    public string DisplayName =>
        string.IsNullOrWhiteSpace(Specialization) ? FullName : $"{FullName} ({Specialization})";
}

public class Diagnosis
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public string DiagnosisName { get; set; } = string.Empty;
    public bool RequiresOutpatient { get; set; }
    public int WorkLossDays { get; set; }
    public bool OnDispensary { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
}

public record OutpatientRow(
    int DiagnosisId,
    string Patient,
    string Doctor,
    string Diagnosis,
    DateTime StartDate,
    int WorkLossDays,
    bool OnDispensary);

public class DataStore
{
    private readonly string _dbName = "PolyclinicDb";
    private readonly string _masterConnectionString;
    private readonly string _connectionString;

    public BindingList<Patient> Patients { get; } = new();
    public BindingList<Doctor> Doctors { get; } = new();
    public BindingList<Diagnosis> Diagnoses { get; } = new();

    public DataStore()
    {
        _masterConnectionString =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";
        _connectionString =
            $"Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog={_dbName};Integrated Security=True;TrustServerCertificate=True";

        EnsureDatabase();
        ReloadAll();
    }

    public void ReloadAll()
    {
        ReloadPatients();
        ReloadDoctors();
        ReloadDiagnoses();
    }

    public void ReloadPatients()
    {
        Patients.Clear();
        foreach (var p in LoadPatients())
        {
            Patients.Add(p);
        }
    }

    public void ReloadDoctors()
    {
        Doctors.Clear();
        foreach (var d in LoadDoctors())
        {
            Doctors.Add(d);
        }
    }

    public void ReloadDiagnoses()
    {
        Diagnoses.Clear();
        foreach (var d in LoadDiagnoses())
        {
            Diagnoses.Add(d);
        }
    }

    public Patient AddPatient(Patient patient)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
              VALUES (@LastName, @FirstName, @MiddleName, @BirthDate, @SocialStatus, @CurrentCondition);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            connection);
        cmd.Parameters.AddWithValue("@LastName", patient.LastName);
        cmd.Parameters.AddWithValue("@FirstName", patient.FirstName);
        cmd.Parameters.AddWithValue("@MiddleName", (object?)patient.MiddleName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@BirthDate", patient.BirthDate.Date);
        cmd.Parameters.AddWithValue("@SocialStatus", (object?)patient.SocialStatus ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CurrentCondition", (object?)patient.CurrentCondition ?? DBNull.Value);

        patient.Id = (int)cmd.ExecuteScalar()!;
        ReloadPatients();
        return patient;
    }

    public void UpdatePatient(Patient patient)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"UPDATE dbo.Patients
              SET LastName = @LastName,
                  FirstName = @FirstName,
                  MiddleName = @MiddleName,
                  BirthDate = @BirthDate,
                  SocialStatus = @SocialStatus,
                  CurrentCondition = @CurrentCondition
              WHERE Id = @Id;",
            connection);

        cmd.Parameters.AddWithValue("@Id", patient.Id);
        cmd.Parameters.AddWithValue("@LastName", patient.LastName);
        cmd.Parameters.AddWithValue("@FirstName", patient.FirstName);
        cmd.Parameters.AddWithValue("@MiddleName", (object?)patient.MiddleName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@BirthDate", patient.BirthDate.Date);
        cmd.Parameters.AddWithValue("@SocialStatus", (object?)patient.SocialStatus ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CurrentCondition", (object?)patient.CurrentCondition ?? DBNull.Value);

        cmd.ExecuteNonQuery();
        ReloadPatients();
    }

    public Doctor AddDoctor(Doctor doctor)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"INSERT INTO dbo.Doctors (FullName, Position, Qualification, Specialization)
              VALUES (@FullName, @Position, @Qualification, @Specialization);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            connection);
        cmd.Parameters.AddWithValue("@FullName", doctor.FullName);
        cmd.Parameters.AddWithValue("@Position", (object?)doctor.Position ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Qualification", (object?)doctor.Qualification ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Specialization", (object?)doctor.Specialization ?? DBNull.Value);

        doctor.Id = (int)cmd.ExecuteScalar()!;
        ReloadDoctors();
        return doctor;
    }

    public Diagnosis AddDiagnosis(Diagnosis diagnosis)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
              VALUES (@PatientId, @DoctorId, @DiagnosisName, @RequiresOutpatient, @WorkLossDays, @OnDispensary, @StartDate);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            connection);
        cmd.Parameters.AddWithValue("@PatientId", diagnosis.PatientId);
        cmd.Parameters.AddWithValue("@DoctorId", diagnosis.DoctorId);
        cmd.Parameters.AddWithValue("@DiagnosisName", diagnosis.DiagnosisName);
        cmd.Parameters.AddWithValue("@RequiresOutpatient", diagnosis.RequiresOutpatient);
        cmd.Parameters.AddWithValue("@WorkLossDays", diagnosis.WorkLossDays);
        cmd.Parameters.AddWithValue("@OnDispensary", diagnosis.OnDispensary);
        cmd.Parameters.AddWithValue("@StartDate", diagnosis.StartDate.Date);

        diagnosis.Id = (int)cmd.ExecuteScalar()!;
        ReloadDiagnoses();
        return diagnosis;
    }

    public void UpdateDoctor(Doctor doctor)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"UPDATE dbo.Doctors
              SET FullName = @FullName,
                  Position = @Position,
                  Qualification = @Qualification,
                  Specialization = @Specialization
              WHERE Id = @Id;",
            connection);

        cmd.Parameters.AddWithValue("@Id", doctor.Id);
        cmd.Parameters.AddWithValue("@FullName", doctor.FullName);
        cmd.Parameters.AddWithValue("@Position", (object?)doctor.Position ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Qualification", (object?)doctor.Qualification ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Specialization", (object?)doctor.Specialization ?? DBNull.Value);

        cmd.ExecuteNonQuery();
        ReloadDoctors();
    }

    public void UpdateDiagnosis(Diagnosis diagnosis)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"UPDATE dbo.Diagnoses
              SET PatientId = @PatientId,
                  DoctorId = @DoctorId,
                  DiagnosisName = @DiagnosisName,
                  RequiresOutpatient = @RequiresOutpatient,
                  WorkLossDays = @WorkLossDays,
                  OnDispensary = @OnDispensary,
                  StartDate = @StartDate
              WHERE Id = @Id;",
            connection);

        cmd.Parameters.AddWithValue("@Id", diagnosis.Id);
        cmd.Parameters.AddWithValue("@PatientId", diagnosis.PatientId);
        cmd.Parameters.AddWithValue("@DoctorId", diagnosis.DoctorId);
        cmd.Parameters.AddWithValue("@DiagnosisName", diagnosis.DiagnosisName);
        cmd.Parameters.AddWithValue("@RequiresOutpatient", diagnosis.RequiresOutpatient);
        cmd.Parameters.AddWithValue("@WorkLossDays", diagnosis.WorkLossDays);
        cmd.Parameters.AddWithValue("@OnDispensary", diagnosis.OnDispensary);
        cmd.Parameters.AddWithValue("@StartDate", diagnosis.StartDate.Date);

        cmd.ExecuteNonQuery();
        ReloadDiagnoses();
    }

    public void DeletePatients(IEnumerable<int> ids)
    {
        ExecuteDelete("dbo.Patients", ids);
        ReloadAll();
    }

    public void DeleteDoctors(IEnumerable<int> ids)
    {
        ExecuteDelete("dbo.Doctors", ids);
        ReloadAll();
    }

    public void DeleteDiagnoses(IEnumerable<int> ids)
    {
        ExecuteDelete("dbo.Diagnoses", ids);
        ReloadDiagnoses();
    }

    public IEnumerable<OutpatientRow> GetOutpatientPatients()
    {
        var rows = new List<OutpatientRow>();
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"SELECT d.Id,
                     (p.LastName + ' ' + p.FirstName + ' ' + ISNULL(p.MiddleName, '')) AS PatientName,
                     (doc.FullName + CASE WHEN ISNULL(doc.Specialization, '') <> '' THEN ' (' + doc.Specialization + ')' ELSE '' END) AS DoctorName,
                     d.DiagnosisName,
                     d.StartDate,
                     d.WorkLossDays,
                     d.OnDispensary
              FROM dbo.Diagnoses d
              INNER JOIN dbo.Patients p ON p.Id = d.PatientId
              INNER JOIN dbo.Doctors doc ON doc.Id = d.DoctorId
              WHERE d.RequiresOutpatient = 1
              ORDER BY d.StartDate DESC, d.Id DESC;",
            connection);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var row = new OutpatientRow(
                reader.GetInt32(0),
                reader.GetString(1).Trim(),
                reader.GetString(2).Trim(),
                reader.GetString(3),
                reader.GetDateTime(4),
                reader.GetInt32(5),
                reader.GetBoolean(6));
            rows.Add(row);
        }

        return rows;
    }

    private void ExecuteDelete(string table, IEnumerable<int> ids)
    {
        var list = ids.ToList();
        if (list.Count == 0)
        {
            return;
        }

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var parameters = list.Select((_, i) => $"@p{i}").ToArray();
        var cmd = new SqlCommand(
            $"DELETE FROM {table} WHERE Id IN ({string.Join(", ", parameters)});",
            connection);
        for (int i = 0; i < list.Count; i++)
        {
            cmd.Parameters.AddWithValue(parameters[i], list[i]);
        }

        cmd.ExecuteNonQuery();
    }

    private List<Patient> LoadPatients()
    {
        var result = new List<Patient>();
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"SELECT Id, LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition
              FROM dbo.Patients
              ORDER BY Id;",
            connection);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Patient
            {
                Id = reader.GetInt32(0),
                LastName = reader.GetString(1),
                FirstName = reader.GetString(2),
                MiddleName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                BirthDate = reader.GetDateTime(4),
                SocialStatus = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                CurrentCondition = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
            });
        }

        return result;
    }

    private List<Doctor> LoadDoctors()
    {
        var result = new List<Doctor>();
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"SELECT Id, FullName, Position, Qualification, Specialization
              FROM dbo.Doctors
              ORDER BY Id;",
            connection);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Doctor
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Position = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Qualification = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                Specialization = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
            });
        }

        return result;
    }

    private List<Diagnosis> LoadDiagnoses()
    {
        var result = new List<Diagnosis>();
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var cmd = new SqlCommand(
            @"SELECT Id, PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate
              FROM dbo.Diagnoses
              ORDER BY Id;",
            connection);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Diagnosis
            {
                Id = reader.GetInt32(0),
                PatientId = reader.GetInt32(1),
                DoctorId = reader.GetInt32(2),
                DiagnosisName = reader.GetString(3),
                RequiresOutpatient = reader.GetBoolean(4),
                WorkLossDays = reader.GetInt32(5),
                OnDispensary = reader.GetBoolean(6),
                StartDate = reader.GetDateTime(7)
            });
        }

        return result;
    }

    private void EnsureDatabase()
    {
        using var masterConnection = new SqlConnection(_masterConnectionString);
        masterConnection.Open();

        using (var cmd = masterConnection.CreateCommand())
        {
            cmd.CommandText = $"IF DB_ID('{_dbName}') IS NULL CREATE DATABASE [{_dbName}];";
            cmd.ExecuteNonQuery();
        }

        EnsureTables();
        SeedIfEmpty();
    }

    private void EnsureTables()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var script = @"
IF OBJECT_ID(N'dbo.Patients', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patients (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LastName NVARCHAR(100) NOT NULL,
        FirstName NVARCHAR(100) NOT NULL,
        MiddleName NVARCHAR(100) NULL,
        BirthDate DATE NOT NULL,
        SocialStatus NVARCHAR(100) NULL,
        CurrentCondition NVARCHAR(200) NULL
    );
END;

IF OBJECT_ID(N'dbo.Doctors', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doctors (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Position NVARCHAR(100) NULL,
        Qualification NVARCHAR(100) NULL,
        Specialization NVARCHAR(150) NULL
    );
END;

IF OBJECT_ID(N'dbo.Diagnoses', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Diagnoses (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PatientId INT NOT NULL,
        DoctorId INT NOT NULL,
        DiagnosisName NVARCHAR(200) NOT NULL,
        RequiresOutpatient BIT NOT NULL,
        WorkLossDays INT NOT NULL,
        OnDispensary BIT NOT NULL,
        StartDate DATE NOT NULL,
        CONSTRAINT FK_Diagnoses_Patients FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id) ON DELETE CASCADE,
        CONSTRAINT FK_Diagnoses_Doctors FOREIGN KEY (DoctorId) REFERENCES dbo.Doctors(Id) ON DELETE CASCADE
    );
END;";

        using var cmd = new SqlCommand(script, connection);
        cmd.ExecuteNonQuery();
    }

    private void SeedIfEmpty_Old()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var countCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Patients;", connection);
        var count = (int)countCmd.ExecuteScalar()!;
        if (count > 0)
        {
            return;
        }

        var script = @"
DECLARE @doc1 INT, @doc2 INT, @p1 INT, @p2 INT, @p3 INT;

INSERT INTO dbo.Doctors (FullName, Position, Qualification, Specialization)
VALUES (N'Иванов Алексей Сергеевич', N'Терапевт', N'Высшая категория', N'Участковый врач');
SET @doc1 = SCOPE_IDENTITY();

INSERT INTO dbo.Doctors (FullName, Position, Qualification, Specialization)
VALUES (N'Петрова Ольга Николаевна', N'Кардиолог', N'Первая категория', N'Сердечно-сосудистые заболевания');
SET @doc2 = SCOPE_IDENTITY();

INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
VALUES (N'Смирнов', N'Игорь', N'Павлович', '1984-04-23', N'Работающий', N'Стабилен');
SET @p1 = SCOPE_IDENTITY();

INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
VALUES (N'Федорова', N'Мария', N'Андреевна', '1992-11-02', N'Декрет', N'Нуждается в наблюдении');
SET @p2 = SCOPE_IDENTITY();

INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
VALUES (N'Громов', N'Семен', N'Никитич', '1978-01-15', N'Работающий', N'Удовлетворительное');
SET @p3 = SCOPE_IDENTITY();

INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
VALUES (@p1, @doc1, N'ОРВИ', 1, 7, 0, DATEADD(DAY, -14, CAST(GETDATE() AS DATE)));

INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
VALUES (@p2, @doc2, N'Наблюдение у кардиолога', 0, 0, 1, DATEADD(MONTH, -3, CAST(GETDATE() AS DATE)));

INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
VALUES (@p3, @doc1, N'Гипертоническая болезнь', 1, 10, 1, DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)));";

        using var cmd = new SqlCommand(script, connection);
        cmd.ExecuteNonQuery();
    }

    private void SeedIfEmpty()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var countCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Patients;", connection);
        var count = (int)countCmd.ExecuteScalar()!;
        if (count > 0)
        {
            return;
        }

        var script = @"
DECLARE @doc1 INT, @doc2 INT, @doc3 INT, @doc4 INT, @doc5 INT;
DECLARE @p1 INT, @p2 INT, @p3 INT, @p4 INT, @p5 INT;

INSERT INTO dbo.Doctors (FullName, Position, Qualification, Specialization)
VALUES (N'Иванов Сергей Петрович', N'Терапевт', N'Высшая категория', N'Терапия');
SET @doc1 = SCOPE_IDENTITY();

INSERT INTO dbo.Doctors (FullName, Position, Qualification, Specialization)
VALUES (N'Петрова Анна Викторовна', N'Педиатр', N'Первая категория', N'Педиатрия');
SET @doc2 = SCOPE_IDENTITY();

INSERT INTO dbo.Doctors (FullName, Position, Qualification, Specialization)
VALUES (N'Сидоров Дмитрий Игоревич', N'Хирург', N'Высшая категория', N'Общая хирургия');
SET @doc3 = SCOPE_IDENTITY();

INSERT INTO dbo.Doctors (FullName, Position, Qualification, Specialization)
VALUES (N'Кузнецова Ольга Николаевна', N'Кардиолог', N'Первая категория', N'Кардиология');
SET @doc4 = SCOPE_IDENTITY();

INSERT INTO dbo.Doctors (FullName, Position, Qualification, Specialization)
VALUES (N'Морозов Алексей Владимирович', N'Невролог', N'Вторая категория', N'Неврология');
SET @doc5 = SCOPE_IDENTITY();

INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
VALUES (N'Смирнов', N'Игорь', N'Алексеевич', '1985-03-12', N'Работающий', N'Жалобы на головную боль');
SET @p1 = SCOPE_IDENTITY();

INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
VALUES (N'Петрова', N'Мария', N'Сергеевна', '1990-07-25', N'Студент', N'Профилактический осмотр');
SET @p2 = SCOPE_IDENTITY();

INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
VALUES (N'Кузнецов', N'Андрей', N'Викторович', '1975-11-03', N'Пенсионер', N'Боли в спине');
SET @p3 = SCOPE_IDENTITY();

INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
VALUES (N'Иванова', N'Елена', N'Павловна', '2002-01-18', N'Школьник', N'Частые простуды');
SET @p4 = SCOPE_IDENTITY();

INSERT INTO dbo.Patients (LastName, FirstName, MiddleName, BirthDate, SocialStatus, CurrentCondition)
VALUES (N'Морозова', N'Ольга', N'Игоревна', '1968-09-30', N'Безработный', N'Гипертония');
SET @p5 = SCOPE_IDENTITY();

INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
VALUES (@p1, @doc1, N'Гипертоническая болезнь II ст.', 1, 10, 1, DATEADD(DAY, -20, CAST(GETDATE() AS DATE)));

INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
VALUES (@p2, @doc2, N'ОРВИ', 0, 0, 0, DATEADD(DAY, -5, CAST(GETDATE() AS DATE)));

INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
VALUES (@p3, @doc3, N'Остеохондроз поясничного отдела', 1, 14, 1, DATEADD(MONTH, -2, CAST(GETDATE() AS DATE)));

INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
VALUES (@p4, @doc4, N'Хронический тонзиллит', 0, 3, 0, DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)));

INSERT INTO dbo.Diagnoses (PatientId, DoctorId, DiagnosisName, RequiresOutpatient, WorkLossDays, OnDispensary, StartDate)
VALUES (@p5, @doc5, N'Неврастения', 1, 7, 0, DATEADD(DAY, -10, CAST(GETDATE() AS DATE)));";

        using var cmd2 = new SqlCommand(script, connection);
        cmd2.ExecuteNonQuery();
    }
}
