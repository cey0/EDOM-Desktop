Imports System.Drawing.Imaging
Imports System.Threading

Public Module Program
    <STAThread>
    Public Sub Main(args As String())
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        EdomStore.Initialize()

        Dim screenshotPath = GetArg(args, "--screenshot")
        If Not String.IsNullOrWhiteSpace(screenshotPath) Then
            CaptureScreenshot(screenshotPath, GetArg(args, "--screen"))
            Return
        End If

        Application.Run(New LoginForm())
    End Sub

    Private Sub CaptureScreenshot(path As String, screenName As String)
        Dim form As Form
        If String.IsNullOrWhiteSpace(screenName) OrElse
           String.Equals(screenName, "login", StringComparison.OrdinalIgnoreCase) Then
            form = New LoginForm()
        ElseIf String.Equals(screenName, "preview", StringComparison.OrdinalIgnoreCase) Then
            form = New DesignPreviewForm()
        ElseIf screenName.StartsWith("dosen", StringComparison.OrdinalIgnoreCase) OrElse
               screenName.StartsWith("admin", StringComparison.OrdinalIgnoreCase) Then
            Dim isDosen = screenName.StartsWith("dosen", StringComparison.OrdinalIgnoreCase)
            Dim account = EdomStore.Authenticate(If(isDosen, EdomStore.DefaultDosenUser, EdomStore.DefaultAdminUser), EdomStore.DefaultPassword)
            SampleData.CurrentUser = account
            Dim shell As New RoleShell(account)
            Dim target = screenName.Substring(5).TrimStart("-"c)
            If target.Length > 0 Then shell.ShowScreen(target)
            form = shell
        Else
            Dim main As New MainForm()
            main.ShowScreen(screenName)
            form = main
        End If

        form.StartPosition = FormStartPosition.Manual
        form.Location = New Point(20, 20)
        form.Show()
        form.PerformLayout()
        Application.DoEvents()
        Thread.Sleep(250)
        Application.DoEvents()
        form.Refresh()

        Using bitmap As New Bitmap(form.ClientSize.Width, form.ClientSize.Height)
            form.DrawToBitmap(bitmap, New Rectangle(0, 0, bitmap.Width, bitmap.Height))
            bitmap.Save(path, ImageFormat.Png)
        End Using

        form.Close()
        Application.DoEvents()
    End Sub

    Private Function GetArg(args As String(), name As String) As String
        For i = 0 To args.Length - 2
            If String.Equals(args(i), name, StringComparison.OrdinalIgnoreCase) Then
                Return args(i + 1)
            End If
        Next
        Return ""
    End Function
End Module
