Public Class CirclePanel
    Inherits Control

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.Surface
        ForeColor = Color.White
        Font = Theme.FontCaption
    End Sub

    Public Property FillColor As Color = Theme.Green

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        Using brush As New SolidBrush(FillColor)
            e.Graphics.FillEllipse(brush, 0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
        End Using
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
    End Sub
End Class

Public Class StatCard
    Inherits RoundedPanel

    Public Sub New(labelText As String, valueText As String, captionText As String)
        Height = 98
        CornerRadius = 12
        FillColor = Theme.Surface
        BorderColor = Theme.LineSoft
        Padding = New Padding(16, 13, 16, 11)

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 17))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 37))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))

        stack.Controls.Add(Ui.Label(labelText.ToUpperInvariant(), Theme.FontMicro, Theme.Ink35, ContentAlignment.BottomLeft), 0, 0)
        stack.Controls.Add(Ui.Label(valueText, Theme.FontValue, Theme.Ink, ContentAlignment.MiddleLeft), 0, 1)
        stack.Controls.Add(Ui.Label(captionText, Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft), 0, 2)
        Controls.Add(stack)
    End Sub
End Class

Public Class PeriodChip
    Inherits RoundedPanel

    Public Sub New()
        Height = 30
        Width = 176
        CornerRadius = 15
        FillColor = Theme.Surface
        BorderColor = Theme.Line
        Padding = New Padding(11, 0, 10, 0)

        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 14))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        row.Controls.Add(Ui.Label("●", Theme.FontSmall, Theme.Green, ContentAlignment.MiddleCenter), 0, 0)
        row.Controls.Add(Ui.Label("Ganjil 2026/2027 · Aktif", Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 1, 0)
        Controls.Add(row)
    End Sub
End Class

Public Class AspectSummaryRow
    Inherits Panel

    Private ReadOnly _scoreLabel As Label
    Private ReadOnly _bar As ProgressLine

    Public Sub New(aspectName As String, score As Double, ratio As Double)
        Height = 46
        BackColor = Theme.Surface
        Margin = New Padding(0)

        Dim grid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 48))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 12))

        _scoreLabel = Ui.Label(score.ToString("0.0"), Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleRight)
        _bar = New ProgressLine With {
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 4, 0, 2),
            .Value = ratio
        }

        grid.Controls.Add(Ui.Label(aspectName, Theme.FontUI, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        grid.Controls.Add(_scoreLabel, 1, 0)
        grid.Controls.Add(_bar, 0, 1)
        grid.SetColumnSpan(_bar, 2)
        Controls.Add(grid)
    End Sub

    Public Sub SetValue(score As Double, ratio As Double)
        _scoreLabel.Text = score.ToString("0.0")
        _bar.Value = ratio
    End Sub
End Class

Public Class StepChip
    Inherits RoundedPanel

    Private ReadOnly _row As TableLayoutPanel
    Private ReadOnly _nameLabel As Label
    Private ReadOnly _progressLabel As Label

    Public Sub New(code As String, labelText As String, progressText As String, active As Boolean)
        Height = 40
        CornerRadius = 10
        FillColor = If(active, Theme.GreenSoft, Theme.Surface)
        BorderColor = If(active, Theme.Green, Theme.Line)
        Padding = New Padding(10, 0, 10, 0)
        Margin = New Padding(0, 0, 8, 0)
        Cursor = Cursors.Hand

        _row = New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 2,
            .BackColor = FillColor,
            .Margin = New Padding(0)
        }
        _row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        _row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 40))
        _row.RowStyles.Add(New RowStyle(SizeType.Absolute, 21))
        _row.RowStyles.Add(New RowStyle(SizeType.Absolute, 15))

        _nameLabel = Ui.Label(labelText, If(active, Theme.FontUISemi, Theme.FontUI), Theme.Ink, ContentAlignment.BottomLeft)
        _progressLabel = Ui.Label(progressText, Theme.FontSmall, Theme.Ink50, ContentAlignment.BottomRight)
        Dim caption = Ui.Label("KOMPETENSI " & code, Theme.FontMicro, Theme.Ink35, ContentAlignment.TopLeft)

        _row.Controls.Add(_nameLabel, 0, 0)
        _row.Controls.Add(_progressLabel, 1, 0)
        _row.Controls.Add(caption, 0, 1)
        _row.SetColumnSpan(caption, 2)
        Controls.Add(_row)
    End Sub

    Public Sub SetProgress(text As String)
        _progressLabel.Text = text
    End Sub

    Public Sub SetActive(active As Boolean)
        FillColor = If(active, Theme.GreenSoft, Theme.Surface)
        BorderColor = If(active, Theme.Green, Theme.Line)
        _row.BackColor = FillColor
        _nameLabel.Font = If(active, Theme.FontUISemi, Theme.FontUI)
    End Sub
End Class
