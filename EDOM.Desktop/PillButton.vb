Imports System.Drawing.Drawing2D

Public Class PillButton
    Inherits Button

    Private _buttonColor As Color = Theme.Green
    Private _hoverColor As Color = Theme.GreenDeep
    Private _textColor As Color = Color.White
    Private _borderColor As Color = Color.Empty
    Private _hovered As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        UseVisualStyleBackColor = False
        Cursor = Cursors.Hand
        Font = Theme.FontUISemi
        Height = 42
        TabStop = True
    End Sub

    Public Property ButtonColor As Color
        Get
            Return _buttonColor
        End Get
        Set(value As Color)
            _buttonColor = value
            Invalidate()
        End Set
    End Property

    Public Property HoverColor As Color
        Get
            Return _hoverColor
        End Get
        Set(value As Color)
            _hoverColor = value
            Invalidate()
        End Set
    End Property

    Public Property TextColor As Color
        Get
            Return _textColor
        End Get
        Set(value As Color)
            _textColor = value
            Invalidate()
        End Set
    End Property

    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If Width <= 0 OrElse Height <= 0 Then Return
        Dim oldRegion = Region
        Using path = Theme.RoundedPath(New RectangleF(0, 0, Width, Height), Height / 2.0F)
            Region = New Region(path)
        End Using
        oldRegion?.Dispose()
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

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        Invalidate()
        MyBase.OnEnabledChanged(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim fill = If(Not Enabled, Theme.Shell, If(_hovered, _hoverColor, _buttonColor))
        Dim rect As New RectangleF(0.5F, 0.5F, Math.Max(0, Width - 1), Math.Max(0, Height - 1))
        Using path = Theme.RoundedPath(rect, Height / 2.0F)
            Using brush As New SolidBrush(fill)
                e.Graphics.FillPath(brush, path)
            End Using
            If _borderColor <> Color.Empty Then
                Using pen As New Pen(_borderColor, 1)
                    e.Graphics.DrawPath(pen, path)
                End Using
            End If
        End Using
        Dim textRect As New Rectangle(8, 0, Math.Max(0, Width - 16), Height)
        TextRenderer.DrawText(e.Graphics, Text, Font, textRect, _textColor,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub
End Class
