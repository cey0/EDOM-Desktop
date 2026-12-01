Public Class AssessmentScreen
    Inherits UserControl

    Private ReadOnly _navigate As Action(Of String)
    Private _fuzzyScoreLabel As Label
    Private _fuzzyPredikatLabel As Label
    Private ReadOnly _stepChips As New List(Of StepChip)
    Private _questionHost As Panel
    Private _selectedAspect As Integer
    Private ReadOnly _submitted As Boolean

    Public Sub New(navigate As Action(Of String))
        _navigate = navigate
        _submitted = SampleData.ActiveCourse IsNot Nothing AndAlso SampleData.ActiveCourse.Status = "Selesai"
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)
        BuildUi()
        RefreshSummary()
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
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 63))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 37))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(BuildAssessmentCard(), 0, 0)
        root.Controls.Add(BuildRail(), 1, 0)
        Controls.Add(root)
    End Sub

    Private Function BuildAssessmentCard() As Control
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
            .RowCount = 5,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 58))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 1))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(18, 0, 18, 0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 72))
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
        Dim active = SampleData.ActiveCourse
        Dim courseName = If(active Is Nothing, "Penilaian", active.Name)
        Dim courseMeta = If(active Is Nothing, "", active.Lecturer & " · " & active.Credits & " SKS · " & active.Schedule)
        titleStack.Controls.Add(Ui.Label(courseName, Theme.FontH3, Theme.Ink, ContentAlignment.BottomLeft), 0, 0)
        titleStack.Controls.Add(Ui.Label(courseMeta, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 1)
        header.Controls.Add(titleStack, 0, 0)

        Dim classChip As New RoundedPanel With {
            .Width = 68,
            .Height = 24,
            .CornerRadius = 12,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Anchor = AnchorStyles.Right,
            .Margin = New Padding(0)
        }
        classChip.Controls.Add(Ui.Label("KELAS " & If(active Is Nothing, "-", active.ClassName), Theme.FontMicro, Theme.Green, ContentAlignment.MiddleCenter))
        header.Controls.Add(classChip, 1, 0)
        stack.Controls.Add(header, 0, 0)

        Dim steps As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(18, 0, 18, 4)
        }
        For i = 0 To 3
            steps.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
        Next
        steps.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        For i = 0 To SampleData.Aspects.Count - 1
            Dim aspect = SampleData.Aspects(i)
            Dim chip As New StepChip(aspect.Code, aspect.Name, "", i = 0) With {
                .Dock = DockStyle.Fill,
                .Margin = New Padding(0, 0, If(i < SampleData.Aspects.Count - 1, 8, 0), 0)
            }
            Dim index = i
            AttachClick(chip, Sub() ShowAspect(index))
            _stepChips.Add(chip)
            steps.Controls.Add(chip, i, 0)
        Next
        stack.Controls.Add(steps, 0, 1)
        stack.Controls.Add(Ui.Line(Theme.LineSoft), 0, 2)

        _questionHost = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .AutoScroll = True
        }
        stack.Controls.Add(_questionHost, 0, 3)
        ShowAspect(0)

        Dim footer As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(18, 10, 18, 10)
        }
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 88))
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 12))
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 138))
        footer.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Dim footerText = If(_submitted, "Penilaian sudah dikirim · jawaban terkunci", "Skala 1 (kurang) sampai 5 (sangat baik)")
        footer.Controls.Add(Ui.Label(footerText, Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleLeft), 0, 0)

        Dim back As New PillButton With {
            .Text = "Kembali",
            .ButtonColor = Theme.Surface,
            .HoverColor = Theme.Soft,
            .TextColor = Theme.Ink70,
            .BorderColor = Theme.Line,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0)
        }
        AddHandler back.Click, Sub() _navigate("beranda")
        footer.Controls.Add(back, 1, 0)

        Dim review As New PillButton With {
            .Text = If(_submitted, "Sudah dikirim", "Tinjau jawaban"),
            .ButtonColor = If(_submitted, Theme.Soft, Theme.Green),
            .HoverColor = If(_submitted, Theme.Soft, Theme.GreenDeep),
            .TextColor = If(_submitted, Theme.Ink35, Color.White),
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0)
        }
        AddHandler review.Click, Sub()
                                     If _submitted Then Return
                                     _navigate("tinjau")
                                 End Sub
        footer.Controls.Add(review, 3, 0)
        stack.Controls.Add(footer, 0, 4)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function BuildRail() As Control
        Dim rail As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        rail.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        rail.RowStyles.Add(New RowStyle(SizeType.Absolute, 176))
        rail.RowStyles.Add(New RowStyle(SizeType.Absolute, 14))
        rail.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        rail.Controls.Add(BuildSummaryCard(), 0, 0)
        rail.Controls.Add(BuildScaleCard(), 0, 2)
        Return rail
    End Function

    Private Function BuildSummaryCard() As Control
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
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        stack.Controls.Add(Ui.Label("Ringkasan penilaian", Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        stack.Controls.Add(BuildFuzzyPanel(), 0, 1)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function BuildScaleCard() As Control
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
            .RowCount = 8,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        For i = 0 To 4
            stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 30))
        Next
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.Controls.Add(Ui.Label("Panduan skala nilai", Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        stack.Controls.Add(ScaleRow("5", "Sangat baik"), 0, 1)
        stack.Controls.Add(ScaleRow("4", "Baik"), 0, 2)
        stack.Controls.Add(ScaleRow("3", "Cukup"), 0, 3)
        stack.Controls.Add(ScaleRow("2", "Kurang"), 0, 4)
        stack.Controls.Add(ScaleRow("1", "Sangat kurang"), 0, 5)

        Dim note As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.GreenSoft,
            .Margin = New Padding(0, 8, 0, 0),
            .Padding = New Padding(10, 0, 10, 0)
        }
        note.Controls.Add(Ui.Label("Penilaian bersifat anonim. Identitas Anda tidak ditampilkan kepada dosen.", Theme.FontSmall, Theme.Green, ContentAlignment.MiddleLeft))
        stack.Controls.Add(note, 0, 6)

        card.Controls.Add(stack)
        Return card
    End Function

    Private Function ScaleRow(valueText As String, description As String) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 30))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim badge As New RoundedPanel With {
            .Size = New Size(22, 22),
            .CornerRadius = 11,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0)
        }
        badge.Controls.Add(Ui.Label(valueText, Theme.FontSmall, Theme.Green, ContentAlignment.MiddleCenter))
        row.Controls.Add(badge, 0, 0)
        row.Controls.Add(Ui.Label(description, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 1, 0)
        Return row
    End Function

    Private Function BuildFuzzyPanel() As Control
        Dim panel As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 10,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Padding = New Padding(14, 10, 14, 10),
            .Margin = New Padding(0, 6, 0, 0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.GreenSoft,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.Controls.Add(Ui.Label("SKOR EDOM · FUZZY MAMDANI · 0–100", Theme.FontMicro, Theme.Green, ContentAlignment.MiddleLeft), 0, 0)

        Dim valueRow As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.GreenSoft,
            .Margin = New Padding(0)
        }
        valueRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        valueRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150))
        valueRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        _fuzzyScoreLabel = Ui.Label("—", Theme.FontTitle, Theme.Green, ContentAlignment.MiddleLeft)
        _fuzzyPredikatLabel = Ui.Label("—", Theme.FontH3, Theme.Green, ContentAlignment.MiddleRight)
        valueRow.Controls.Add(_fuzzyScoreLabel, 0, 0)
        valueRow.Controls.Add(_fuzzyPredikatLabel, 1, 0)
        stack.Controls.Add(valueRow, 0, 1)

        panel.Controls.Add(stack)
        Return panel
    End Function

    ''' Menampilkan butir milik satu kompetensi pada daftar pertanyaan.
    Private Sub ShowAspect(index As Integer)
        If index < 0 OrElse index >= SampleData.Aspects.Count Then Return
        _selectedAspect = index
        For i = 0 To _stepChips.Count - 1
            _stepChips(i).SetActive(i = index)
        Next

        _questionHost.SuspendLayout()
        Do While _questionHost.Controls.Count > 0
            Dim old = _questionHost.Controls(0)
            _questionHost.Controls.RemoveAt(0)
            old.Dispose()
        Loop

        Dim code = SampleData.Aspects(index).Code
        Dim items As New List(Of AssessmentQuestion)
        For Each question In SampleData.Questions
            If question.Aspect = code Then items.Add(question)
        Next

        Dim list As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .ColumnCount = 1,
            .RowCount = items.Count + 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0),
            .Height = items.Count * 56 + 2
        }
        list.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        For i = 0 To items.Count - 1
            list.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))
        Next
        list.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        For i = 0 To items.Count - 1
            Dim item = items(i)
            Dim questionRow As New QuestionRow(item) With {.Dock = DockStyle.Fill, .Enabled = Not _submitted}
            AddHandler questionRow.RatingChanged, Sub()
                                                      EdomStore.SaveAnswer(item.Number, item.Value)
                                                      RefreshSummary()
                                                  End Sub
            list.Controls.Add(questionRow, 0, i)
        Next

        _questionHost.Controls.Add(list)
        _questionHost.ResumeLayout(True)
        RefreshChips()
    End Sub

    Private Sub AttachClick(control As Control, action As Action)
        AddHandler control.Click, Sub(sender As Object, e As EventArgs) action()
        For Each child As Control In control.Controls
            AttachClick(child, action)
        Next
    End Sub

    Private Sub RefreshChips()
        For i = 0 To _stepChips.Count - 1
            Dim code = SampleData.Aspects(i).Code
            Dim answeredHere = 0
            Dim totalHere = 0
            For Each question In SampleData.Questions
                If question.Aspect = code Then
                    totalHere += 1
                    If question.Value > 0 Then answeredHere += 1
                End If
            Next
            _stepChips(i).SetProgress(answeredHere & "/" & totalHere)
        Next
    End Sub

    Private Sub RefreshSummary()
        RefreshChips()
        Dim result = EdomEvaluation.Current()
        If _fuzzyScoreLabel IsNot Nothing Then
            _fuzzyScoreLabel.Text = result.Score.ToString("0.0")
            _fuzzyPredikatLabel.Text = result.Predikat
        End If
    End Sub
End Class
