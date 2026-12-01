<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing Then
                ' Seluruh kontrol dibuat di kode dan dibuang bersama form.
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        ' LoginForm
        '
        Me.BackColor = Theme.Surface
        Me.ClientSize = New Size(1000, 620)
        Me.Font = Theme.FontUI
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = True
        Me.Name = "LoginForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Masuk · EDOM"

        BuildUi()
        AddHandler Shown, Sub() _nim.InputBox.Focus()

        Me.ResumeLayout(False)
    End Sub
End Class
