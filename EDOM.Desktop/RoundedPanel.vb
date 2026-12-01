Imports System.Drawing.Drawing2D

Public Class RoundedPanel
    Inherits Panel

    Private _cornerRadius As Integer = 12
    Private _fillColor As Color = Theme.Surface
    Private _borderColor As Color = Color.Empty
    Private _borderWidth As Integer = 1

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = _fillColor
        DoubleBuffered = True
        Margin = New Padding(0)
    End Sub

    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = Math.Max(0, value)
            UpdateRegion()
            Invalidate()
        End Set
    End Property

    Public Property FillColor As Color
        Get
            Return _fillColor
        End Get
        Set(value As Color)
            _fillColor = value
            BackColor = value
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

    Public Property BorderWidth As Integer
        Get
            Return _borderWidth
        End Get
        Set(value As Integer)
            _borderWidth = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        UpdateRegion()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        UpdateRegion()
    End Sub

    Private Sub UpdateRegion()
        If Width <= 0 OrElse Height <= 0 Then Return
        Dim oldRegion = Region
        Using path = Theme.RoundedPath(New RectangleF(0, 0, Width, Height), _cornerRadius)
            Region = New Region(path)
        End Using
        oldRegion?.Dispose()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New RectangleF(0.5F, 0.5F, Math.Max(0, Width - 1), Math.Max(0, Height - 1))
        Using path = Theme.RoundedPath(rect, _cornerRadius)
            Using brush As New SolidBrush(_fillColor)
                e.Graphics.FillPath(brush, path)
            End Using
            If _borderWidth > 0 AndAlso _borderColor <> Color.Empty Then
                Using pen As New Pen(_borderColor, _borderWidth)
                    e.Graphics.DrawPath(pen, path)
                End Using
            End If
        End Using
        MyBase.OnPaint(e)
    End Sub
End Class
