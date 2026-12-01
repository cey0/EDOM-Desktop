Public Partial Class LoginForm
    Inherits Form

    Private _nim As FormField
    Private _password As FormField
    Private _error As Label

    Public Sub New()
        InitializeComponent()
        BackColor = Theme.Surface
        Font = Theme.FontUI
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = True
        ClientSize = New Size(1000, 620)
        BuildUi()
        AddHandler Shown, Sub() _nim.InputBox.Focus()
    End Sub

    Private Sub BuildUi()
        SuspendLayout()
        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 54))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(BuildBrandPanel(), 0, 0)
        root.Controls.Add(BuildFormPanel(), 1, 0)
        Controls.Add(root)
        ResumeLayout(True)
    End Sub

    Private Function BuildBrandPanel() As Control
        Dim panel As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Green,
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 11,
            .BackColor = Theme.Green,
            .Margin = New Padding(0),
            .Padding = New Padding(42, 38, 42, 30)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 96))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 96))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))

        stack.Controls.Add(BuildBrandLogo(), 0, 0)
        stack.Controls.Add(Ui.Label("PORTAL MAHASISWA", Theme.FontMicro, Theme.WithAlpha(Color.White, 180), ContentAlignment.BottomLeft), 0, 2)
        Dim headline = Ui.Label("Suara Anda membentuk kualitas perkuliahan.", New Font("Segoe UI", 21.0F, FontStyle.Bold, GraphicsUnit.Point), Color.White, ContentAlignment.TopLeft)
        headline.Padding = New Padding(0, 6, 0, 0)
        stack.Controls.Add(headline, 0, 3)
        stack.Controls.Add(Ui.Label("Nilai dosen secara jujur dan anonim. Setiap masukan membantu program studi menghadirkan kelas yang lebih baik.", Theme.FontUI, Theme.WithAlpha(Color.White, 215), ContentAlignment.TopLeft), 0, 4)

        Dim stat As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Blend(Theme.Green, Color.White, 0.10),
            .BorderColor = Color.Empty,
            .Padding = New Padding(16, 12, 16, 12),
            .Margin = New Padding(0)
        }
        Dim statGrid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = stat.FillColor,
            .Margin = New Padding(0)
        }
        statGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120))
        statGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        statGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Dim number = Ui.Label("12.480", Theme.FontValue, Color.White, ContentAlignment.MiddleLeft)
        statGrid.Controls.Add(number, 0, 0)
        statGrid.Controls.Add(Ui.Label("penilaian telah dikirim mahasiswa pada semester ini", Theme.FontSmall, Theme.WithAlpha(Color.White, 210), ContentAlignment.MiddleLeft), 1, 0)
        stat.Controls.Add(statGrid)
        stack.Controls.Add(stat, 0, 6)

        Dim features As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Green,
            .Margin = New Padding(0)
        }
        features.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        For i = 0 To 2
            features.RowStyles.Add(New RowStyle(SizeType.Absolute, 32))
        Next
        features.Controls.Add(FeatureRow("Anonim dan terlindungi"), 0, 0)
        features.Controls.Add(FeatureRow("Hanya butuh sekitar 3 menit"), 0, 1)
        features.Controls.Add(FeatureRow("Langsung membantu perbaikan kelas"), 0, 2)
        stack.Controls.Add(features, 0, 8)

        stack.Controls.Add(Ui.Label("Universitas Nusantara · EDOM 2026", Theme.FontSmall, Theme.WithAlpha(Color.White, 150), ContentAlignment.MiddleLeft), 0, 10)

        panel.Controls.Add(stack)
        Return panel
    End Function

    Private Function BuildBrandLogo() As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Green,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 42))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim mark As New RoundedPanel With {
            .Size = New Size(34, 34),
            .CornerRadius = 9,
            .FillColor = Color.White,
            .BorderColor = Color.Empty,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0)
        }
        mark.Controls.Add(Ui.Label("E", Theme.FontH2, Theme.Green, ContentAlignment.MiddleCenter))

        Dim nameStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Green,
            .Margin = New Padding(0)
        }
        nameStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        nameStack.Controls.Add(Ui.Label("EDOM", Theme.FontH2, Color.White, ContentAlignment.BottomLeft), 0, 0)
        nameStack.Controls.Add(Ui.Label("Evaluasi Dosen oleh Mahasiswa", Theme.FontSmall, Theme.WithAlpha(Color.White, 190), ContentAlignment.TopLeft), 0, 1)

        row.Controls.Add(mark, 0, 0)
        row.Controls.Add(nameStack, 1, 0)
        Return row
    End Function

    Private Function FeatureRow(text As String) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Green,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 24))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        row.Controls.Add(Ui.Label("✓", Theme.FontSmall, Color.White, ContentAlignment.MiddleLeft), 0, 0)
        row.Controls.Add(Ui.Label(text, Theme.FontSmall, Theme.WithAlpha(Color.White, 220), ContentAlignment.MiddleLeft), 1, 0)
        Return row
    End Function

    Private Function BuildFormPanel() As Control
        Dim panel As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 16,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(46, 34, 46, 26)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 12))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 8))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 10))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 30))

        stack.Controls.Add(Ui.Label("MASUK AKUN", Theme.FontMicro, Theme.Green, ContentAlignment.BottomLeft), 0, 0)
        stack.Controls.Add(Ui.Label("Masuk ke EDOM", Theme.FontTitle, Theme.Ink, ContentAlignment.MiddleLeft), 0, 1)
        stack.Controls.Add(Ui.Label("Gunakan akun akademik Anda untuk melanjutkan.", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 2)

        _nim = New FormField("NIM / NIDN / ID admin") With {.Dock = DockStyle.Fill}
        _nim.InputBox.PlaceholderText = "Contoh: " & EdomStore.DefaultNim
        stack.Controls.Add(_nim, 0, 4)

        _password = New FormField("Kata sandi", True) With {.Dock = DockStyle.Fill}
        _password.InputBox.PlaceholderText = "Masukkan kata sandi"
        AddHandler _password.InputBox.KeyDown, Sub(sender As Object, e As KeyEventArgs)
                                                  If e.KeyCode = Keys.Enter Then
                                                      e.SuppressKeyPress = True
                                                      TryLogin()
                                                  End If
                                              End Sub
        stack.Controls.Add(_password, 0, 6)

        _error = Ui.Label("", Theme.FontSmall, Theme.Red, ContentAlignment.MiddleLeft)
        stack.Controls.Add(_error, 0, 7)

        Dim options As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        options.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        options.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130))
        options.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Dim remember As New CheckBox With {
            .Text = "Ingat saya",
            .Font = Theme.FontSmall,
            .ForeColor = Theme.Ink70,
            .BackColor = Theme.Surface,
            .AutoSize = False,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0),
            .TextAlign = ContentAlignment.MiddleLeft
        }
        options.Controls.Add(remember, 0, 0)
        Dim forgot = Ui.Link("Lupa kata sandi?")
        forgot.Anchor = AnchorStyles.Right
        AddHandler forgot.LinkClicked, Sub()
                                           MessageBox.Show(Me, "Hubungi helpdesk akademik di helpdesk@nusantara.ac.id atau 021-555-0123 untuk mengatur ulang kata sandi.", "Lupa kata sandi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                       End Sub
        options.Controls.Add(forgot, 1, 0)
        stack.Controls.Add(options, 0, 8)

        Dim signIn As New PillButton With {
            .Text = "Masuk",
            .ButtonColor = Theme.Green,
            .HoverColor = Theme.GreenDeep,
            .TextColor = Color.White,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0)
        }
        AddHandler signIn.Click, Sub() TryLogin()
        AcceptButton = signIn
        stack.Controls.Add(signIn, 0, 10)

        Dim secure As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 8,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Padding = New Padding(12, 0, 12, 0),
            .Margin = New Padding(0)
        }
        secure.Controls.Add(Ui.Label("Akses aman melalui akun kampus. Jangan bagikan kata sandi Anda.", Theme.FontSmall, Theme.Green, ContentAlignment.MiddleLeft))
        stack.Controls.Add(secure, 0, 12)

        Dim help As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 10,
            .FillColor = Theme.Soft,
            .BorderColor = Theme.Line,
            .Padding = New Padding(14, 10, 14, 10),
            .Margin = New Padding(0)
        }
        Dim helpStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0)
        }
        helpStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        helpStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        helpStack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        helpStack.Controls.Add(Ui.Label("Belum punya akses?", Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        helpStack.Controls.Add(Ui.Label("Demo: mahasiswa " & EdomStore.DefaultNim & ", dosen " & EdomStore.DefaultDosenUser & ", admin " & EdomStore.DefaultAdminUser & " · sandi " & EdomStore.DefaultPassword & ".", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        help.Controls.Add(helpStack)
        stack.Controls.Add(help, 0, 14)

        stack.Controls.Add(Ui.Label("© 2026 EDOM · Universitas Nusantara", Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleLeft), 0, 15)

        panel.Controls.Add(stack)
        Return panel
    End Function

    Private Sub TryLogin()
        _error.Text = ""
        If _nim.InputBox.Text.Trim().Length = 0 Then
            _error.Text = "NIM wajib diisi."
            _nim.InputBox.Focus()
            Return
        End If
        If _password.InputBox.Text.Length = 0 Then
            _error.Text = "Kata sandi wajib diisi."
            _password.InputBox.Focus()
            Return
        End If

        Dim user = EdomStore.Authenticate(_nim.InputBox.Text, _password.InputBox.Text)
        If user Is Nothing Then
            _error.Text = "NIM atau kata sandi salah."
            _password.InputBox.Clear()
            _password.InputBox.Focus()
            Return
        End If

        SampleData.CurrentUser = user
        Dim nextForm As Form
        If user.IsMahasiswa Then
            nextForm = New MainForm()
        Else
            nextForm = New RoleShell(user)
        End If
        AddHandler nextForm.FormClosed, Sub() Close()
        nextForm.Show()
        Hide()
    End Sub
End Class
