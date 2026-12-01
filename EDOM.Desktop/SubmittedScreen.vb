Public Class SubmittedScreen
    Inherits UserControl

    Private ReadOnly _navigate As Action(Of String)

    Public Sub New(navigate As Action(Of String))
        _navigate = navigate
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)
        BuildUi()
    End Sub

    Private Sub BuildUi()
        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(BuildReceiptCard(), 0, 0)
        root.Controls.Add(BuildRightRail(), 1, 0)
        Controls.Add(root)
    End Sub

    Private Function BuildReceiptCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(0),
            .Margin = New Padding(0, 0, 14, 0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 194))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.Controls.Add(BuildSuccessBand(), 0, 0)
        stack.Controls.Add(BuildReceiptBody(), 0, 1)
        card.Controls.Add(stack)
        Return card
    End Function

    Private Function BuildSuccessBand() As Control
        Dim band As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.GreenSoft,
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .BackColor = Theme.GreenSoft,
            .Margin = New Padding(0),
            .Padding = New Padding(24, 22, 24, 18)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 58))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim badgeHost As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Theme.GreenSoft,
            .Margin = New Padding(0)
        }
        badgeHost.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        badgeHost.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 56))
        badgeHost.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        badgeHost.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Dim badge As New CirclePanel With {
            .Size = New Size(52, 52),
            .FillColor = Theme.Green,
            .Text = "✓",
            .Font = Theme.FontH2,
            .ForeColor = Color.White,
            .Anchor = AnchorStyles.None,
            .Margin = New Padding(0)
        }
        badgeHost.Controls.Add(badge, 1, 0)
        stack.Controls.Add(badgeHost, 0, 0)
        stack.Controls.Add(Ui.Label("Penilaian berhasil dikirim", Theme.FontH2, Theme.Green, ContentAlignment.MiddleCenter), 0, 1)
        stack.Controls.Add(Ui.Label("Terima kasih, " & SampleData.CurrentFirstName & ". Masukan Anda membantu meningkatkan mutu perkuliahan.", Theme.FontSmall, Theme.Ink70, ContentAlignment.TopCenter), 0, 2)
        stack.Controls.Add(Ui.Label(ReceiptNumber(), Theme.FontSmall, Theme.Ink35, ContentAlignment.TopCenter), 0, 3)
        band.Controls.Add(stack)
        Return band
    End Function

    Private Function BuildReceiptBody() As Control
        Dim body As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 11,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(24, 16, 24, 18)
        }
        body.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        body.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        body.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        body.RowStyles.Add(New RowStyle(SizeType.Absolute, 12))
        For i = 0 To 5
            body.RowStyles.Add(New RowStyle(SizeType.Absolute, 32))
        Next
        body.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        body.RowStyles.Add(New RowStyle(SizeType.Absolute, 58))

        Dim fuzzy = EdomEvaluation.Current()
        Dim course = SampleData.ActiveCourse
        Dim last = If(SampleData.History.Count > 0, SampleData.History(0), Nothing)
        Dim courseName = If(course Is Nothing, "—", course.Name)
        Dim courseMeta = If(course Is Nothing, "", course.Lecturer & " · Kelas " & course.ClassName & " · " & course.Credits & " SKS")
        Dim courseCode = If(course Is Nothing, "—", course.Code & " · Kelas " & course.ClassName & " · " & course.Credits & " SKS")
        Dim submittedAt = If(last Is Nothing, "—", last.Submitted)
        body.Controls.Add(Ui.Label(courseName, Theme.FontH3, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        body.Controls.Add(Ui.Label(courseMeta, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        body.Controls.Add(Ui.Line(Theme.LineSoft), 0, 2)
        body.Controls.Add(DetailRow("Dosen pengampu", If(course Is Nothing, "—", course.Lecturer)), 0, 3)
        body.Controls.Add(DetailRow("Kode mata kuliah", courseCode), 0, 4)
        body.Controls.Add(DetailRow("Waktu pengiriman", submittedAt), 0, 5)
        body.Controls.Add(DetailRow("Skor EDOM", fuzzy.Score.ToString("0.0") & " / 100 · " & fuzzy.Predikat), 0, 6)
        body.Controls.Add(DetailRow("Nomor penilaian", ReceiptNumber()), 0, 7)
        body.Controls.Add(DetailRow("Status", "Terkirim · anonim"), 0, 8)

        Dim note As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0, 10, 0, 10),
            .Padding = New Padding(12, 0, 12, 0)
        }
        note.Controls.Add(Ui.Label("Penilaian tidak dapat diubah setelah dikirim. Anda dapat melihatnya kembali di menu Riwayat.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
        body.Controls.Add(note, 0, 9)

        Dim actions As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        actions.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 168))
        actions.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 10))
        actions.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 136))
        actions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        actions.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim home As New PillButton With {
            .Text = "Kembali ke beranda",
            .ButtonColor = Theme.Green,
            .HoverColor = Theme.GreenDeep,
            .TextColor = Color.White,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 0, 0, 10)
        }
        AddHandler home.Click, Sub() _navigate("beranda")
        actions.Controls.Add(home, 0, 0)

        Dim history As New PillButton With {
            .Text = "Lihat riwayat",
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.Soft,
            .TextColor = Theme.Ink70,
            .BorderColor = Theme.Line,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 0, 0, 10)
        }
        AddHandler history.Click, Sub() _navigate("riwayat")
        actions.Controls.Add(history, 2, 0)
        body.Controls.Add(actions, 0, 10)

        Return body
    End Function

    Private Function DetailRow(labelText As String, valueText As String) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 136))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        row.Controls.Add(Ui.Label(labelText, Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 0, 0)
        row.Controls.Add(Ui.Label(valueText, Theme.FontUI, Theme.Ink, ContentAlignment.MiddleLeft), 1, 0)
        Return row
    End Function

    Private Function BuildRightRail() As Control
        Dim rail As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        rail.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        rail.RowStyles.Add(New RowStyle(SizeType.Absolute, 300))
        rail.RowStyles.Add(New RowStyle(SizeType.Absolute, 14))
        rail.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        rail.Controls.Add(BuildNextCard(), 0, 0)
        rail.Controls.Add(BuildSemesterCard(), 0, 2)
        Return rail
    End Function

    Private Function BuildNextCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(16, 12, 16, 14),
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 90))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 90))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 64))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        header.Controls.Add(Ui.Label("Penilaian berikutnya", Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        header.Controls.Add(Ui.Label("2 tersisa", Theme.FontSmall, Theme.Amber, ContentAlignment.MiddleRight), 1, 0)
        stack.Controls.Add(header, 0, 0)
        stack.Controls.Add(NextCourseRow("Basis Data Lanjut", "TI4210 · Ahmad Fauzi, S.Kom., M.Kom.", "Selasa 10.00"), 0, 1)
        stack.Controls.Add(NextCourseRow("Interaksi Manusia & Komputer", "TI4222 · Rina Kusuma, M.Ds.", "Rabu 13.00"), 0, 2)

        Dim hint As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0, 4, 0, 0),
            .Padding = New Padding(10, 0, 10, 0)
        }
        hint.Controls.Add(Ui.Label("Selesaikan sebelum 20 Desember 2026.", Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleLeft))
        stack.Controls.Add(hint, 0, 3)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function NextCourseRow(title As String, subtitle As String, schedule As String) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 62))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim copy As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0, 8, 0, 8)
        }
        copy.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        copy.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        copy.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        copy.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        copy.Controls.Add(Ui.Label(title, Theme.FontUISemi, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        copy.Controls.Add(Ui.Label(subtitle, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        copy.Controls.Add(Ui.Label(schedule, Theme.FontSmall, Theme.Ink35, ContentAlignment.TopLeft), 0, 2)
        row.Controls.Add(copy, 0, 0)

        Dim action As New PillButton With {
            .Text = "Nilai",
            .ButtonColor = Theme.GreenSoft,
            .HoverColor = Theme.Green,
            .TextColor = Theme.Green,
            .BorderColor = Theme.Green,
            .Width = 56,
            .Height = 30,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0)
        }
        AddHandler action.Click, Sub() _navigate("penilaian")
        row.Controls.Add(action, 1, 0)
        Return row
    End Function

    Private Function BuildSemesterCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(16, 12, 16, 12),
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 10,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 12))
        For i = 0 To 4
            stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 30))
        Next
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 62))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        header.Controls.Add(Ui.Label("Ringkasan semester", Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        Dim semesterPercent = CInt(Math.Round(SampleData.CompletedCourses() * 100.0 / Math.Max(SampleData.Courses.Count, 1)))
        header.Controls.Add(Ui.Label(semesterPercent & "%", Theme.FontSmall, Theme.Green, ContentAlignment.MiddleRight), 1, 0)
        stack.Controls.Add(header, 0, 0)

        Dim valueRow As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        valueRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 106))
        valueRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        valueRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        valueRow.Controls.Add(Ui.Label(SampleData.CompletedCourses() & " / " & SampleData.Courses.Count, Theme.FontValue, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        valueRow.Controls.Add(Ui.Label("mata kuliah" & Environment.NewLine & "selesai dinilai", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 1, 0)
        stack.Controls.Add(valueRow, 0, 1)
        Dim semesterProgress = SampleData.CompletedCourses() / Math.Max(SampleData.Courses.Count, 1)
        stack.Controls.Add(New ProgressLine With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 6, 0, 4), .Value = semesterProgress}, 0, 2)
        stack.Controls.Add(SemesterLine("Selesai", SampleData.CompletedCourses() & " mata kuliah"), 0, 3)
        stack.Controls.Add(SemesterLine("Menunggu", SampleData.PendingCourses() & " mata kuliah"), 0, 4)
        stack.Controls.Add(SemesterLine("Rata-rata", SampleData.HistoryAverage().ToString("0.0") & " dari 5.0"), 0, 5)
        Dim lastAssessed = If(SampleData.History.Count > 0, SampleData.History(0).Submitted, "—")
        stack.Controls.Add(SemesterLine("Terakhir dinilai", lastAssessed), 0, 6)
        stack.Controls.Add(SemesterLine("Target selesai", "20 Des 2026"), 0, 7)

        Dim footer As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0, 8, 0, 0),
            .Padding = New Padding(10, 0, 10, 0)
        }
        footer.Controls.Add(Ui.Label("Data diperbarui otomatis setelah penilaian dikirim.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
        stack.Controls.Add(footer, 0, 9)

        card.Controls.Add(stack)
        Return card
    End Function

    ''' Nomor tanda terima mengikuti id penilaian terakhir di database.
    Private Function ReceiptNumber() As String
        If SampleData.History.Count = 0 Then Return "—"
        Return "EDOM-" & DateTime.Now.Year & "-" & SampleData.History(0).Id.ToString("0000")
    End Function

    Private Function SemesterLine(labelText As String, valueText As String) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 108))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        row.Controls.Add(Ui.Label(labelText, Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 0, 0)
        row.Controls.Add(Ui.Label(valueText, Theme.FontSmall, Theme.Ink, ContentAlignment.MiddleRight), 1, 0)
        Return row
    End Function
End Class
