''' Layar dosen: rekap semua mata kuliah yang diampu (anonim, hanya agregat).
Public Class DosenHasilScreen
    Inherits UserControl

    Public Sub New(results As List(Of CourseResult), onDetail As Action(Of CourseResult))
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)

        Dim responden = 0
        Dim weighted = 0.0
        For Each item In results
            responden += item.Responden
            If item.Responden > 0 Then weighted += item.Score * item.Responden
        Next
        Dim average = If(responden > 0, weighted / responden, 0)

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
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        stats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        stats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        stats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        stats.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stats.Controls.Add(New StatCard("Mata kuliah", results.Count.ToString(), "diampu"), 0, 0)
        stats.Controls.Add(New StatCard("Penilaian masuk", responden.ToString(), "dari mahasiswa"), 1, 0)
        stats.Controls.Add(New StatCard("Skor rata-rata", average.ToString("0.0"), "dari skala 100"), 2, 0)
        For i = 0 To 2
            CType(stats.Controls(i), StatCard).Dock = DockStyle.Fill
            CType(stats.Controls(i), StatCard).Margin = New Padding(0, 0, If(i = 2, 0, 12), 0)
        Next

        root.Controls.Add(stats, 0, 0)
        root.Controls.Add(BuildTable(results, onDetail), 0, 2)
        Controls.Add(root)
    End Sub

    Private Function BuildTable(results As List(Of CourseResult), onDetail As Action(Of CourseResult)) As Control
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
            .RowCount = results.Count + 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        table.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        For i = 0 To results.Count - 1
            table.RowStyles.Add(New RowStyle(SizeType.Absolute, 66))
        Next
        table.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        header.Controls.Add(Ui.Label("Hasil per mata kuliah", Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        header.Controls.Add(Ui.Label("Anonim · agregat", Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleRight), 1, 0)
        table.Controls.Add(header, 0, 0)

        For i = 0 To results.Count - 1
            Dim item = results(i)
            table.Controls.Add(ResultRow(item, onDetail), 0, i + 1)
        Next

        Dim footer As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        footer.Controls.Add(Ui.Label("Identitas mahasiswa tidak ditampilkan. Skor dihitung dari rata-rata kompetensi seluruh penilaian masuk.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
        table.Controls.Add(footer, 0, results.Count + 1)

        scroll.Controls.Add(table)
        card.Controls.Add(scroll)
        Return card
    End Function

    Private Function ResultRow(item As CourseResult, onDetail As Action(Of CourseResult)) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 70))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 106))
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
        nameStack.Controls.Add(Ui.Label(item.Code & " · " & item.Lecturer, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        row.Controls.Add(nameStack, 0, 0)

        row.Controls.Add(Ui.Label("Kelas " & item.ClassName, Theme.FontUI, Theme.Ink70, ContentAlignment.MiddleLeft), 1, 0)
        row.Controls.Add(Ui.Label(item.Responden & " penilaian", Theme.FontUI, Theme.Ink70, ContentAlignment.MiddleLeft), 2, 0)

        Dim scoreStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        scoreStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        scoreStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        scoreStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        scoreStack.Controls.Add(Ui.Label(If(item.Responden = 0, "-", item.Score.ToString("0.0")), Theme.FontUISemi, If(item.Responden = 0, Theme.Ink35, Theme.Ink), ContentAlignment.BottomLeft), 0, 0)
        scoreStack.Controls.Add(Ui.Label(item.Predikat, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        row.Controls.Add(scoreStack, 3, 0)

        Dim detail As New PillButton With {
            .Text = "Rincian",
            .ButtonColor = Theme.GreenSoft,
            .HoverColor = Theme.Green,
            .TextColor = Theme.Green,
            .BorderColor = Theme.Green,
            .Width = 92,
            .Height = 30,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0)
        }
        AddHandler detail.Click, Sub() onDetail(item)
        row.Controls.Add(detail, 4, 0)
        Return row
    End Function
End Class

''' Rincian satu mata kuliah: skor fuzzy, empat kompetensi, dan daftar kiriman.
Public Class DosenRincianScreen
    Inherits UserControl

    Public Sub New(result As CourseResult)
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(BuildCompetencies(result), 0, 0)
        root.Controls.Add(BuildSubmissions(result), 1, 0)
        Controls.Add(root)
    End Sub

    Private Function BuildCompetencies(result As CourseResult) As Control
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
            .RowCount = 9,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 46))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 68))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        For i = 0 To 3
            stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        Next

        stack.Controls.Add(Ui.Label("SKOR EDOM · FUZZY MAMDANI", Theme.FontMicro, Theme.Green, ContentAlignment.BottomLeft), 0, 0)
        stack.Controls.Add(Ui.Label(If(result.Responden = 0, "-", result.Score.ToString("0.0")), Theme.FontTitle, Theme.Ink, ContentAlignment.MiddleLeft), 0, 1)
        stack.Controls.Add(Ui.Label(If(result.Responden = 0, "Belum ada penilaian masuk", result.Predikat & " · " & result.Responden & " penilaian"), Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 2)

        Dim band As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 10,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Padding = New Padding(12, 6, 12, 6),
            .Margin = New Padding(0, 4, 0, 4)
        }
        band.Controls.Add(Ui.Label(result.Code & " · " & result.Name & Environment.NewLine & "Kelas " & result.ClassName & " · " & result.Lecturer, Theme.FontSmall, Theme.Green, ContentAlignment.MiddleLeft))
        stack.Controls.Add(band, 0, 3)

        If result.Responden = 0 Then Return card

        Dim aspects = New List(Of String()) From {
            New String() {"A", "Pedagogik", result.ScoreA.ToString("0.00")},
            New String() {"B", "Profesional", result.ScoreB.ToString("0.00")},
            New String() {"C", "Kepribadian", result.ScoreC.ToString("0.00")},
            New String() {"D", "Sosial", result.ScoreD.ToString("0.00")}
        }
        Dim values = {result.ScoreA, result.ScoreB, result.ScoreC, result.ScoreD}
        ' Kiriman lama belum menyimpan rincian kompetensi; pakai rata-rata umumnya.
        If result.ScoreA = 0 AndAlso result.ScoreB = 0 AndAlso result.ScoreC = 0 AndAlso result.ScoreD = 0 Then
            values = {result.Average, result.Average, result.Average, result.Average}
        End If
        For i = 0 To 3
            Dim ratio = Math.Clamp((values(i) - 1.0) / 4.0, 0.0, 1.0)
            stack.Controls.Add(New AspectSummaryRow(aspects(i)(1), values(i), ratio), 0, 5 + i)
        Next

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function BuildSubmissions(result As CourseResult) As Control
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

        Dim entries = If(result Is Nothing, New List(Of HistoryEntry), EdomStore.LoadHistoryForCourse(result.Code))
        Dim table As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .ColumnCount = 1,
            .RowCount = Math.Max(entries.Count, 1) + 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        table.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        For i = 0 To entries.Count - 1
            table.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
        Next
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        table.Controls.Add(Ui.Label("Riwayat penilaian masuk", Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)

        If entries.Count = 0 Then
            Dim empty As New Panel With {
                .Dock = DockStyle.Fill,
                .BackColor = Theme.Soft,
                .Margin = New Padding(0),
                .Padding = New Padding(14, 0, 14, 0)
            }
            empty.Controls.Add(Ui.Label("Belum ada mahasiswa yang mengirim penilaian.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
            table.Controls.Add(empty, 0, 1)
        Else
            For i = 0 To entries.Count - 1
                Dim entry = entries(i)
                Dim row As New TableLayoutPanel With {
                    .Dock = DockStyle.Fill,
                    .ColumnCount = 3,
                    .RowCount = 1,
                    .BackColor = Theme.Surface,
                    .Margin = New Padding(0),
                    .Padding = New Padding(14, 0, 14, 0)
                }
                row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
                row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 96))
                row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 60))
                row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
                row.Controls.Add(Ui.Label("Penilaian anonim", Theme.FontUI, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
                row.Controls.Add(Ui.Label(entry.Submitted, Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 1, 0)
                row.Controls.Add(Ui.Label(entry.Score.ToString("0.0"), Theme.FontUISemi, Theme.Green, ContentAlignment.MiddleRight), 2, 0)
                table.Controls.Add(row, 0, i + 1)
            Next
        End If

        scroll.Controls.Add(table)
        card.Controls.Add(scroll)
        Return card
    End Function
End Class
