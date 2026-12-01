Imports System.Drawing.Drawing2D

Public Class NavButton
    Inherits Control

    Private _active As Boolean
    Private _hovered As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.Selectable, True)
        Height = 44
        Cursor = Cursors.Hand
        BackColor = Theme.Surface
        Font = Theme.FontUI
        ForeColor = Theme.Ink70
        TabStop = True
        Margin = New Padding(0)
    End Sub

    Public Property IconGlyph As String = ""

    Public Property IsActive As Boolean
        Get
            Return _active
        End Get
        Set(value As Boolean)
            _active = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim fill = If(_active, Theme.GreenSoft, If(_hovered, Theme.Soft, Theme.Surface))
        Using path = Theme.RoundedPath(New RectangleF(0, 0, Width, Height), 10)
            Using brush As New SolidBrush(fill)
                e.Graphics.FillPath(brush, path)
            End Using
        End Using
        Dim iconColor = If(_active, Theme.Green, Theme.Ink50)
        Dim textColor = If(_active, Theme.Green, Theme.Ink70)
        TextRenderer.DrawText(e.Graphics, IconGlyph, Theme.FontIcon,
            New Rectangle(14, 0, 20, Height), iconColor,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        TextRenderer.DrawText(e.Graphics, Text, If(_active, Theme.FontUISemi, Theme.FontUI),
            New Rectangle(44, 0, Math.Max(0, Width - 52), Height), textColor,
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hovered = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hovered = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
            OnClick(EventArgs.Empty)
            e.Handled = True
        End If
    End Sub
End Class
