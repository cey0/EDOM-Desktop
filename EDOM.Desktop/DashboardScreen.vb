Public Class DashboardScreen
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
            .ColumnCount = 1,
            .RowCount = 7,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 78))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 14))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 92))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 300))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        root.Controls.Add(BuildHero(), 0, 0)
        root.Controls.Add(BuildStats(), 0, 2)
        root.Controls.Add(BuildCoursesCard(), 0, 4)
        root.Controls.Add(BuildBottomRow(), 0, 6)
        Controls.Add(root)
    End Sub

    Private Function BuildHero() As Control
        Dim hero As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Green,
            .BorderColor = Color.Empty,
            .Padding = New Padding(18, 12, 14, 12),
            .Margin = New Padding(0)
        }

        Dim grid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Green,
            .Margin = New Padding(0)
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 166))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim copy As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Green,
            .Margin = New Padding(0)
        }
        copy.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        copy.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        copy.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
        copy.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        copy.Controls.Add(Ui.Label("PENILAIAN SEMESTER", Theme.FontMicro, Theme.WithAlpha(Color.White, 190), ContentAlignment.BottomLeft), 0, 0)
        copy.Controls.Add(Ui.Label("Penilaian semester ganjil sudah dibuka", Theme.FontH3, Color.White, ContentAlignment.MiddleLeft), 0, 1)
        copy.Controls.Add(Ui.Label("Selesaikan sebelum 20 Desember 2026 · hanya butuh 3 menit", Theme.FontSmall, Theme.WithAlpha(Color.White, 210), ContentAlignment.TopLeft), 0, 2)

        Dim start As New PillButton With {
            .Text = "Mulai penilaian",
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.Soft,
            .TextColor = Theme.Green,
            .Width = 150,
            .Height = 36,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0)
        }
        AddHandler start.Click, Sub() _navigate("penilaian")

        grid.Controls.Add(copy, 0, 0)
        grid.Controls.Add(start, 1, 0)
        hero.Controls.Add(grid)
        Return hero
    End Function

    Private Function BuildStats() As Control
        Dim stats As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        stats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        stats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        stats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        stats.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim done = 0
        For Each course In SampleData.Courses
            If course.Status = "Selesai" Then done += 1
        Next
        Dim waiting = Math.Max(SampleData.Courses.Count - done, 0)
        Dim totalAverage = 0.0
        For Each entry In SampleData.History
            totalAverage += entry.Average
        Next
        If SampleData.History.Count > 0 Then totalAverage /= SampleData.History.Count

        Dim selesai As New StatCard("Selesai", done.ToString(), "mata kuliah") With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 12, 0)}
        Dim menunggu As New StatCard("Menunggu", waiting.ToString(), "mata kuliah") With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 12, 0)}
        Dim rata As New StatCard("Rata-rata", totalAverage.ToString("0.0"), "dari skala 5.0") With {.Dock = DockStyle.Fill, .Margin = New Padding(0)}
        stats.Controls.Add(selesai, 0, 0)
        stats.Controls.Add(menunggu, 1, 0)
        stats.Controls.Add(rata, 2, 0)
        Return stats
    End Function

    Private Function BuildCoursesCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = SampleData.Courses.Count + 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        For i = 0 To SampleData.Courses.Count - 1
            stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 68))
        Next
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 118))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        header.Controls.Add(Ui.Label("Mata kuliah perlu dinilai", Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        header.Controls.Add(Ui.Label(SampleData.Courses.Count & " mata kuliah", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleRight), 1, 0)
        stack.Controls.Add(header, 0, 0)

        For i = 0 To SampleData.Courses.Count - 1
            stack.Controls.Add(CourseRow(SampleData.Courses(i), i + 1), 0, i + 1)
        Next

        Dim footer As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        Dim footerGrid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0)
        }
        footerGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        footerGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200))
        footerGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        footerGrid.Controls.Add(Ui.Label("Penilaian dibuka hingga 20 Desember 2026", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 0, 0)
        footerGrid.Controls.Add(Ui.Label("Draf tersimpan otomatis", Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleRight), 1, 0)
        footer.Controls.Add(footerGrid)
        stack.Controls.Add(footer, 0, SampleData.Courses.Count + 1)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function CourseRow(course As Course, index As Integer) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 50))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 108))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 108))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 128))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim badge As New RoundedPanel With {
            .Size = New Size(34, 34),
            .CornerRadius = 9,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0)
        }
        badge.Controls.Add(Ui.Label(index.ToString("00"), Theme.FontUISemi, Theme.Green, ContentAlignment.MiddleCenter))
        row.Controls.Add(badge, 0, 0)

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
        nameStack.Controls.Add(Ui.Label(course.Name, Theme.FontUISemi, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        nameStack.Controls.Add(Ui.Label(course.Code & " · " & course.Lecturer, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        row.Controls.Add(nameStack, 1, 0)

        Dim schedule As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        schedule.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        schedule.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        schedule.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        schedule.Controls.Add(Ui.Label(course.Schedule, Theme.FontUI, Theme.Ink70, ContentAlignment.BottomLeft), 0, 0)
        schedule.Controls.Add(Ui.Label(course.Credits & " SKS · Kelas " & course.ClassName, Theme.FontSmall, Theme.Ink35, ContentAlignment.TopLeft), 0, 1)
        row.Controls.Add(schedule, 2, 0)

        row.Controls.Add(StatusChip(course.Status), 3, 0)

        Dim isDone = course.Status = "Selesai"
        Dim valueButton As New PillButton With {
            .Text = If(isDone, "Sudah dinilai", "Nilai"),
            .ButtonColor = If(isDone, Theme.Soft, Theme.GreenSoft),
            .HoverColor = If(isDone, Theme.Soft, Theme.Green),
            .TextColor = If(isDone, Theme.Ink35, Theme.Green),
            .BorderColor = If(isDone, Theme.Line, Theme.Green),
            .Width = 120,
            .Height = 30,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0)
        }
        AddHandler valueButton.Click, Sub()
                                          If isDone Then Return
                                          SampleData.SelectCourse(course.Code)
                                          EdomStore.LoadAnswers()
                                          _navigate("penilaian")
                                      End Sub
        row.Controls.Add(valueButton, 4, 0)
        Return row
    End Function

    Private Function StatusChip(text As String) As Control
        Dim chip As New RoundedPanel With {
            .Width = 96,
            .Height = 24,
            .CornerRadius = 12,
            .FillColor = Theme.AmberSoft,
            .BorderColor = Color.Empty,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0)
        }
        chip.Controls.Add(Ui.Label(text, Theme.FontSmall, Theme.Amber, ContentAlignment.MiddleCenter))
        Return chip
    End Function

    Private Function BuildBottomRow() As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 54))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        row.Controls.Add(BuildProgressCard(), 0, 0)
        row.Controls.Add(BuildActivityCard(), 1, 0)
        Return row
    End Function

    Private Function BuildProgressCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(16, 12, 16, 12),
            .Margin = New Padding(0, 0, 12, 0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 6,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 12))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 6))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        header.Controls.Add(Ui.Label("Progres penilaian", Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        Dim answered = SampleData.AnsweredCount()
        Dim questionTotal = Math.Max(SampleData.Questions.Count, 1)
        Dim percent = CInt(Math.Round(answered * 100.0 / questionTotal))
        header.Controls.Add(Ui.Label(percent & "%", Theme.FontSmall, Theme.Green, ContentAlignment.MiddleRight), 1, 0)
        stack.Controls.Add(header, 0, 0)

        Dim valueRow As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        valueRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 142))
        valueRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        valueRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        valueRow.Controls.Add(Ui.Label(answered & " / " & SampleData.Questions.Count, Theme.FontValue, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        Dim active = SampleData.ActiveCourse
        valueRow.Controls.Add(Ui.Label("butir terjawab" & Environment.NewLine & If(active Is Nothing, "", active.Name), Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 1, 0)
        stack.Controls.Add(valueRow, 0, 1)

        stack.Controls.Add(New ProgressLine With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 6, 0, 0), .Value = answered / questionTotal}, 0, 3)

        Dim aspectParts As New List(Of String)
        For Each aspect In SampleData.Aspects
            Dim answeredHere = 0
            Dim totalHere = 0
            For Each question In SampleData.Questions
                If question.Aspect = aspect.Code Then
                    totalHere += 1
                    If question.Value > 0 Then answeredHere += 1
                End If
            Next
            aspectParts.Add(aspect.Code & " " & answeredHere & "/" & totalHere)
        Next
        stack.Controls.Add(Ui.Label(String.Join("  ·  ", aspectParts), Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 0, 4)

        Dim note As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0, 10, 0, 0),
            .Padding = New Padding(10, 0, 10, 0)
        }
        note.Controls.Add(Ui.Label("Draf Anda aman. Anda dapat melanjutkan kapan saja.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
        stack.Controls.Add(note, 0, 5)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function BuildActivityCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(16, 12, 16, 8),
            .Margin = New Padding(0)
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
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 66))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        header.Controls.Add(Ui.Label("Aktivitas terbaru", Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        Dim historyLink = Ui.Link("Riwayat")
        historyLink.Anchor = AnchorStyles.Right
        historyLink.LinkColor = Theme.Green
        AddHandler historyLink.LinkClicked, Sub() _navigate("riwayat")
        header.Controls.Add(historyLink, 1, 0)
        stack.Controls.Add(header, 0, 0)

        Dim shown = Math.Min(SampleData.History.Count, 3)
        For i = 0 To shown - 1
            Dim entry = SampleData.History(i)
            stack.Controls.Add(ActivityRow(entry.Name, entry.Submitted & " · " & entry.Lecturer, entry.Score.ToString("0.0"), i + 1), 0, i + 1)
        Next

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function ActivityRow(title As String, subtitle As String, score As String, index As Integer) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 26))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 48))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim dot As New RoundedPanel With {
            .Size = New Size(18, 18),
            .CornerRadius = 9,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0)
        }
        dot.Controls.Add(Ui.Label("✓", Theme.FontSmall, Theme.Green, ContentAlignment.MiddleCenter))
        row.Controls.Add(dot, 0, 0)

        Dim textStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        textStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        textStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        textStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        textStack.Controls.Add(Ui.Label(title, Theme.FontUI, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        textStack.Controls.Add(Ui.Label(subtitle, Theme.FontSmall, Theme.Ink35, ContentAlignment.TopLeft), 0, 1)
        row.Controls.Add(textStack, 1, 0)

        Dim scoreLabel = Ui.Label(score, Theme.FontUISemi, Theme.Green, ContentAlignment.MiddleRight)
        scoreLabel.Anchor = AnchorStyles.Right
        row.Controls.Add(scoreLabel, 2, 0)
        Return row
    End Function
End Class
