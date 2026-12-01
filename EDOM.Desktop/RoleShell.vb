''' Kerangka aplikasi untuk akun dosen dan admin: sidebar, header, konten,
''' dan pemilihan layar sesuai peran.
Public Class RoleShell
    Inherits Form

    Private ReadOnly _user As User
    Private _content As Panel
    Private _pageTitle As Label
    Private _pageSubtitle As Label
    Private _statusText As Label
    Private ReadOnly _nav As New Dictionary(Of String, NavButton)
    Private _detail As CourseResult
    Private _current As String = ""

    Public Sub New(user As User)
        _user = user
        BackColor = Theme.Canvas
        Font = Theme.FontUI
        DoubleBuffered = True
        Size = New Size(1340, 860)
        Text = "EDOM · " & RoleTitle
        BuildChrome()
    End Sub

    Private ReadOnly Property IsDosen As Boolean
        Get
            Return _user IsNot Nothing AndAlso _user.Role = "dosen"
        End Get
    End Property

    Private ReadOnly Property RoleTitle As String
        Get
            Return If(IsDosen, "Dosen", "Admin")
        End Get
    End Property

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
        ShowScreen(If(IsDosen, "hasil", "ringkasan"))
    End Sub

    Private Function BuildSidebar() As Panel
        Dim side As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }

        Dim items = NavItems()
        Dim cardRows = 132

        Dim inner As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = items.Count + 5,
            .BackColor = Theme.Surface,
            .Padding = New Padding(16, 16, 16, 14),
            .Margin = New Padding(0)
        }
        inner.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 60))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        For i = 0 To items.Count - 1
            inner.RowStyles.Add(New RowStyle(SizeType.Absolute, 46))
        Next
        inner.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        inner.RowStyles.Add(New RowStyle(SizeType.Absolute, cardRows))

        inner.Controls.Add(BuildLogo(), 0, 0)
        inner.Controls.Add(Ui.Label("MENU " & RoleTitle.ToUpperInvariant(), Theme.FontMicro, Theme.Ink35, ContentAlignment.BottomLeft), 0, 2)
        For i = 0 To items.Count - 1
            Dim item = items(i)
            inner.Controls.Add(MakeNav(item(0), item(1), item(2)), 0, i + 3)
        Next
        inner.Controls.Add(BuildAccountCard(), 0, items.Count + 4)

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

    Private Function NavItems() As List(Of String())
        If IsDosen Then
            Return New List(Of String()) From {
                New String() {"hasil", ChrW(&HE9D2), "Hasil penilaian"},
                New String() {"rincian", ChrW(&HE8FD), "Rincian kompetensi"}
            }
        End If
        Return New List(Of String()) From {
            New String() {"ringkasan", ChrW(&HE80F), "Ringkasan"},
            New String() {"kursus", ChrW(&HE736), "Mata kuliah"},
            New String() {"akun", ChrW(&HE77B), "Akun"},
            New String() {"pengaturan", ChrW(&HE713), "Pengaturan"}
        }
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
        nameStack.Controls.Add(Ui.Label("Panel " & RoleTitle, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)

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
        AddHandler button.Click, Sub() ShowScreen(key)
        _nav(key) = button
        Return button
    End Function

    Private Function BuildAccountCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 10,
            .FillColor = Theme.Soft,
            .BorderColor = Theme.Line,
            .Padding = New Padding(12, 10, 12, 10),
            .Margin = New Padding(0, 0, 0, 14)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 5,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 6))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))

        stack.Controls.Add(Ui.Label(If(_user Is Nothing, "Pengguna", _user.Name), Theme.FontUISemi, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        stack.Controls.Add(Ui.Label("Login: " & If(_user Is Nothing, "-", _user.Nim), Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        stack.Controls.Add(Ui.Label("Peran: " & RoleTitle, Theme.FontSmall, Theme.Ink35, ContentAlignment.TopLeft), 0, 2)

        Dim logout As New PillButton With {
            .Text = "Keluar",
            .Font = Theme.FontUISemi,
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.RedSoft,
            .TextColor = Theme.Ink70,
            .BorderColor = Theme.Line,
            .Dock = DockStyle.Top,
            .Height = 30,
            .Margin = New Padding(0, 2, 0, 0)
        }
        AddHandler logout.Click, AddressOf BackToLogin
        stack.Controls.Add(logout, 0, 4)
        card.Controls.Add(stack)
        Return card
    End Function

    Private Sub BackToLogin()
        Dim login As New LoginForm()
        AddHandler login.FormClosed, Sub() Close()
        login.Show()
        Close()
    End Sub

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
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 320))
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
        _pageTitle = Ui.Label("Ringkasan", Theme.FontH3, Theme.Ink, ContentAlignment.BottomLeft)
        _pageSubtitle = Ui.Label("", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft)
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
        nameStack.Controls.Add(Ui.Label(If(_user Is Nothing, "Pengguna", _user.Name), Theme.FontUISemi, Theme.Ink, ContentAlignment.BottomRight), 0, 0)
        nameStack.Controls.Add(Ui.Label(If(_user Is Nothing, "", _user.Program), Theme.FontSmall, Theme.Ink50, ContentAlignment.TopRight), 0, 1)

        Dim avatar As New CirclePanel With {
            .Size = New Size(36, 36),
            .FillColor = Theme.Green,
            .Text = If(_user Is Nothing, "?", _user.Initials),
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
        For Each entry In _nav
            Dim active = entry.Key = screen
            ' Admin membuka rincian dari ringkasan; menu aktif tetap Ringkasan.
            If screen = "rincian" AndAlso Not IsDosen Then active = entry.Key = "ringkasan"
            entry.Value.IsActive = active
        Next

        Dim view As Control
        Select Case screen
            Case "hasil"
                _pageTitle.Text = "Hasil penilaian"
                _pageSubtitle.Text = "Rekap anonim dari penilaian mahasiswa"
                Dim results = EdomStore.LoadCourseResults(_user.Nim)
                Dim masuk = 0
                For Each item In results
                    masuk += item.Responden
                Next
                _statusText.Text = results.Count & " mata kuliah diampu  ·  " & masuk & " penilaian masuk"
                view = New DosenHasilScreen(results, AddressOf OpenDetail)
            Case "rincian"
                _pageTitle.Text = "Rincian kompetensi"
                If _detail Is Nothing Then _detail = FirstResult()
                _pageSubtitle.Text = If(_detail Is Nothing, "Belum ada mata kuliah", _detail.Name & " · Kelas " & _detail.ClassName)
                _statusText.Text = "Anonim  ·  hanya data agregat"
                view = New DosenRincianScreen(_detail)
            Case "kursus"
                _pageTitle.Text = "Mata kuliah"
                _pageSubtitle.Text = "Tambah, ubah, dan tetapkan dosen pengampu"
                _statusText.Text = SampleData.Courses.Count & " mata kuliah terdaftar"
                view = New AdminKursusScreen(AddressOf RefreshScreen)
            Case "akun"
                _pageTitle.Text = "Akun"
                _pageSubtitle.Text = "Akun mahasiswa, dosen, dan admin"
                Dim accounts = EdomStore.LoadUsers()
                _statusText.Text = accounts.Count & " akun terdaftar"
                view = New AdminAkunScreen(AddressOf RefreshScreen)
            Case "pengaturan"
                _pageTitle.Text = "Pengaturan"
                _pageSubtitle.Text = "Data penilaian dan akun demo"
                _statusText.Text = "Hati-hati  ·  reset tidak dapat dibatalkan"
                view = New AdminPengaturanScreen(AddressOf RefreshScreen)
            Case Else
                _pageTitle.Text = "Ringkasan"
                _pageSubtitle.Text = "Pantau hasil penilaian seluruh mata kuliah"
                Dim all = EdomStore.LoadCourseResults()
                Dim masuk = 0
                For Each item In all
                    masuk += item.Responden
                Next
                _statusText.Text = all.Count & " mata kuliah  ·  " & masuk & " penilaian masuk"
                view = New AdminRingkasanScreen(all, AddressOf OpenDetail)
        End Select

        _content.SuspendLayout()
        Do While _content.Controls.Count > 0
            Dim old = _content.Controls(0)
            _content.Controls.RemoveAt(0)
            old.Dispose()
        Loop
        view.Dock = DockStyle.Fill
        _content.Controls.Add(view)
        _content.ResumeLayout(True)
    End Sub

    Private Sub RefreshScreen()
        ShowScreen(If(_current = "", "ringkasan", _current))
    End Sub

    Private Function FirstResult() As CourseResult
        Dim results = EdomStore.LoadCourseResults(_user.Nim)
        If results.Count = 0 Then Return Nothing
        Return results(0)
    End Function

    Private Sub OpenDetail(result As CourseResult)
        _detail = result
        ShowScreen("rincian")
    End Sub
End Class
