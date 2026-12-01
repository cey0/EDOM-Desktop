''' Layar admin: ringkasan seluruh mata kuliah.
Public Class AdminRingkasanScreen
    Inherits UserControl

    Public Sub New(results As List(Of CourseResult), onDetail As Action(Of CourseResult))
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)

        Dim responden = 0
        For Each item In results
            responden += item.Responden
        Next

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 92))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim stats As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        For i = 0 To 3
            stats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
        Next
        stats.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Dim cards = {
            New StatCard("Mata kuliah", results.Count.ToString(), "terdaftar"),
            New StatCard("Dosen", EdomStore.LoadLecturers().Count.ToString(), "akun pengampu"),
            New StatCard("Akun", EdomStore.LoadUsers().Count.ToString(), "semua peran"),
            New StatCard("Penilaian", responden.ToString(), "penilaian masuk")
        }
        For i = 0 To 3
            cards(i).Dock = DockStyle.Fill
            cards(i).Margin = New Padding(0, 0, If(i = 3, 0, 12), 0)
            stats.Controls.Add(cards(i), i, 0)
        Next

        root.Controls.Add(stats, 0, 0)
        root.Controls.Add(AdminListCard("Rekap semua mata kuliah", "Klik rincian untuk melihat kompetensi", ResultRows(results, onDetail)), 0, 2)
        Controls.Add(root)
    End Sub

    Private Function ResultRows(results As List(Of CourseResult), onDetail As Action(Of CourseResult)) As List(Of Control)
        Dim rows As New List(Of Control)
        For Each item In results
            Dim row As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 6,
                .RowCount = 1,
                .BackColor = Theme.Surface,
                .Margin = New Padding(0),
                .Padding = New Padding(16, 0, 16, 0)
            }
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150))
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 70))
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100))
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110))
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 96))
            row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim nameStack As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 2,
                .BackColor = Theme.Surface,
                .Margin = New Padding(0)
            }
            nameStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
            nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
            nameStack.Controls.Add(Ui.Label(item.Name, Theme.FontUISemi, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
            nameStack.Controls.Add(Ui.Label(item.Code, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
            row.Controls.Add(nameStack, 0, 0)

            row.Controls.Add(Ui.Label(If(item.Lecturer = "", "Belum ditetapkan", item.Lecturer), Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 1, 0)
            row.Controls.Add(Ui.Label("Kelas " & item.ClassName, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 2, 0)
            row.Controls.Add(Ui.Label(item.Responden & " masuk", Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 3, 0)
            row.Controls.Add(Ui.Label(If(item.Responden = 0, "-", item.Score.ToString("0.0") & " · " & item.Predikat), Theme.FontSmall, Theme.Ink, ContentAlignment.MiddleLeft), 4, 0)

            Dim detail As New PillButton With {
                .Text = "Rincian",
                .ButtonColor = Theme.GreenSoft,
                .HoverColor = Theme.Green,
                .TextColor = Theme.Green,
                .BorderColor = Theme.Green,
                .Width = 84,
                .Height = 28,
                .Anchor = AnchorStyles.Right,
                .Margin = New Padding(0)
            }
            AddHandler detail.Click, Sub() onDetail(item)
            row.Controls.Add(detail, 5, 0)
            rows.Add(row)
        Next
        If rows.Count = 0 Then rows.Add(EmptyRow("Belum ada mata kuliah."))
        Return rows
    End Function

    Friend Shared Function EmptyRow(text As String) As Control
        Dim panel As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        panel.Controls.Add(Ui.Label(text, Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
        Return panel
    End Function

    Friend Shared Function AdminListCard(title As String, subtitle As String, rows As List(Of Control)) As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }

        Dim scroll As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Surface,
            .AutoScroll = True,
            .Margin = New Padding(0)
        }

        Dim table As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .ColumnCount = 1,
            .RowCount = rows.Count + 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        table.RowStyles.Add(New RowStyle(SizeType.Absolute, 50))
        For i = 0 To rows.Count - 1
            table.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        Next
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 280))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        header.Controls.Add(Ui.Label(title, Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        header.Controls.Add(Ui.Label(subtitle, Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleRight), 1, 0)
        table.Controls.Add(header, 0, 0)

        For i = 0 To rows.Count - 1
            table.Controls.Add(rows(i), 0, i + 1)
        Next

        scroll.Controls.Add(table)
        card.Controls.Add(scroll)
        Return card
    End Function
End Class

''' Layar admin: kelola mata kuliah dan dosen pengampu.
Public Class AdminKursusScreen
    Inherits UserControl

    Public Sub New(onChanged As Action)
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 12))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim toolbar As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190))
        toolbar.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        toolbar.Controls.Add(Ui.Label("Daftar mata kuliah yang dibuka untuk penilaian", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 0, 0)

        Dim add As New PillButton With {
            .Text = "Tambah mata kuliah",
            .ButtonColor = Theme.Green,
            .HoverColor = Theme.GreenDeep,
            .TextColor = Color.White,
            .Width = 178,
            .Height = 34,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0, 5, 0, 5)
        }
        AddHandler add.Click, Sub()
                                  Using dialog As New CourseEditForm(Nothing)
                                      If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                                      Dim message = EdomStore.SaveCourse(dialog.Result, "")
                                      If message <> "" Then
                                          MessageBox.Show(Me, message, "Mata kuliah", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                          Return
                                      End If
                                      onChanged()
                                  End Using
                              End Sub
        toolbar.Controls.Add(add, 1, 0)

        Dim rows As New List(Of Control)
        For Each course In SampleData.Courses
            rows.Add(CourseRow(course, onChanged))
        Next
        If rows.Count = 0 Then rows.Add(AdminRingkasanScreen.EmptyRow("Belum ada mata kuliah. Tambahkan satu."))

        root.Controls.Add(toolbar, 0, 0)
        root.Controls.Add(AdminRingkasanScreen.AdminListCard("Mata kuliah", SampleData.Courses.Count & " terdaftar", rows), 0, 2)
        Controls.Add(root)
    End Sub

    Private Function CourseRow(course As Course, onChanged As Action) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 6,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 84))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 84))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 136))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        row.Controls.Add(Ui.Label(course.Code, Theme.FontUISemi, Theme.Green, ContentAlignment.MiddleLeft), 0, 0)

        Dim nameStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        nameStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        nameStack.Controls.Add(Ui.Label(course.Name, Theme.FontUI, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        nameStack.Controls.Add(Ui.Label(course.Schedule & " · " & course.Credits & " SKS", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        row.Controls.Add(nameStack, 1, 0)

        Dim lecturer = If(course.Lecturer = "", "Belum ditetapkan", course.Lecturer)
        row.Controls.Add(Ui.Label(lecturer, Theme.FontSmall, If(course.Lecturer = "", Theme.Ink35, Theme.Ink70), ContentAlignment.MiddleLeft), 2, 0)
        row.Controls.Add(Ui.Label("Kelas " & course.ClassName, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 3, 0)
        row.Controls.Add(Ui.Label(course.Status, Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 4, 0)

        Dim actions As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        actions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        actions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        actions.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim edit As New PillButton With {
            .Text = "Ubah",
            .Font = Theme.FontSmall,
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.GreenSoft,
            .TextColor = Theme.Ink70,
            .BorderColor = Theme.Line,
            .Width = 62,
            .Height = 26,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0, 0, 4, 0)
        }
        AddHandler edit.Click, Sub()
                                   Using dialog As New CourseEditForm(course)
                                       If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                                       Dim message = EdomStore.SaveCourse(dialog.Result, course.Code)
                                       If message <> "" Then
                                           MessageBox.Show(Me, message, "Mata kuliah", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                           Return
                                       End If
                                       onChanged()
                                   End Using
                               End Sub

        Dim remove As New PillButton With {
            .Text = "Hapus",
            .Font = Theme.FontSmall,
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.RedSoft,
            .TextColor = Theme.Red,
            .BorderColor = Theme.Line,
            .Width = 62,
            .Height = 26,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(4, 0, 0, 0)
        }
        AddHandler remove.Click, Sub()
                                     Dim answer = MessageBox.Show(Me,
                                         "Hapus " & course.Name & " (" & course.Code & ")?" & Environment.NewLine &
                                         "Draf jawaban mata kuliah ini ikut terhapus. Riwayat penilaian tetap disimpan.",
                                         "Hapus mata kuliah", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                                     If answer <> DialogResult.Yes Then Return
                                     EdomStore.DeleteCourse(course.Code)
                                     onChanged()
                                 End Sub

        actions.Controls.Add(edit, 0, 0)
        actions.Controls.Add(remove, 1, 0)
        row.Controls.Add(actions, 5, 0)
        Return row
    End Function
End Class

''' Layar admin: kelola akun mahasiswa, dosen, dan admin.
Public Class AdminAkunScreen
    Inherits UserControl

    Public Sub New(onChanged As Action)
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 12))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim toolbar As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150))
        toolbar.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        toolbar.Controls.Add(Ui.Label("Kata sandi baru minimal 6 karakter", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 0, 0)

        Dim add As New PillButton With {
            .Text = "Tambah akun",
            .ButtonColor = Theme.Green,
            .HoverColor = Theme.GreenDeep,
            .TextColor = Color.White,
            .Width = 140,
            .Height = 34,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0, 5, 0, 5)
        }
        AddHandler add.Click, Sub()
                                  Using dialog As New AccountEditForm(Nothing)
                                      If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                                      Dim message = EdomStore.SaveUser(dialog.Nim, dialog.Nama, dialog.Program, dialog.Role, dialog.Password)
                                      If message <> "" Then
                                          MessageBox.Show(Me, message, "Akun", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                          Return
                                      End If
                                      onChanged()
                                  End Using
                              End Sub
        toolbar.Controls.Add(add, 1, 0)

        Dim accounts = EdomStore.LoadUsers()
        Dim rows As New List(Of Control)
        For Each account In accounts
            rows.Add(AccountRow(account, onChanged))
        Next
        If rows.Count = 0 Then rows.Add(AdminRingkasanScreen.EmptyRow("Belum ada akun."))

        root.Controls.Add(toolbar, 0, 0)
        root.Controls.Add(AdminRingkasanScreen.AdminListCard("Akun pengguna", accounts.Count & " akun", rows), 0, 2)
        Controls.Add(root)
    End Sub

    Private Function AccountRow(account As User, onChanged As Action) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 72))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 72))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        row.Controls.Add(Ui.Label(account.Nim, Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)

        Dim nameStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        nameStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        nameStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        nameStack.Controls.Add(Ui.Label(account.Name, Theme.FontUI, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        nameStack.Controls.Add(Ui.Label(account.Program, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        row.Controls.Add(nameStack, 1, 0)
        row.Controls.Add(RoleChip(account.Role), 2, 0)

        Dim edit As New PillButton With {
            .Text = "Ubah",
            .Font = Theme.FontSmall,
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.GreenSoft,
            .TextColor = Theme.Ink70,
            .BorderColor = Theme.Line,
            .Width = 62,
            .Height = 26,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0, 0, 4, 0)
        }
        AddHandler edit.Click, Sub()
                                   Using dialog As New AccountEditForm(account)
                                       If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                                       Dim message = EdomStore.SaveUser(dialog.Nim, dialog.Nama, dialog.Program, dialog.Role, dialog.Password)
                                       If message <> "" Then
                                           MessageBox.Show(Me, message, "Akun", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                           Return
                                       End If
                                       onChanged()
                                   End Using
                               End Sub
        row.Controls.Add(edit, 3, 0)

        Dim remove As New PillButton With {
            .Text = "Hapus",
            .Font = Theme.FontSmall,
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.RedSoft,
            .TextColor = Theme.Red,
            .BorderColor = Theme.Line,
            .Width = 62,
            .Height = 26,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(4, 0, 0, 0)
        }
        AddHandler remove.Click, Sub()
                                     Dim answer = MessageBox.Show(Me, "Hapus akun " & account.Name & " (" & account.Nim & ")?",
                                         "Hapus akun", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                                     If answer <> DialogResult.Yes Then Return
                                     EdomStore.DeleteUser(account.Nim)
                                     onChanged()
                                 End Sub
        row.Controls.Add(remove, 4, 0)
        Return row
    End Function

    Private Function RoleChip(role As String) As Control
        Dim text = If(role = "admin", "Admin", If(role = "dosen", "Dosen", "Mahasiswa"))
        Dim chip As New RoundedPanel With {
            .Width = 82,
            .Height = 24,
            .CornerRadius = 12,
            .FillColor = If(role = "admin", Theme.AmberSoft, If(role = "dosen", Theme.GreenSoft, Theme.Soft)),
            .BorderColor = Color.Empty,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0)
        }
        chip.Controls.Add(Ui.Label(text, Theme.FontSmall, If(role = "admin", Theme.Amber, If(role = "dosen", Theme.Green, Theme.Ink70)), ContentAlignment.MiddleCenter))
        Return chip
    End Function
End Class

''' Layar admin: reset data penilaian dan informasi akun demo.
Public Class AdminPengaturanScreen
    Inherits UserControl

    Public Sub New(onChanged As Action)
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 52))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(ResetCard(onChanged), 0, 0)
        root.Controls.Add(DemoCard(), 1, 0)
        Controls.Add(root)
    End Sub

    Private Function ResetCard(onChanged As Action) As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(18, 14, 18, 14),
            .Margin = New Padding(0, 0, 12, 0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 5,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        stack.Controls.Add(Ui.Label("Data penilaian", Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        stack.Controls.Add(Ui.Label("Menghapus semua riwayat penilaian dan draf jawaban, lalu mengembalikan seluruh mata kuliah ke status Belum dinilai. Akun dan mata kuliah tetap ada.", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)

        Dim reset As New PillButton With {
            .Text = "Reset data penilaian",
            .ButtonColor = Theme.RedSoft,
            .HoverColor = Theme.Red,
            .TextColor = Theme.Red,
            .BorderColor = Theme.Line,
            .Height = 36,
            .Width = 210,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0, 4, 0, 4)
        }
        AddHandler reset.Click, Sub()
                                    Dim answer = MessageBox.Show(Me,
                                        "Semua riwayat penilaian dan draf jawaban akan dihapus." & Environment.NewLine &
                                        "Akun, mata kuliah, dan butir pertanyaan tidak diubah. Lanjutkan?",
                                        "Reset data penilaian", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                                    If answer <> DialogResult.Yes Then Return
                                    EdomStore.ResetAssessmentData()
                                    onChanged()
                                End Sub
        stack.Controls.Add(reset, 0, 2)

        Dim note As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0, 6, 0, 0),
            .Padding = New Padding(12, 0, 12, 0)
        }
        note.Controls.Add(Ui.Label("Tindakan ini tidak dapat dibatalkan. Gunakan setelah periode penilaian selesai.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
        stack.Controls.Add(note, 0, 3)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function DemoCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(18, 14, 18, 14),
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 6,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        stack.Controls.Add(Ui.Label("Akun demo", Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        stack.Controls.Add(Ui.Label("Mahasiswa · " & EdomStore.DefaultNim & " · " & EdomStore.DefaultPassword, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 0, 1)
        stack.Controls.Add(Ui.Label("Dosen · " & EdomStore.DefaultDosenUser & " · " & EdomStore.DefaultPassword, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 0, 2)
        stack.Controls.Add(Ui.Label("Dosen · " & EdomStore.DefaultDosenTwoUser & " · " & EdomStore.DefaultPassword, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 0, 3)
        stack.Controls.Add(Ui.Label("Admin · " & EdomStore.DefaultAdminUser & " · " & EdomStore.DefaultPassword, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 0, 4)

        card.Controls.Add(stack)
        Return card
    End Function
End Class
