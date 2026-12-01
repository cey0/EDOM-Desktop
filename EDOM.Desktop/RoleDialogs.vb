''' Dialog tambah/ubah mata kuliah.
Public Class CourseEditForm
    Inherits Form

    Private _code As FormField
    Private _name As FormField
    Private _class As FormField
    Private _schedule As FormField
    Private _credits As NumericUpDown
    Private _dosen As ComboBox
    Private _error As Label
    Private _lecturers As List(Of User)
    Private _original As Course

    Public Sub New(course As Course)
        _original = course
        _lecturers = EdomStore.LoadLecturers()

        Text = If(course Is Nothing, "Tambah mata kuliah", "Ubah mata kuliah")
        BackColor = Theme.Surface
        Font = Theme.FontUI
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterParent
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        ClientSize = New Size(460, 496)
        BuildUi()

        If course IsNot Nothing Then
            _code.InputBox.Text = course.Code
            _name.InputBox.Text = course.Name
            _class.InputBox.Text = course.ClassName
            _schedule.InputBox.Text = course.Schedule
            _credits.Value = Math.Clamp(course.Credits, 1, 6)
            For i = 0 To _dosen.Items.Count - 1
                If CType(_dosen.Items(i), LecturerItem).Nim = course.DosenNim Then _dosen.SelectedIndex = i
            Next
        End If
    End Sub

    Private Class LecturerItem
        Public Property Nim As String
        Public Property Label As String
        Public Overrides Function ToString() As String
            Return Label
        End Function
    End Class

    Private Sub BuildUi()
        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 10,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(22, 16, 22, 16)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        For i = 0 To 3
            stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        Next
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        stack.Controls.Add(Ui.Label(Text, Theme.FontH2, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)

        _code = New FormField("Kode mata kuliah") With {.Dock = DockStyle.Fill}
        _code.InputBox.PlaceholderText = "Contoh: TI4201"
        stack.Controls.Add(_code, 0, 1)

        _name = New FormField("Nama mata kuliah") With {.Dock = DockStyle.Fill}
        _name.InputBox.PlaceholderText = "Contoh: Pemrograman Web"
        stack.Controls.Add(_name, 0, 2)

        _class = New FormField("Kelas") With {.Dock = DockStyle.Fill}
        _class.InputBox.PlaceholderText = "Contoh: A"
        stack.Controls.Add(_class, 0, 3)

        _schedule = New FormField("Jadwal") With {.Dock = DockStyle.Fill}
        _schedule.InputBox.PlaceholderText = "Contoh: Senin 08.00"
        stack.Controls.Add(_schedule, 0, 4)

        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 96))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim creditStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        creditStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        creditStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        creditStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        creditStack.Controls.Add(Ui.Label("SKS", Theme.FontSmall, Theme.Ink70, ContentAlignment.BottomLeft), 0, 0)
        _credits = New NumericUpDown With {
            .Minimum = 1,
            .Maximum = 6,
            .Value = 3,
            .Font = Theme.FontUI,
            .BorderStyle = BorderStyle.FixedSingle,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 8, 4)
        }
        creditStack.Controls.Add(_credits, 0, 1)

        Dim dosenStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        dosenStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        dosenStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        dosenStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        dosenStack.Controls.Add(Ui.Label("Dosen pengampu", Theme.FontSmall, Theme.Ink70, ContentAlignment.BottomLeft), 0, 0)
        _dosen = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = Theme.FontUI,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 0, 4)
        }
        _dosen.Items.Add(New LecturerItem With {.Nim = "", .Label = "— belum ditetapkan —"})
        For Each lecturer In _lecturers
            _dosen.Items.Add(New LecturerItem With {.Nim = lecturer.Nim, .Label = lecturer.Name})
        Next
        _dosen.SelectedIndex = 0
        dosenStack.Controls.Add(_dosen, 0, 1)

        row.Controls.Add(creditStack, 0, 0)
        row.Controls.Add(dosenStack, 1, 0)
        stack.Controls.Add(row, 0, 5)

        _error = Ui.Label("", Theme.FontSmall, Theme.Red, ContentAlignment.MiddleLeft)
        stack.Controls.Add(_error, 0, 6)

        Dim buttons As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        buttons.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        buttons.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 92))
        buttons.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110))
        buttons.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim cancel As New PillButton With {
            .Text = "Batal",
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.Soft,
            .TextColor = Theme.Ink70,
            .BorderColor = Theme.Line,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 8, 4)
        }
        AddHandler cancel.Click, Sub()
                                     DialogResult = DialogResult.Cancel
                                     Close()
                                 End Sub

        Dim save As New PillButton With {
            .Text = "Simpan",
            .ButtonColor = Theme.Green,
            .HoverColor = Theme.GreenDeep,
            .TextColor = Color.White,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 0, 4)
        }
        AddHandler save.Click, Sub()
                                   If _code.InputBox.Text.Trim().Length = 0 Then
                                       _error.Text = "Kode mata kuliah wajib diisi."
                                       Return
                                   End If
                                   If _name.InputBox.Text.Trim().Length = 0 Then
                                       _error.Text = "Nama mata kuliah wajib diisi."
                                       Return
                                   End If
                                   DialogResult = DialogResult.OK
                                   Close()
                               End Sub
        AcceptButton = save

        buttons.Controls.Add(New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface}, 0, 0)
        buttons.Controls.Add(cancel, 1, 0)
        buttons.Controls.Add(save, 2, 0)
        stack.Controls.Add(buttons, 0, 8)

        Controls.Add(stack)
    End Sub

    Public ReadOnly Property Result As Course
        Get
            Dim item = TryCast(_dosen.SelectedItem, LecturerItem)
            Return New Course With {
                .Code = _code.InputBox.Text.Trim().ToUpperInvariant(),
                .Name = _name.InputBox.Text.Trim(),
                .ClassName = _class.InputBox.Text.Trim().ToUpperInvariant(),
                .Schedule = _schedule.InputBox.Text.Trim(),
                .Credits = CInt(_credits.Value),
                .DosenNim = If(item Is Nothing, "", item.Nim)
            }
        End Get
    End Property
End Class

''' Dialog tambah/ubah akun pengguna.
Public Class AccountEditForm
    Inherits Form

    Private _nim As FormField
    Private _name As FormField
    Private _program As FormField
    Private _password As FormField
    Private _role As ComboBox
    Private _error As Label
    Private _existing As Boolean

    Public Sub New(user As User)
        _existing = user IsNot Nothing
        Text = If(_existing, "Ubah akun", "Tambah akun")
        BackColor = Theme.Surface
        Font = Theme.FontUI
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterParent
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        ClientSize = New Size(460, 470)
        BuildUi()

        If user IsNot Nothing Then
            _nim.InputBox.Text = user.Nim
            _name.InputBox.Text = user.Name
            _program.InputBox.Text = user.Program
            Select Case user.Role
                Case "dosen"
                    _role.SelectedIndex = 1
                Case "admin"
                    _role.SelectedIndex = 2
                Case Else
                    _role.SelectedIndex = 0
            End Select
        End If
    End Sub

    Private Sub BuildUi()
        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 9,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(22, 16, 22, 16)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 58))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        stack.Controls.Add(Ui.Label(Text, Theme.FontH2, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)

        _nim = New FormField("NIM / NIDN / ID admin") With {.Dock = DockStyle.Fill}
        _nim.InputBox.PlaceholderText = "Contoh: 2311082001"
        _nim.InputBox.ReadOnly = _existing
        stack.Controls.Add(_nim, 0, 1)

        _name = New FormField("Nama lengkap") With {.Dock = DockStyle.Fill}
        _name.InputBox.PlaceholderText = "Contoh: Nadra Arifin"
        stack.Controls.Add(_name, 0, 2)

        _program = New FormField("Keterangan") With {.Dock = DockStyle.Fill}
        _program.InputBox.PlaceholderText = "Contoh: Mahasiswa · TI 2023"
        stack.Controls.Add(_program, 0, 3)

        Dim roleStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        roleStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        roleStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        roleStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        roleStack.Controls.Add(Ui.Label("Peran", Theme.FontSmall, Theme.Ink70, ContentAlignment.BottomLeft), 0, 0)
        _role = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = Theme.FontUI,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 0, 4)
        }
        _role.Items.AddRange(New Object() {"mahasiswa", "dosen", "admin"})
        _role.SelectedIndex = 0
        roleStack.Controls.Add(_role, 0, 1)
        stack.Controls.Add(roleStack, 0, 4)

        _password = New FormField("Kata sandi", True) With {.Dock = DockStyle.Fill}
        _password.InputBox.PlaceholderText = If(_existing, "Kosongkan bila tidak diubah", "Minimal 6 karakter")
        stack.Controls.Add(_password, 0, 5)

        _error = Ui.Label("", Theme.FontSmall, Theme.Red, ContentAlignment.MiddleLeft)
        stack.Controls.Add(_error, 0, 6)

        Dim buttons As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        buttons.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        buttons.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 92))
        buttons.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110))
        buttons.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim cancel As New PillButton With {
            .Text = "Batal",
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.Soft,
            .TextColor = Theme.Ink70,
            .BorderColor = Theme.Line,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 8, 4)
        }
        AddHandler cancel.Click, Sub()
                                     DialogResult = DialogResult.Cancel
                                     Close()
                                 End Sub

        Dim save As New PillButton With {
            .Text = "Simpan",
            .ButtonColor = Theme.Green,
            .HoverColor = Theme.GreenDeep,
            .TextColor = Color.White,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 0, 4)
        }
        AddHandler save.Click, Sub()
                                   If _nim.InputBox.Text.Trim().Length = 0 Then
                                       _error.Text = "ID akun wajib diisi."
                                       Return
                                   End If
                                   If _name.InputBox.Text.Trim().Length = 0 Then
                                       _error.Text = "Nama wajib diisi."
                                       Return
                                   End If
                                   If Not _existing AndAlso _password.InputBox.Text.Length < 6 Then
                                       _error.Text = "Kata sandi minimal 6 karakter."
                                       Return
                                   End If
                                   DialogResult = DialogResult.OK
                                   Close()
                               End Sub
        AcceptButton = save

        buttons.Controls.Add(New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface}, 0, 0)
        buttons.Controls.Add(cancel, 1, 0)
        buttons.Controls.Add(save, 2, 0)
        stack.Controls.Add(buttons, 0, 7)

        Controls.Add(stack)
    End Sub

    Public ReadOnly Property Nim As String
        Get
            Return _nim.InputBox.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property Nama As String
        Get
            Return _name.InputBox.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property Program As String
        Get
            Return _program.InputBox.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property Role As String
        Get
            Return Convert.ToString(_role.SelectedItem)
        End Get
    End Property

    Public ReadOnly Property Password As String
        Get
            Return _password.InputBox.Text
        End Get
    End Property
End Class
