Public Module Ui
    Public Function Label(text As String, font As Font, color As Color, Optional align As ContentAlignment = ContentAlignment.MiddleLeft) As Label
        Return New Label With {
            .Text = text,
            .Font = font,
            .ForeColor = color,
            .BackColor = Color.Transparent,
            .AutoSize = False,
            .Dock = DockStyle.Fill,
            .TextAlign = align,
            .UseMnemonic = False,
            .Margin = New Padding(0)
        }
    End Function

    Public Function Link(text As String) As LinkLabel
        Return New LinkLabel With {
            .Text = text,
            .Font = Theme.FontSmall,
            .LinkColor = Theme.Green,
            .ActiveLinkColor = Theme.GreenDeep,
            .VisitedLinkColor = Theme.Green,
            .BackColor = Color.Transparent,
            .AutoSize = True,
            .UseMnemonic = False,
            .Margin = New Padding(0)
        }
    End Function

    Public Function Line(color As Color) As Panel
        Return New Panel With {
            .BackColor = color,
            .Height = 1,
            .Dock = DockStyle.Bottom,
            .Margin = New Padding(0)
        }
    End Function

    Public Function Spacer(height As Integer) As Panel
        Return New Panel With {
            .Height = height,
            .Dock = DockStyle.Top,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
    End Function
End Module
