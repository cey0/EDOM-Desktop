<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm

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
        ' MainForm
        '
        Me.BackColor = Theme.Canvas
        Me.Size = New Size(1340, 860)
        Me.Font = Theme.FontUI
        Me.MinimumSize = New Size(1180, 760)
        Me.Name = "MainForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "EDOM · Evaluasi Dosen oleh Mahasiswa"
        Me.DoubleBuffered = True

        ' Layout aplikasi dibangun lewat kode; panggilan ini membuat pratinjau
        ' desain di Visual Studio menampilkan isi form yang sebenarnya.
        PrepareDesignTimeData()
        BuildChrome()

        Me.ResumeLayout(False)
    End Sub

    ''' Saat form dibuka di designer, isi database dimuat lebih dulu agar
    ''' pratinjau menampilkan data seperti saat aplikasi berjalan.
    Private Shared Sub PrepareDesignTimeData()
        If ComponentModel.LicenseManager.UsageMode <> ComponentModel.LicenseUsageMode.Designtime Then Return
        Try
            EdomStore.Initialize()
        Catch
            ' Pratinjau desain tetap tampil walau database tidak dapat dibuka.
        End Try
    End Sub
End Class
