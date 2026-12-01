Imports System.Drawing.Drawing2D

Public NotInheritable Class Theme
    Public Shared ReadOnly Canvas As Color = ColorTranslator.FromHtml("#F5F4F0")
    Public Shared ReadOnly Surface As Color = ColorTranslator.FromHtml("#FFFFFF")
    Public Shared ReadOnly Soft As Color = ColorTranslator.FromHtml("#FAF9F6")
    Public Shared ReadOnly Shell As Color = ColorTranslator.FromHtml("#EDEBE5")
    Public Shared ReadOnly Line As Color = ColorTranslator.FromHtml("#E5E2DA")
    Public Shared ReadOnly LineSoft As Color = ColorTranslator.FromHtml("#EFEDE7")
    Public Shared ReadOnly Ink As Color = ColorTranslator.FromHtml("#15161A")
    Public Shared ReadOnly Ink70 As Color = ColorTranslator.FromHtml("#4B4E54")
    Public Shared ReadOnly Ink50 As Color = ColorTranslator.FromHtml("#767A81")
    Public Shared ReadOnly Ink35 As Color = ColorTranslator.FromHtml("#9EA2A8")
    Public Shared ReadOnly Green As Color = ColorTranslator.FromHtml("#1C5A46")
    Public Shared ReadOnly GreenDeep As Color = ColorTranslator.FromHtml("#14402F")
    Public Shared ReadOnly GreenSoft As Color = ColorTranslator.FromHtml("#E6EFE9")
    Public Shared ReadOnly Amber As Color = ColorTranslator.FromHtml("#8F6520")
    Public Shared ReadOnly AmberSoft As Color = ColorTranslator.FromHtml("#F7EEDB")
    Public Shared ReadOnly Red As Color = ColorTranslator.FromHtml("#9C4432")
    Public Shared ReadOnly RedSoft As Color = ColorTranslator.FromHtml("#F8E9E4")

    Public Shared ReadOnly FontUI As New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
    Public Shared ReadOnly FontUISemi As New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
    Public Shared ReadOnly FontSmall As New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point)
    Public Shared ReadOnly FontCaption As New Font("Segoe UI", 8.0F, FontStyle.Bold, GraphicsUnit.Point)
    Public Shared ReadOnly FontMicro As New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point)
    Public Shared ReadOnly FontH2 As New Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point)
    Public Shared ReadOnly FontH3 As New Font("Segoe UI", 11.0F, FontStyle.Bold, GraphicsUnit.Point)
    Public Shared ReadOnly FontTitle As New Font("Segoe UI", 23.0F, FontStyle.Bold, GraphicsUnit.Point)
    Public Shared ReadOnly FontValue As New Font("Segoe UI", 24.0F, FontStyle.Bold, GraphicsUnit.Point)
    Public Shared ReadOnly FontIcon As New Font("Segoe MDL2 Assets", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
    Public Shared ReadOnly FontIconSmall As New Font("Segoe MDL2 Assets", 9.0F, FontStyle.Regular, GraphicsUnit.Point)

    Public Shared Function RoundedPath(rect As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d = Math.Max(0.0F, Math.Min(radius * 2.0F, Math.Min(rect.Width, rect.Height)))
        If d <= 0.0F Then
            path.AddRectangle(rect)
            Return path
        End If
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Public Shared Function WithAlpha(color As Color, alpha As Integer) As Color
        Return Color.FromArgb(Math.Clamp(alpha, 0, 255), color.R, color.G, color.B)
    End Function

    Public Shared Function Blend(a As Color, b As Color, amount As Double) As Color
        Dim t = Math.Clamp(amount, 0.0, 1.0)
        Return Color.FromArgb(
            CInt(a.R + (b.R - a.R) * t),
            CInt(a.G + (b.G - a.G) * t),
            CInt(a.B + (b.B - a.B) * t))
    End Function
End Class
