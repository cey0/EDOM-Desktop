Imports System.Drawing.Drawing2D

Public Class ProgressLine
    Inherits Control

    Private _value As Double

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Height = 6
        BackColor = Theme.Surface
        TrackColor = Theme.LineSoft
        FillColor = Theme.Green
        Margin = New Padding(0)
    End Sub

    Public Property TrackColor As Color = Theme.LineSoft

    Public Property FillColor As Color = Theme.Green

    Public Property Value As Double
        Get
            Return _value
        End Get
        Set(value As Double)
            _value = Math.Clamp(value, 0.0, 1.0)
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim radius As Single = CSng(Math.Max(1, Height \ 2))
        Using track = Theme.RoundedPath(New RectangleF(0, 0, Width, Height), radius)
            Using brush As New SolidBrush(TrackColor)
                e.Graphics.FillPath(brush, track)
            End Using
        End Using
        If _value > 0 AndAlso Width > 0 Then
            Dim fillWidth As Single = CSng(Math.Max(Height, Width * _value))
            Using fillPath = Theme.RoundedPath(New RectangleF(0, 0, fillWidth, Height), radius)
                Using brush As New SolidBrush(FillColor)
                    e.Graphics.FillPath(brush, fillPath)
                End Using
            End Using
        End If
    End Sub
End Class
