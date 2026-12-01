Imports System.Drawing.Drawing2D

Public Class ReviewScreen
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
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 64))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(BuildReviewCard(), 0, 0)
        root.Controls.Add(BuildSubmitCard(), 1, 0)
        Controls.Add(root)
    End Sub

    Private Function BuildReviewCard() As Control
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
            .RowCount = 4,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 58))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 1))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(18, 0, 18, 0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 68))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim titleStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0, 10, 0, 10)
        }
        titleStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        titleStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        titleStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        titleStack.Controls.Add(Ui.Label("Jawaban Anda", Theme.FontH3, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        Dim active = SampleData.ActiveCourse
        Dim courseLabel = If(active Is Nothing, "", " · " & active.Name & " · Kelas " & active.ClassName)
        titleStack.Controls.Add(Ui.Label(SampleData.Questions.Count & " butir" & courseLabel, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        header.Controls.Add(titleStack, 0, 0)

        Dim editLink = Ui.Link("Ubah")
        editLink.Anchor = AnchorStyles.Right
        AddHandler editLink.LinkClicked, Sub() _navigate("penilaian")
        header.Controls.Add(editLink, 1, 0)
        stack.Controls.Add(header, 0, 0)

        Dim scroll As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .AutoScroll = True
        }
        Dim list As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .ColumnCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        list.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))

        Dim heights As New List(Of Integer)
        Dim views As New List(Of Control)
        For Each aspect In SampleData.Aspects
            heights.Add(26)
            views.Add(ReviewGroupHeader(aspect))
            For Each question In SampleData.Questions
                If question.Aspect = aspect.Code Then
                    heights.Add(34)
                    views.Add(ReviewRow(question))
                End If
            Next
        Next

        list.RowCount = heights.Count
        Dim totalHeight = 0
        For i = 0 To heights.Count - 1
            list.RowStyles.Add(New RowStyle(SizeType.Absolute, heights(i)))
            list.Controls.Add(views(i), 0, i)
            totalHeight += heights(i)
        Next
        list.Height = totalHeight

        scroll.Controls.Add(list)
        stack.Controls.Add(scroll, 0, 1)
        stack.Controls.Add(Ui.Line(Theme.LineSoft), 0, 2)

        Dim footer As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(18, 8, 18, 8)
        }
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 196))
        footer.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        footer.Controls.Add(Ui.Label("Semua butir telah dijawab.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft), 0, 0)

        Dim back As New PillButton With {
            .Text = "Kembali ke penilaian",
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.Soft,
            .TextColor = Theme.Ink70,
            .BorderColor = Theme.Line,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0)
        }
        AddHandler back.Click, Sub() _navigate("penilaian")
        footer.Controls.Add(back, 1, 0)
        stack.Controls.Add(footer, 0, 3)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function ReviewRow(question As AssessmentQuestion) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(18, 0, 18, 0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 34))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 132))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        row.Controls.Add(Ui.Label(question.Number.ToString("00"), Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleLeft), 0, 0)
        Dim prompt = Ui.Label(question.Prompt, Theme.FontSmall, Theme.Ink, ContentAlignment.MiddleLeft)
        prompt.AutoEllipsis = True
        row.Controls.Add(prompt, 1, 0)

        Dim score As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        score.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        score.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 32))
        score.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim segments As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0, 10, 8, 10)
        }
        For i = 0 To 4
            segments.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        Next
        segments.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        For i = 0 To 4
            Dim segment As New RoundedPanel With {
                .Dock = DockStyle.Fill,
                .CornerRadius = 3,
                .FillColor = If(i < question.Value, Theme.Green, Theme.LineSoft),
                .BorderColor = Color.Empty,
                .Margin = New Padding(1, 0, 1, 0)
            }
            segments.Controls.Add(segment, i, 0)
        Next
        score.Controls.Add(segments, 0, 0)
        score.Controls.Add(Ui.Label(question.Value.ToString(), Theme.FontUISemi, Theme.Green, ContentAlignment.MiddleRight), 1, 0)
        row.Controls.Add(score, 2, 0)
        Return row
    End Function

    Private Function ReviewGroupHeader(aspect As AspectInfo) As Control
        Dim header As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0),
            .Padding = New Padding(18, 0, 18, 0)
        }
        header.Controls.Add(Ui.Label(aspect.Code & ". " & aspect.Name & "  ·  " & aspect.Total & " butir", Theme.FontMicro, Theme.Ink50, ContentAlignment.MiddleLeft))
        Return header
    End Function

    Private Function BuildSubmitCard() As Control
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
            .RowCount = 9,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 30))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 80))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 96))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 10))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 30))

        stack.Controls.Add(Ui.Label("Sebelum dikirim", Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        stack.Controls.Add(Ui.Label("Pastikan penilaian mencerminkan pengalaman Anda di kelas ini.", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)

        Dim scorePanel As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 10,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Padding = New Padding(14, 8, 14, 8),
            .Margin = New Padding(0, 4, 0, 4)
        }
        Dim scoreGrid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.GreenSoft,
            .Margin = New Padding(0)
        }
        scoreGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        scoreGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 92))
        scoreGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Dim fuzzy = EdomEvaluation.Current()
        scoreGrid.Controls.Add(Ui.Label("Skor EDOM · Fuzzy Mamdani" & Environment.NewLine & "Predikat: " & fuzzy.Predikat, Theme.FontSmall, Theme.Green, ContentAlignment.MiddleLeft), 0, 0)
        scoreGrid.Controls.Add(Ui.Label(fuzzy.Score.ToString("0.0"), Theme.FontValue, Theme.Green, ContentAlignment.MiddleRight), 1, 0)
        scorePanel.Controls.Add(scoreGrid)
        stack.Controls.Add(scorePanel, 0, 2)

        Dim points As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0, 6, 0, 0)
        }
        points.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        For i = 0 To 2
            points.RowStyles.Add(New RowStyle(SizeType.Absolute, 32))
        Next
        points.Controls.Add(PointRow("Penilaian tidak dapat diubah setelah dikirim"), 0, 0)
        points.Controls.Add(PointRow("Identitas Anda tidak ditampilkan ke dosen"), 0, 1)
        points.Controls.Add(PointRow("Hasil digunakan untuk perbaikan pembelajaran"), 0, 2)
        stack.Controls.Add(points, 0, 3)

        Dim note As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0, 8, 0, 8),
            .Padding = New Padding(12, 0, 12, 0)
        }
        note.Controls.Add(Ui.Label("Dengan mengirim, Anda menyetujui penilaian ini digunakan untuk evaluasi mutu akademik.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
        stack.Controls.Add(note, 0, 5)

        Dim submit As New PillButton With {
            .Text = "Kirim penilaian",
            .ButtonColor = Theme.Green,
            .HoverColor = Theme.GreenDeep,
            .TextColor = Color.White,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0)
        }
        Dim alreadySubmitted = SampleData.ActiveCourse IsNot Nothing AndAlso SampleData.ActiveCourse.Status = "Selesai"
        If alreadySubmitted Then
            submit.Text = "Sudah dikirim"
            submit.ButtonColor = Theme.Soft
            submit.HoverColor = Theme.Soft
            submit.TextColor = Theme.Ink35
        End If

        AddHandler submit.Click, Sub()
                                     If alreadySubmitted Then Return
                                     Dim result = MessageBox.Show(Me,
                                         "Kirim penilaian untuk Pemrograman Web?" & Environment.NewLine &
                                         "Setelah dikirim, jawaban tidak dapat diubah.",
                                         "Konfirmasi pengiriman", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                                     If result = DialogResult.Yes Then
                                         If EdomStore.SubmitAssessment() Then
                                             _navigate("terkirim")
                                         Else
                                             MessageBox.Show(Me,
                                                 "Penilaian untuk mata kuliah ini sudah dikirim dan tidak dapat dikirim ulang.",
                                                 "Tidak dapat mengirim", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                         End If
                                     End If
                                 End Sub
        stack.Controls.Add(submit, 0, 6)

        Dim cancel = Ui.Link("Batalkan dan kembali ke beranda")
        cancel.Anchor = AnchorStyles.None
        AddHandler cancel.LinkClicked, Sub() _navigate("beranda")
        stack.Controls.Add(cancel, 0, 8)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function PointRow(text As String) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 22))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        row.Controls.Add(Ui.Label("✓", Theme.FontSmall, Theme.Green, ContentAlignment.MiddleLeft), 0, 0)
        row.Controls.Add(Ui.Label(text, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 1, 0)
        Return row
    End Function
End Class
