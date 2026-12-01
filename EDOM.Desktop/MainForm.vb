Public Partial Class MainForm
    Inherits Form

    Private _content As Panel
    Private _pageTitle As Label
    Private _pageSubtitle As Label
    Private _statusText As Label
    Private _current As String = ""
    Private ReadOnly _nav As New Dictionary(Of String, NavButton)

    Public Sub New()
        InitializeComponent()
        BackColor = Theme.Canvas
        Font = Theme.FontUI
        DoubleBuffered = True
        Size = New Size(1340, 860)
        PrepareDesignTimeData()
        BuildChrome()
    End Sub

    ''' Saat form dibuka di designer, isi database dimuat lebih dulu agar
    ''' pratinjau menampilkan data seperti saat aplikasi berjalan.
    Private Shared Sub PrepareDesignTimeData()
        If ComponentModel.LicenseManager.UsageMode <> ComponentModel.LicenseUsageMode.Designtime Then Return
        Try
            EdomStore.Initialize()
        Catch
            ' Pratinjau desain tetap tampil walau database tidak dapat dibuka.
        End Try
    End Sub

    Private Sub BuildChrome()
        SuspendLayout()

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 3,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 236))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))

        Dim sidebar = BuildSidebar()
        root.Controls.Add(sidebar, 0, 0)
        root.SetRowSpan(sidebar, 3)

        root.Controls.Add(BuildHeader(), 1, 0)

        _content = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Canvas,
            .Padding = New Padding(28, 20, 28, 18),
            .Margin = New Padding(0)
        }
        root.Controls.Add(_content, 1, 1)
        root.Controls.Add(BuildStatus(), 1, 2)

        Controls.Add(root)
        ResumeLayout(True)
        ShowScreen("beranda")
    End Sub

    Private Function BuildSidebar() As Panel
        Dim side As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }

        Dim inner As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 9,
            .BackColor = Theme.Surface,
            .Padding = New Padding(16, 16, 16, 14),
            .Margin = New Padding(0)
        }
        inner.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 60))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 46))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 46))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 46))
        inner.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 118))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 0))

        inner.Controls.Add(BuildLogo(), 0, 0)
        inner.Controls.Add(Ui.Label("MENU", Theme.FontMicro, Theme.Ink35, ContentAlignment.BottomLeft), 0, 2)
        inner.Controls.Add(MakeNav("beranda", ChrW(&HE80F), "Beranda"), 0, 3)
        inner.Controls.Add(MakeNav("penilaian", ChrW(&HE70F), "Penilaian"), 0, 4)
        inner.Controls.Add(MakeNav("riwayat", ChrW(&HE81C), "Riwayat"), 0, 5)
        inner.Controls.Add(BuildHelpCard(), 0, 7)

        Dim border As New Panel With {
            .Dock = DockStyle.Right,
            .Width = 1,
            .BackColor = Theme.Line,
            .Margin = New Padding(0)
        }

        side.Controls.Add(inner)
        side.Controls.Add(border)
        Return side
    End Function

    Private Function BuildLogo() As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 42))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim mark As New RoundedPanel With {
            .Size = New Size(36, 36),
            .CornerRadius = 10,
            .FillColor = Theme.Green,
            .BorderColor = Color.Empty,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0)
        }
        mark.Controls.Add(Ui.Label("E", Theme.FontH2, Color.White, ContentAlignment.MiddleCenter))

        Dim nameStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        nameStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        nameStack.Controls.Add(Ui.Label("EDOM", Theme.FontH2, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        nameStack.Controls.Add(Ui.Label("Evaluasi Dosen", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)

        row.Controls.Add(mark, 0, 0)
        row.Controls.Add(nameStack, 1, 0)
        Return row
    End Function

    Private Function MakeNav(key As String, glyph As String, labelText As String) As NavButton
        Dim button As New NavButton With {
            .Text = labelText,
            .IconGlyph = glyph,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 1, 0, 1)
        }
        AddHandler button.Click, Sub() Navigate(key)
        _nav(key) = button
        Return button
    End Function

    Private Function BuildHelpCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 10,
            .FillColor = Theme.Soft,
            .BorderColor = Theme.Line,
            .Padding = New Padding(12, 8, 12, 6),
            .Margin = New Padding(0, 0, 0, 14)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        stack.Controls.Add(Ui.Label("Butuh bantuan?", Theme.FontUISemi, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        stack.Controls.Add(Ui.Label("Panduan singkat pengisian EDOM", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)

        Dim guide As New PillButton With {
            .Text = "Buka panduan",
            .Font = Theme.FontUISemi,
            .ButtonColor = Theme.GreenSoft,
            .HoverColor = Theme.Green,
            .TextColor = Theme.Green,
            .BorderColor = Color.Empty,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 0, 4)
        }
        AddHandler guide.Click, Sub()
                                    MessageBox.Show(Me,
                                        "1. Buka menu Penilaian." & Environment.NewLine &
                                        "2. Isi seluruh butir: 9 pedagogik, 8 profesional, 6 kepribadian, 4 sosial." & Environment.NewLine &
                                        "3. Tinjau jawaban, lalu kirim penilaian." & Environment.NewLine & Environment.NewLine &
                                        "Penilaian bersifat anonim dan hanya dilihat oleh unit penjaminan mutu.",
                                        "Panduan EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                End Sub
        stack.Controls.Add(guide, 0, 2)
        stack.Controls.Add(Ui.Label("EDOM Desktop 1.0", Theme.FontSmall, Theme.Ink35, ContentAlignment.BottomLeft), 0, 3)
        card.Controls.Add(stack)
        Return card
    End Function

    Private Function BuildHeader() As Panel
        Dim header As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Surface,
            .Padding = New Padding(24, 0, 22, 0),
            .Margin = New Padding(0)
        }

        Dim grid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 300))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim pageStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0, 10, 0, 10)
        }
        pageStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        pageStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
        pageStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        _pageTitle = Ui.Label("Beranda", Theme.FontH3, Theme.Ink, ContentAlignment.BottomLeft)
        _pageSubtitle = Ui.Label("Ringkasan penilaian semester ini", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft)
        pageStack.Controls.Add(_pageTitle, 0, 0)
        pageStack.Controls.Add(_pageSubtitle, 0, 1)

        Dim profile As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        profile.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        profile.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 48))
        profile.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim nameStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0, 13, 0, 13)
        }
        nameStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        Dim user = SampleData.CurrentUser
        nameStack.Controls.Add(Ui.Label(If(user Is Nothing, "Pengguna", user.Name), Theme.FontUISemi, Theme.Ink, ContentAlignment.BottomRight), 0, 0)
        nameStack.Controls.Add(Ui.Label(If(user Is Nothing, "", user.Program), Theme.FontSmall, Theme.Ink50, ContentAlignment.TopRight), 0, 1)

        Dim avatar As New CirclePanel With {
            .Size = New Size(36, 36),
            .FillColor = Theme.Green,
            .Text = If(SampleData.CurrentUser Is Nothing, "?", SampleData.CurrentUser.Initials),
            .Font = Theme.FontCaption,
            .ForeColor = Color.White,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0)
        }

        profile.Controls.Add(nameStack, 0, 0)
        profile.Controls.Add(avatar, 1, 0)

        grid.Controls.Add(pageStack, 0, 0)
        grid.Controls.Add(profile, 1, 0)

        header.Controls.Add(grid)
        header.Controls.Add(Ui.Line(Theme.LineSoft))
        Return header
    End Function

    Private Function BuildStatus() As Control
        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 1))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(Ui.Line(Theme.Line), 0, 0)

        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(24, 0, 22, 0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        _statusText = Ui.Label("Siap", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft)
        row.Controls.Add(_statusText, 0, 0)
        row.Controls.Add(Ui.Label("Tersimpan lokal  ·  v1.0", Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleRight), 1, 0)
        root.Controls.Add(row, 0, 1)
        Return root
    End Function

    Public Sub Navigate(screen As String)
        ShowScreen(screen)
    End Sub

    Public Sub ShowScreen(screen As String)
        _current = screen

        ' Layar penilaian selalu membuka mata kuliah yang belum dinilai.
        If screen = "penilaian" Then
            Dim target = SampleData.ActiveCourse
            If target Is Nothing OrElse target.Status = "Selesai" Then
                For Each course In SampleData.Courses
                    If course.Status <> "Selesai" Then
                        SampleData.SelectCourse(course.Code)
                        EdomStore.LoadAnswers()
                        Exit For
                    End If
                Next
            End If
        End If

        For Each entry In _nav
            Dim active = entry.Key = screen
            If screen = "tinjau" OrElse screen = "terkirim" Then active = entry.Key = "penilaian"
            entry.Value.IsActive = active
        Next

        Select Case screen
            Case "penilaian"
                Dim active = SampleData.ActiveCourse
                _pageTitle.Text = "Penilaian"
                _pageSubtitle.Text = If(active Is Nothing, "Belum ada mata kuliah", active.Name & " · Kelas " & active.ClassName)
                _statusText.Text = "Draf tersimpan otomatis  ·  Skala 1–5"
            Case "tinjau"
                _pageTitle.Text = "Tinjau penilaian"
                _pageSubtitle.Text = "Periksa jawaban sebelum dikirim"
                _statusText.Text = SampleData.Questions.Count & " dari " & SampleData.Questions.Count & " butir terjawab  ·  Siap dikirim"
            Case "terkirim"
                _pageTitle.Text = "Terkirim"
                _pageSubtitle.Text = "Terima kasih atas partisipasi Anda"
                _statusText.Text = "Penilaian tersimpan  ·  Anonim"
            Case "riwayat"
                _pageTitle.Text = "Riwayat"
                _pageSubtitle.Text = "Penilaian yang telah Anda kirim"
                _statusText.Text = SampleData.History.Count & " penilaian selesai  ·  Semester ini"
            Case Else
                _pageTitle.Text = "Beranda"
                _pageSubtitle.Text = "Ringkasan penilaian semester ini"
                Dim pending = 0
                For Each course In SampleData.Courses
                    If course.Status <> "Selesai" Then pending += 1
                Next
                _statusText.Text = "Siap  ·  " & pending & " mata kuliah menunggu penilaian"
        End Select

        _content.SuspendLayout()
        Do While _content.Controls.Count > 0
            Dim old = _content.Controls(0)
            _content.Controls.RemoveAt(0)
            old.Dispose()
        Loop

        Dim view As Control
        Select Case screen
            Case "penilaian"
                view = New AssessmentScreen(AddressOf Navigate)
            Case "tinjau"
                view = New ReviewScreen(AddressOf Navigate)
            Case "terkirim"
                view = New SubmittedScreen(AddressOf Navigate)
            Case "riwayat"
                view = New HistoryScreen(AddressOf Navigate)
            Case Else
                view = New DashboardScreen(AddressOf Navigate)
        End Select
        view.Dock = DockStyle.Fill
        _content.Controls.Add(view)
        _content.ResumeLayout(True)
    End Sub
End Class
