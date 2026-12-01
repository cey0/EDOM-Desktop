Imports System.Globalization
Imports System.IO
Imports Microsoft.Data.Sqlite

''' Penyimpanan lokal EDOM. Seluruh data (mata kuliah, butir, jawaban, riwayat)
''' disimpan di satu file SQLite: %LOCALAPPDATA%\EDOM\edom.db
Public Module EdomStore
    Private _databasePath As String = ""
    Private ReadOnly MonthNames As String() = {"Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agu", "Sep", "Okt", "Nov", "Des"}

    ' Akun mahasiswa awal yang dibuat sekali saat database dibuat.
    Public Const DefaultNim As String = "2311082001"
    Public Const DefaultName As String = "Nadra Arifin"
    Public Const DefaultProgram As String = "Mahasiswa · TI 2023"
    Public Const DefaultPassword As String = "edom123"

    Public ReadOnly Property DatabasePath As String
        Get
            If _databasePath.Length = 0 Then
                _databasePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "EDOM", "edom.db")
            End If
            Return _databasePath
        End Get
    End Property

    ''' Membuat skema, mengisi data awal sekali saja, lalu memuat isinya ke SampleData.
    Public Sub Initialize()
        Using connection = Open()
            CreateSchema(connection)
            If ReadMeta(connection, "seeded") <> "1" Then
                Seed(connection)
                WriteMeta(connection, "seeded", "1")
            End If
            EnsureDefaultUser(connection)
        End Using
        Reload()
    End Sub

    ''' Memuat ulang seluruh data dari database ke daftar di SampleData.
    Public Sub Reload()
        Using connection = Open()
            SampleData.Courses.Clear()
            Using command = connection.CreateCommand()
                command.CommandText = "SELECT code, name, lecturer, class_name, schedule, credits, status, average FROM courses ORDER BY id"
                Using reader = command.ExecuteReader()
                    Do While reader.Read()
                        SampleData.Courses.Add(New Course With {
                            .Code = reader.GetString(0),
                            .Name = reader.GetString(1),
                            .Lecturer = reader.GetString(2),
                            .ClassName = reader.GetString(3),
                            .Schedule = reader.GetString(4),
                            .Credits = reader.GetInt32(5),
                            .Status = reader.GetString(6),
                            .Average = reader.GetDouble(7)
                        })
                    Loop
                End Using
            End Using

            SampleData.Questions.Clear()
            Using command = connection.CreateCommand()
                command.CommandText = "SELECT number, aspect, prompt FROM questions ORDER BY number"
                Using reader = command.ExecuteReader()
                    Do While reader.Read()
                        SampleData.Questions.Add(New AssessmentQuestion With {
                            .Number = reader.GetInt32(0),
                            .Aspect = reader.GetString(1),
                            .Prompt = reader.GetString(2),
                            .Value = 0
                        })
                    Loop
                End Using
            End Using

            SampleData.Aspects.Clear()
            Using command = connection.CreateCommand()
                command.CommandText = "SELECT code, name, answered, total, score FROM aspects ORDER BY code"
                Using reader = command.ExecuteReader()
                    Do While reader.Read()
                        SampleData.Aspects.Add(New AspectInfo With {
                            .Code = reader.GetString(0),
                            .Name = reader.GetString(1),
                            .Answered = reader.GetInt32(2),
                            .Total = reader.GetInt32(3),
                            .Score = reader.GetDouble(4)
                        })
                    Loop
                End Using
            End Using

            SampleData.History.Clear()
            Using command = connection.CreateCommand()
                command.CommandText = "SELECT id, code, name, lecturer, class_name, submitted, average, status FROM history ORDER BY id DESC"
                Using reader = command.ExecuteReader()
                    Do While reader.Read()
                        SampleData.History.Add(New HistoryEntry With {
                            .Id = reader.GetInt32(0),
                            .Code = reader.GetString(1),
                            .Name = reader.GetString(2),
                            .Lecturer = reader.GetString(3),
                            .ClassName = reader.GetString(4),
                            .Submitted = reader.GetString(5),
                            .Average = reader.GetDouble(6),
                            .Status = reader.GetString(7)
                        })
                    Loop
                End Using
            End Using
        End Using
        LoadAnswers()
    End Sub

    ''' Memuat jawaban mata kuliah yang sedang dipilih ke SampleData.Questions.
    Public Sub LoadAnswers()
        Dim course = SampleData.ActiveCourse
        If course Is Nothing Then Return
        Dim stored As New Dictionary(Of Integer, Integer)
        Using connection = Open()
            Using command = connection.CreateCommand()
                command.CommandText = "SELECT number, value FROM answers WHERE course_code = $code"
                command.Parameters.AddWithValue("$code", course.Code)
                Using reader = command.ExecuteReader()
                    Do While reader.Read()
                        stored(reader.GetInt32(0)) = reader.GetInt32(1)
                    Loop
                End Using
            End Using
        End Using
        For Each question In SampleData.Questions
            Dim value As Integer
            question.Value = If(stored.TryGetValue(question.Number, value), value, 0)
        Next
    End Sub

    ''' Memeriksa NIM dan kata sandi terhadap tabel users.
    ''' Mengembalikan Nothing bila akun tidak ada atau kata sandi salah.
    Public Function Authenticate(nim As String, password As String) As User
        If String.IsNullOrWhiteSpace(nim) OrElse String.IsNullOrEmpty(password) Then Return Nothing
        Using connection = Open()
            Using command = connection.CreateCommand()
                command.CommandText = "SELECT nim, name, program, password_hash, password_salt FROM users WHERE nim = $nim"
                command.Parameters.AddWithValue("$nim", nim.Trim())
                Using reader = command.ExecuteReader()
                    If Not reader.Read() Then Return Nothing
                    Dim storedHash = Convert.FromBase64String(reader.GetString(3))
                    Dim salt = Convert.FromBase64String(reader.GetString(4))
                    If Not Security.Cryptography.CryptographicOperations.FixedTimeEquals(storedHash, HashPassword(password, salt)) Then Return Nothing
                    Return New User With {
                        .Nim = reader.GetString(0),
                        .Name = reader.GetString(1),
                        .Program = reader.GetString(2)
                    }
                End Using
            End Using
        End Using
    End Function

    Private Function HashPassword(password As String, salt As Byte()) As Byte()
        Using derive As New Security.Cryptography.Rfc2898DeriveBytes(password, salt, 100000, Security.Cryptography.HashAlgorithmName.SHA256)
            Return derive.GetBytes(32)
        End Using
    End Function

    ''' Database lama (sebelum tabel users ada) tetap mendapat akun demo.
    Private Sub EnsureDefaultUser(connection As SqliteConnection)
        Using command = connection.CreateCommand()
            command.CommandText = "SELECT COUNT(*) FROM users"
            If Convert.ToInt32(command.ExecuteScalar()) > 0 Then Return
        End Using
        InsertUser(connection, Nothing, DefaultNim, DefaultName, DefaultProgram, DefaultPassword)
    End Sub

    Private Sub InsertUser(connection As SqliteConnection, transaction As SqliteTransaction,
                           nim As String, name As String, program As String, password As String)
        Dim salt = Security.Cryptography.RandomNumberGenerator.GetBytes(16)
        Dim hash = HashPassword(password, salt)
        Using command = connection.CreateCommand()
            If transaction IsNot Nothing Then command.Transaction = transaction
            command.CommandText =
                "INSERT INTO users (nim, name, program, password_hash, password_salt) " &
                "VALUES ($nim, $name, $program, $hash, $salt)"
            command.Parameters.AddWithValue("$nim", nim)
            command.Parameters.AddWithValue("$name", name)
            command.Parameters.AddWithValue("$program", program)
            command.Parameters.AddWithValue("$hash", Convert.ToBase64String(hash))
            command.Parameters.AddWithValue("$salt", Convert.ToBase64String(salt))
            command.ExecuteNonQuery()
        End Using
    End Sub

    ''' Mengembalikan data penilaian ke kondisi awal: seluruh riwayat dihapus,
    ''' semua mata kuliah kembali "Belum dinilai", dan jawaban ke nilai awal.
    ''' Akun pengguna tidak diubah.
    Public Sub ResetAssessmentData()
        Using connection = Open()
            Using transaction = connection.BeginTransaction()
                Execute(transaction, "DELETE FROM history")
                Execute(transaction, "DELETE FROM answers")
                Execute(transaction, "UPDATE courses SET status = 'Belum dinilai', average = 0")
                transaction.Commit()
            End Using
        End Using
        SampleData.ActiveCourseCode = Nothing
        Reload()
    End Sub

    Private Sub Execute(transaction As SqliteTransaction, sql As String)
        Using command = transaction.Connection.CreateCommand()
            command.Transaction = transaction
            command.CommandText = sql
            command.ExecuteNonQuery()
        End Using
    End Sub

    ''' Menyimpan satu jawaban butir agar draf tetap ada setelah aplikasi ditutup.
    Public Sub SaveAnswer(number As Integer, value As Integer)
        Dim course = SampleData.ActiveCourse
        If course Is Nothing Then Return
        Using connection = Open()
            Using command = connection.CreateCommand()
                command.CommandText =
                    "INSERT INTO answers (course_code, number, value) VALUES ($code, $number, $value) " &
                    "ON CONFLICT(course_code, number) DO UPDATE SET value = $value"
                command.Parameters.AddWithValue("$code", course.Code)
                command.Parameters.AddWithValue("$value", value)
                command.Parameters.AddWithValue("$number", number)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ''' Menyimpan penilaian yang dikirim ke riwayat dan menandai mata kuliah selesai.
    ''' Mengembalikan False bila mata kuliah ini sudah pernah dinilai.
    Public Function SubmitAssessment() As Boolean
        Dim course = SampleData.ActiveCourse
        If course Is Nothing Then Return False
        If course.Status = "Selesai" Then Return False
        If SampleData.AnsweredCount() = 0 Then Return False

        Dim average = SampleData.AnswerAverage()
        Using connection = Open()
            Using transaction = connection.BeginTransaction()
                Using command = connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText =
                        "INSERT INTO history (code, name, lecturer, class_name, submitted, average, status) " &
                        "VALUES ($code, $name, $lecturer, $class, $submitted, $average, 'Selesai')"
                    command.Parameters.AddWithValue("$code", course.Code)
                    command.Parameters.AddWithValue("$name", course.Name)
                    command.Parameters.AddWithValue("$lecturer", course.Lecturer)
                    command.Parameters.AddWithValue("$class", course.ClassName)
                    command.Parameters.AddWithValue("$submitted", FormatDate(DateTime.Now))
                    command.Parameters.AddWithValue("$average", average)
                    command.ExecuteNonQuery()
                End Using

                Using command = connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText = "UPDATE courses SET status = 'Selesai', average = $average WHERE code = $code"
                    command.Parameters.AddWithValue("$average", average)
                    command.Parameters.AddWithValue("$code", course.Code)
                    command.ExecuteNonQuery()
                End Using
                transaction.Commit()
            End Using
        End Using
        Reload()
        Return True
    End Function

    ''' "01 Des 2026" - bulan mengikuti penulisan data riwayat yang sudah ada.
    Public Function FormatDate(value As DateTime) As String
        Return value.ToString("dd", CultureInfo.InvariantCulture) & " " & MonthNames(value.Month - 1) & " " &
               value.ToString("yyyy", CultureInfo.InvariantCulture)
    End Function

    Private Function Open() As SqliteConnection
        Dim folder = Path.GetDirectoryName(DatabasePath)
        If Not String.IsNullOrEmpty(folder) Then Directory.CreateDirectory(folder)
        Dim connection As New SqliteConnection("Data Source=" & DatabasePath)
        connection.Open()
        Return connection
    End Function

    Private Sub CreateSchema(connection As SqliteConnection)
        Using command = connection.CreateCommand()
            command.CommandText =
                "CREATE TABLE IF NOT EXISTS meta (key TEXT PRIMARY KEY, value TEXT);" &
                "CREATE TABLE IF NOT EXISTS courses (id INTEGER PRIMARY KEY AUTOINCREMENT, code TEXT NOT NULL UNIQUE, name TEXT NOT NULL, lecturer TEXT NOT NULL, class_name TEXT NOT NULL, schedule TEXT NOT NULL, credits INTEGER NOT NULL, status TEXT NOT NULL, average REAL NOT NULL);" &
                "CREATE TABLE IF NOT EXISTS questions (number INTEGER PRIMARY KEY, aspect TEXT NOT NULL, prompt TEXT NOT NULL, value INTEGER NOT NULL);" &
                "CREATE TABLE IF NOT EXISTS aspects (code TEXT PRIMARY KEY, name TEXT NOT NULL, answered INTEGER NOT NULL, total INTEGER NOT NULL, score REAL NOT NULL);" &
                "CREATE TABLE IF NOT EXISTS history (id INTEGER PRIMARY KEY AUTOINCREMENT, code TEXT NOT NULL, name TEXT NOT NULL, lecturer TEXT NOT NULL, class_name TEXT NOT NULL, submitted TEXT NOT NULL, average REAL NOT NULL, status TEXT NOT NULL);" &
                "CREATE TABLE IF NOT EXISTS users (id INTEGER PRIMARY KEY AUTOINCREMENT, nim TEXT NOT NULL UNIQUE, name TEXT NOT NULL, program TEXT NOT NULL, password_hash TEXT NOT NULL, password_salt TEXT NOT NULL);" &
                "CREATE TABLE IF NOT EXISTS answers (course_code TEXT NOT NULL, number INTEGER NOT NULL, value INTEGER NOT NULL, PRIMARY KEY (course_code, number));"
            command.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub Seed(connection As SqliteConnection)
        Using transaction = connection.BeginTransaction()
            For Each course In SampleData.SeedCourses()
                Using command = connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText =
                        "INSERT INTO courses (code, name, lecturer, class_name, schedule, credits, status, average) " &
                        "VALUES ($code, $name, $lecturer, $class, $schedule, $credits, $status, $average)"
                    command.Parameters.AddWithValue("$code", course.Code)
                    command.Parameters.AddWithValue("$name", course.Name)
                    command.Parameters.AddWithValue("$lecturer", course.Lecturer)
                    command.Parameters.AddWithValue("$class", course.ClassName)
                    command.Parameters.AddWithValue("$schedule", course.Schedule)
                    command.Parameters.AddWithValue("$credits", course.Credits)
                    command.Parameters.AddWithValue("$status", course.Status)
                    command.Parameters.AddWithValue("$average", course.Average)
                    command.ExecuteNonQuery()
                End Using
            Next

            For Each question In SampleData.SeedQuestions()
                Using command = connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText = "INSERT INTO questions (number, aspect, prompt, value) VALUES ($number, $aspect, $prompt, $value)"
                    command.Parameters.AddWithValue("$number", question.Number)
                    command.Parameters.AddWithValue("$aspect", question.Aspect)
                    command.Parameters.AddWithValue("$prompt", question.Prompt)
                    command.Parameters.AddWithValue("$value", question.Value)
                    command.ExecuteNonQuery()
                End Using
            Next

            For Each aspect In SampleData.SeedAspects()
                Using command = connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText = "INSERT INTO aspects (code, name, answered, total, score) VALUES ($code, $name, $answered, $total, $score)"
                    command.Parameters.AddWithValue("$code", aspect.Code)
                    command.Parameters.AddWithValue("$name", aspect.Name)
                    command.Parameters.AddWithValue("$answered", aspect.Answered)
                    command.Parameters.AddWithValue("$total", aspect.Total)
                    command.Parameters.AddWithValue("$score", aspect.Score)
                    command.ExecuteNonQuery()
                End Using
            Next

            ' Riwayat awal diurutkan dari yang terlama supaya tampilan terbaru di atas.
            Dim seedHistory = SampleData.SeedHistory()
            For i = seedHistory.Count - 1 To 0 Step -1
                Dim entry = seedHistory(i)
                Using command = connection.CreateCommand()
                    command.Transaction = transaction
                    command.CommandText =
                        "INSERT INTO history (code, name, lecturer, class_name, submitted, average, status) " &
                        "VALUES ($code, $name, $lecturer, $class, $submitted, $average, $status)"
                    command.Parameters.AddWithValue("$code", entry.Code)
                    command.Parameters.AddWithValue("$name", entry.Name)
                    command.Parameters.AddWithValue("$lecturer", entry.Lecturer)
                    command.Parameters.AddWithValue("$class", entry.ClassName)
                    command.Parameters.AddWithValue("$submitted", entry.Submitted)
                    command.Parameters.AddWithValue("$average", entry.Average)
                    command.Parameters.AddWithValue("$status", entry.Status)
                    command.ExecuteNonQuery()
                End Using
            Next
            InsertUser(connection, transaction, DefaultNim, DefaultName, DefaultProgram, DefaultPassword)
            transaction.Commit()
        End Using
    End Sub

    Private Function ReadMeta(connection As SqliteConnection, key As String) As String
        Using command = connection.CreateCommand()
            command.CommandText = "SELECT value FROM meta WHERE key = $key"
            command.Parameters.AddWithValue("$key", key)
            Dim result As Object = command.ExecuteScalar()
            If result Is Nothing Then Return ""
            Return Convert.ToString(result)
        End Using
    End Function

    Private Sub WriteMeta(connection As SqliteConnection, key As String, value As String)
        Using command = connection.CreateCommand()
            command.CommandText = "INSERT INTO meta (key, value) VALUES ($key, $value) ON CONFLICT(key) DO UPDATE SET value = $value"
            command.Parameters.AddWithValue("$key", key)
            command.Parameters.AddWithValue("$value", value)
            command.ExecuteNonQuery()
        End Using
    End Sub
End Module
