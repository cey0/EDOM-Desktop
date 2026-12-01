Public Class RatingScale
    Inherits Panel

    Private ReadOnly _buttons As New List(Of PillButton)
    Private _value As Integer

    Public Event ValueChanged(sender As Object, e As EventArgs)

    Public Sub New()
        Height = 34
        BackColor = Theme.Surface
        MinimumSize = New Size(220, 34)

        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        For i = 0 To 4
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
            Dim button As New PillButton With {
                .Text = (i + 1).ToString(),
                .Tag = i + 1,
                .Font = Theme.FontUISemi,
                .Dock = DockStyle.Fill,
                .Margin = New Padding(2),
                .TabStop = True
            }
            AddHandler button.Click, Sub(sender As Object, args As EventArgs)
                                         SetValue(CInt(button.Tag))
                                     End Sub
            _buttons.Add(button)
            row.Controls.Add(button, i, 0)
        Next
        Controls.Add(row)
        SetValue(0, False)
    End Sub

    Public Property Value As Integer
        Get
            Return _value
        End Get
        Set(value As Integer)
            SetValue(value)
        End Set
    End Property

    Public Sub SetValue(value As Integer, Optional notify As Boolean = True)
        _value = Math.Clamp(value, 0, 5)
        For i = 0 To _buttons.Count - 1
            Dim selected = i < _value
            Dim button = _buttons(i)
            button.ButtonColor = If(selected, Theme.Green, Theme.Surface)
            button.HoverColor = If(selected, Theme.GreenDeep, Theme.GreenSoft)
            button.TextColor = If(selected, Color.White, Theme.Ink70)
            button.BorderColor = If(selected, Color.Empty, Theme.Line)
            button.Invalidate()
        Next
        If notify Then RaiseEvent ValueChanged(Me, EventArgs.Empty)
    End Sub
End Class

Public Class QuestionRow
    Inherits Panel

    Private ReadOnly _question As AssessmentQuestion

    Public Event RatingChanged(sender As Object, e As EventArgs)

    Public Sub New(question As AssessmentQuestion)
        _question = question
        Height = 56
        BackColor = Theme.Surface
        Margin = New Padding(0)

        Dim separator = Ui.Line(Theme.LineSoft)
        Controls.Add(separator)

        Dim grid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 42))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 246))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        grid.Controls.Add(Ui.Label(question.Number.ToString("00"), Theme.FontSmall, Theme.Ink35, ContentAlignment.MiddleCenter), 0, 0)
        grid.Controls.Add(Ui.Label(question.Prompt, Theme.FontUI, Theme.Ink, ContentAlignment.MiddleLeft), 1, 0)
        Dim rating As New RatingScale With {
            .Dock = DockStyle.Fill,
            .Margin = New Padding(6, 11, 12, 11),
            .Value = question.Value
        }
        AddHandler rating.ValueChanged, Sub(sender As Object, args As EventArgs)
                                            _question.Value = rating.Value
                                            RaiseEvent RatingChanged(Me, EventArgs.Empty)
                                        End Sub
        grid.Controls.Add(rating, 2, 0)
        Controls.Add(grid)
    End Sub
End Class

Public Class FormField
    Inherits Panel

    Private ReadOnly _box As RoundedPanel

    Public Sub New(labelText As String, Optional password As Boolean = False)
        Height = 64
        BackColor = Theme.Surface
        Margin = New Padding(0)

        Dim grid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        grid.Controls.Add(Ui.Label(labelText, Theme.FontSmall, Theme.Ink70, ContentAlignment.BottomLeft), 0, 0)

        _box = New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 8,
            .FillColor = Theme.Soft,
            .BorderColor = Theme.Line,
            .Padding = New Padding(12, 8, 12, 6),
            .Margin = New Padding(0)
        }
        InputBox = New TextBox With {
            .BorderStyle = BorderStyle.None,
            .BackColor = Theme.Soft,
            .ForeColor = Theme.Ink,
            .Font = Theme.FontUI,
            .Dock = DockStyle.Fill,
            .UseSystemPasswordChar = password,
            .Margin = New Padding(0)
        }
        AddHandler InputBox.Enter, Sub(sender As Object, args As EventArgs)
                                        _box.BorderColor = Theme.Green
                                        _box.Invalidate()
                                    End Sub
        AddHandler InputBox.Leave, Sub(sender As Object, args As EventArgs)
                                        _box.BorderColor = Theme.Line
                                        _box.Invalidate()
                                    End Sub
        _box.Controls.Add(InputBox)
        grid.Controls.Add(_box, 0, 1)
        Controls.Add(grid)
    End Sub

    Public ReadOnly Property InputBox As TextBox
End Class
