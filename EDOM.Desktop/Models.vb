Public Class User
    Public Property Nim As String
    Public Property Name As String
    Public Property Program As String
    ''' mahasiswa, dosen, atau admin.
    Public Property Role As String = "mahasiswa"

    Public ReadOnly Property IsMahasiswa As Boolean
        Get
            Return Role <> "dosen" AndAlso Role <> "admin"
        End Get
    End Property

    ''' Inisial untuk avatar, mis. "Nadra Arifin" -> "NA".
    Public ReadOnly Property Initials As String
        Get
            Dim parts = Name.Split(" "c, StringSplitOptions.RemoveEmptyEntries)
            If parts.Length = 0 Then Return "?"
            If parts.Length = 1 Then Return parts(0).Substring(0, 1).ToUpperInvariant()
            Return (parts(0).Substring(0, 1) & parts(parts.Length - 1).Substring(0, 1)).ToUpperInvariant()
        End Get
    End Property
End Class

''' Hasil penilaian terkumpul satu mata kuliah: dipakai layar dosen dan admin.
Public Class CourseResult
    Public Property Code As String
    Public Property Name As String
    Public Property ClassName As String
    Public Property Lecturer As String
    Public Property DosenNim As String
    Public Property Responden As Integer
    Public Property ScoreA As Double
    Public Property ScoreB As Double
    Public Property ScoreC As Double
    Public Property ScoreD As Double
    ''' Rata-rata umum yang tersimpan di riwayat; dipakai bila rincian kompetensi kosong.
    Public Property Average As Double

    ''' Skor fuzzy dari rata-rata tiap kompetensi; 0 bila belum ada penilaian.
    Public ReadOnly Property Score As Double
        Get
            If Responden = 0 Then Return 0
            If ScoreA > 0 OrElse ScoreB > 0 OrElse ScoreC > 0 OrElse ScoreD > 0 Then
                Return FuzzyMamdani.Evaluate(ScoreA, ScoreB, ScoreC, ScoreD).Score
            End If
            Return FuzzyMamdani.Evaluate(Average, Average, Average, Average).Score
        End Get
    End Property

    Public ReadOnly Property Predikat As String
        Get
            If Responden = 0 Then Return "Belum ada"
            Return FuzzyMamdani.Predikat(Score)
        End Get
    End Property
End Class

Public Class Course
    Public Property Code As String
    Public Property Name As String
    Public Property Lecturer As String
    ''' NIDN/NIP dosen pengampu; kosong berarti belum ditetapkan.
    Public Property DosenNim As String = ""
    Public Property ClassName As String
    Public Property Schedule As String
    Public Property Credits As Integer
    Public Property Status As String
    Public Property Average As Double
End Class

Public Class AssessmentQuestion
    Public Property Number As Integer
    Public Property Aspect As String
    Public Property Prompt As String
    Public Property Value As Integer
End Class

Public Class AspectInfo
    Public Property Code As String
    Public Property Name As String
    Public Property Answered As Integer
    Public Property Total As Integer
    Public Property Score As Double
End Class

Public Class HistoryEntry
    Public Property Id As Integer
    Public Property Code As String
    Public Property Name As String
    Public Property Lecturer As String
    Public Property ClassName As String
    Public Property Submitted As String
    Public Property Average As Double
    Public Property Status As String
    ''' Rata-rata tiap kompetensi saat dikirim; 0 untuk riwayat lama.
    Public Property ScoreA As Double
    Public Property ScoreB As Double
    Public Property ScoreC As Double
    Public Property ScoreD As Double

    ''' Skor EDOM 0 - 100 dari keempat kompetensi saat dikirim. Riwayat lama yang
    ''' belum menyimpan rincian memakai rata-rata umum untuk keempatnya.
    Public ReadOnly Property Score As Double
        Get
            If ScoreA > 0 OrElse ScoreB > 0 OrElse ScoreC > 0 OrElse ScoreD > 0 Then
                Return FuzzyMamdani.Evaluate(ScoreA, ScoreB, ScoreC, ScoreD).Score
            End If
            Return FuzzyMamdani.Evaluate(Average, Average, Average, Average).Score
        End Get
    End Property

    Public ReadOnly Property Predikat As String
        Get
            Return FuzzyMamdani.Predikat(Score)
        End Get
    End Property
End Class

''' Data aplikasi yang sedang dipakai layar. Isinya dimuat dari SQLite oleh EdomStore;
''' daftar di bawah hanya menjadi data awal saat database pertama kali dibuat.
Public Module SampleData
    ''' Mahasiswa yang sedang masuk. Diisi LoginForm setelah autentikasi berhasil.
    Public Property CurrentUser As User

    Public ReadOnly Property CurrentFirstName As String
        Get
            If CurrentUser Is Nothing Then Return "Mahasiswa"
            Dim parts = CurrentUser.Name.Split(" "c, StringSplitOptions.RemoveEmptyEntries)
            Return If(parts.Length > 0, parts(0), "Mahasiswa")
        End Get
    End Property

    Public ReadOnly Courses As New List(Of Course)
    Public ReadOnly Questions As New List(Of AssessmentQuestion)
    Public ReadOnly Aspects As New List(Of AspectInfo)
    Public ReadOnly History As New List(Of HistoryEntry)

    ''' Kode mata kuliah yang sedang dinilai. Kosong berarti pilihan otomatis.
    Public Property ActiveCourseCode As String

    ''' Mata kuliah yang sedang dinilai: yang dipilih, atau mata kuliah pertama
    ''' yang belum dinilai.
    Public ReadOnly Property ActiveCourse As Course
        Get
            If Courses.Count = 0 Then Return Nothing
            If Not String.IsNullOrEmpty(ActiveCourseCode) Then
                For Each course In Courses
                    If course.Code = ActiveCourseCode Then Return course
                Next
            End If
            For Each course In Courses
                If course.Status <> "Selesai" Then Return course
            Next
            Return Courses(0)
        End Get
    End Property

    Public Sub SelectCourse(code As String)
        ActiveCourseCode = code
    End Sub

    Public Function CompletedCourses() As Integer
        Dim total = 0
        For Each course In Courses
            If course.Status = "Selesai" Then total += 1
        Next
        Return total
    End Function

    Public Function PendingCourses() As Integer
        Return Math.Max(Courses.Count - CompletedCourses(), 0)
    End Function

    Public Function HistoryAverage() As Double
        If History.Count = 0 Then Return 0
        Dim total = 0.0
        For Each entry In History
            total += entry.Average
        Next
        Return total / History.Count
    End Function

    Public Function AnsweredCount() As Integer
        Dim total = 0
        For Each question In Questions
            If question.Value > 0 Then total += 1
        Next
        Return total
    End Function

    ''' Rata-rata butir satu kompetensi yang sudah dijawab (skala 1-5), 0 bila kosong.
    Public Function AnswerAverageFor(aspect As String) As Double
        Dim total = 0.0
        Dim count = 0
        For Each question In Questions
            If question.Aspect = aspect AndAlso question.Value > 0 Then
                total += question.Value
                count += 1
            End If
        Next
        If count = 0 Then Return 0
        Return total / count
    End Function

    ''' Rata-rata seluruh butir yang sudah dijawab (skala 1-5).
    Public Function AnswerAverage() As Double
        Dim total = 0.0
        Dim count = 0
        For Each question In Questions
            If question.Value > 0 Then
                total += question.Value
                count += 1
            End If
        Next
        If count = 0 Then Return 0
        Return total / count
    End Function

    Friend Function SeedCourses() As List(Of Course)
        Return New List(Of Course) From {
            New Course With {
                .Code = "TI4201", .Name = "Pemrograman Web",
                .Lecturer = "Dr. Ir. Sri Lestari, M.T.", .ClassName = "A", .DosenNim = "198001012005",
                .Schedule = "Senin 08.00", .Credits = 3, .Status = "Belum dinilai", .Average = 0
            },
            New Course With {
                .Code = "TI4210", .Name = "Basis Data Lanjut",
                .Lecturer = "Ahmad Fauzi, S.Kom., M.Kom.", .ClassName = "B", .DosenNim = "198505202010",
                .Schedule = "Selasa 10.00", .Credits = 3, .Status = "Belum dinilai", .Average = 0
            },
            New Course With {
                .Code = "TI4222", .Name = "Interaksi Manusia & Komputer",
                .Lecturer = "Dr. Ir. Sri Lestari, M.T.", .ClassName = "A", .DosenNim = "198001012005",
                .Schedule = "Rabu 13.00", .Credits = 2, .Status = "Belum dinilai", .Average = 0
            }
        }
    End Function

    ' 27 butir EDOM: Pedagogik 9, Profesional 8, Kepribadian 6, Sosial 4.
    Friend Function SeedQuestions() As List(Of AssessmentQuestion)
        Return New List(Of AssessmentQuestion) From {
            New AssessmentQuestion With {.Number = 1, .Aspect = "A", .Prompt = "Kesiapan memberikan kuliah dan/atau praktik/praktikum", .Value = 4},
            New AssessmentQuestion With {.Number = 2, .Aspect = "A", .Prompt = "Keteraturan dan ketertiban penyelenggaraan perkuliahan", .Value = 4},
            New AssessmentQuestion With {.Number = 3, .Aspect = "A", .Prompt = "Kemampuan menghidupkan suasana kelas", .Value = 3},
            New AssessmentQuestion With {.Number = 4, .Aspect = "A", .Prompt = "Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas", .Value = 4},
            New AssessmentQuestion With {.Number = 5, .Aspect = "A", .Prompt = "Pemanfaatan media dan teknologi pembelajaran", .Value = 3},
            New AssessmentQuestion With {.Number = 6, .Aspect = "A", .Prompt = "Keanekaragaman cara pengukuran/penilaian hasil belajar", .Value = 4},
            New AssessmentQuestion With {.Number = 7, .Aspect = "A", .Prompt = "Pemberian umpan balik terhadap tugas/penilaian", .Value = 4},
            New AssessmentQuestion With {.Number = 8, .Aspect = "A", .Prompt = "Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah", .Value = 3},
            New AssessmentQuestion With {.Number = 9, .Aspect = "A", .Prompt = "Kesesuaian nilai yang diberikan dengan hasil belajar", .Value = 4},
            New AssessmentQuestion With {.Number = 10, .Aspect = "B", .Prompt = "Penguasaan materi mata kuliah yang diampu", .Value = 4},
            New AssessmentQuestion With {.Number = 11, .Aspect = "B", .Prompt = "Kemampuan menjelaskan konsep secara sistematis dan runtut", .Value = 4},
            New AssessmentQuestion With {.Number = 12, .Aspect = "B", .Prompt = "Kemampuan mengaitkan materi dengan perkembangan ilmu terkini", .Value = 4},
            New AssessmentQuestion With {.Number = 13, .Aspect = "B", .Prompt = "Penggunaan contoh dan kasus nyata dalam perkuliahan", .Value = 5},
            New AssessmentQuestion With {.Number = 14, .Aspect = "B", .Prompt = "Ketepatan dan kejelasan dalam menjawab pertanyaan mahasiswa", .Value = 4},
            New AssessmentQuestion With {.Number = 15, .Aspect = "B", .Prompt = "Kesesuaian materi kuliah dengan silabus/RPS", .Value = 4},
            New AssessmentQuestion With {.Number = 16, .Aspect = "B", .Prompt = "Pemberian tugas yang mendukung pemahaman materi", .Value = 4},
            New AssessmentQuestion With {.Number = 17, .Aspect = "B", .Prompt = "Kemampuan membimbing mahasiswa memahami materi", .Value = 4},
            New AssessmentQuestion With {.Number = 18, .Aspect = "C", .Prompt = "Keteladanan dalam bersikap dan berperilaku", .Value = 4},
            New AssessmentQuestion With {.Number = 19, .Aspect = "C", .Prompt = "Kedisiplinan hadir dan mengakhiri perkuliahan tepat waktu", .Value = 4},
            New AssessmentQuestion With {.Number = 20, .Aspect = "C", .Prompt = "Kesabaran dan keramahan dalam menghadapi mahasiswa", .Value = 4},
            New AssessmentQuestion With {.Number = 21, .Aspect = "C", .Prompt = "Keadilan dalam memberi perlakuan dan penilaian", .Value = 3},
            New AssessmentQuestion With {.Number = 22, .Aspect = "C", .Prompt = "Keterbukaan terhadap kritik dan saran mahasiswa", .Value = 4},
            New AssessmentQuestion With {.Number = 23, .Aspect = "C", .Prompt = "Konsistensi antara ucapan dan tindakan", .Value = 4},
            New AssessmentQuestion With {.Number = 24, .Aspect = "D", .Prompt = "Kemampuan berkomunikasi dengan baik dan mudah dipahami", .Value = 4},
            New AssessmentQuestion With {.Number = 25, .Aspect = "D", .Prompt = "Sikap menghargai pendapat mahasiswa", .Value = 4},
            New AssessmentQuestion With {.Number = 26, .Aspect = "D", .Prompt = "Kerja sama dengan mahasiswa dalam kegiatan pembelajaran", .Value = 4},
            New AssessmentQuestion With {.Number = 27, .Aspect = "D", .Prompt = "Kepedulian terhadap kesulitan belajar mahasiswa", .Value = 4}
        }
    End Function

    Friend Function SeedAspects() As List(Of AspectInfo)
        Return New List(Of AspectInfo) From {
            New AspectInfo With {.Code = "A", .Name = "Pedagogik", .Answered = 9, .Total = 9, .Score = 4.6},
            New AspectInfo With {.Code = "B", .Name = "Profesional", .Answered = 8, .Total = 8, .Score = 4.2},
            New AspectInfo With {.Code = "C", .Name = "Kepribadian", .Answered = 6, .Total = 6, .Score = 3.8},
            New AspectInfo With {.Code = "D", .Name = "Sosial", .Answered = 4, .Total = 4, .Score = 4.0}
        }
    End Function

    Friend Function SeedHistory() As List(Of HistoryEntry)
        Return New List(Of HistoryEntry) From {
            New HistoryEntry With {.Code = "TI4102", .Name = "Algoritma & Struktur Data", .Lecturer = "Dr. Bayu Prakoso, M.T.", .ClassName = "A", .Submitted = "12 Nov 2026", .Average = 4.6, .Status = "Selesai"},
            New HistoryEntry With {.Code = "TI4115", .Name = "Jaringan Komputer", .Lecturer = "Ir. Dewi Anggraini, M.T.", .ClassName = "A", .Submitted = "10 Nov 2026", .Average = 4.2, .Status = "Selesai"},
            New HistoryEntry With {.Code = "TI4106", .Name = "Sistem Operasi", .Lecturer = "Hendra Wijaya, M.Kom.", .ClassName = "B", .Submitted = "08 Nov 2026", .Average = 4.8, .Status = "Selesai"},
            New HistoryEntry With {.Code = "TI4218", .Name = "Rekayasa Perangkat Lunak", .Lecturer = "Siti Aminah, M.Kom.", .ClassName = "A", .Submitted = "05 Nov 2026", .Average = 4.5, .Status = "Selesai"},
            New HistoryEntry With {.Code = "TI4007", .Name = "Matematika Diskrit", .Lecturer = "Dr. Agus Salim, M.Sc.", .ClassName = "A", .Submitted = "02 Nov 2026", .Average = 3.9, .Status = "Selesai"},
            New HistoryEntry With {.Code = "TI4301", .Name = "Etika Profesi", .Lecturer = "Prof. Dr. Lestari H.", .ClassName = "A", .Submitted = "28 Okt 2026", .Average = 4.7, .Status = "Selesai"}
        }
    End Function
End Module
