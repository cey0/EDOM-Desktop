<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DesignPreviewForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DesignPreviewForm))
        Root = New TableLayoutPanel()
        HeaderPanel = New Panel()
        HeaderSubtitle = New Label()
        HeaderTitle = New Label()
        Tabs = New TabControl()
        TabLogin = New TabPage()
        PicLogin = New PictureBox()
        TabBeranda = New TabPage()
        PicBeranda = New PictureBox()
        TabPenilaian = New TabPage()
        PicPenilaian = New PictureBox()
        TabTinjau = New TabPage()
        PicTinjau = New PictureBox()
        TabTerkirim = New TabPage()
        PicTerkirim = New PictureBox()
        TabRiwayat = New TabPage()
        PicRiwayat = New PictureBox()
        FooterNote = New Label()
        Root.SuspendLayout()
        HeaderPanel.SuspendLayout()
        Tabs.SuspendLayout()
        TabLogin.SuspendLayout()
        CType(PicLogin, ComponentModel.ISupportInitialize).BeginInit()
        TabBeranda.SuspendLayout()
        CType(PicBeranda, ComponentModel.ISupportInitialize).BeginInit()
        TabPenilaian.SuspendLayout()
        CType(PicPenilaian, ComponentModel.ISupportInitialize).BeginInit()
        TabTinjau.SuspendLayout()
        CType(PicTinjau, ComponentModel.ISupportInitialize).BeginInit()
        TabTerkirim.SuspendLayout()
        CType(PicTerkirim, ComponentModel.ISupportInitialize).BeginInit()
        TabRiwayat.SuspendLayout()
        CType(PicRiwayat, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Root
        ' 
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        Root.Controls.Add(HeaderPanel, 0, 0)
        Root.Controls.Add(Tabs, 0, 1)
        Root.Controls.Add(FooterNote, 0, 2)
        Root.Dock = DockStyle.Fill
        Root.Location = New Point(0, 0)
        Root.Margin = New Padding(0)
        Root.Name = "Root"
        Root.RowCount = 3
        Root.RowStyles.Add(New RowStyle(SizeType.Absolute, 58F))
        Root.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        Root.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        Root.Size = New Size(1360, 900)
        Root.TabIndex = 0
        ' 
        ' HeaderPanel
        ' 
        HeaderPanel.BackColor = Color.FromArgb(CByte(21), CByte(63), CByte(52))
        HeaderPanel.Controls.Add(HeaderSubtitle)
        HeaderPanel.Controls.Add(HeaderTitle)
        HeaderPanel.Dock = DockStyle.Fill
        HeaderPanel.Location = New Point(0, 0)
        HeaderPanel.Margin = New Padding(0)
        HeaderPanel.Name = "HeaderPanel"
        HeaderPanel.Size = New Size(1360, 58)
        HeaderPanel.TabIndex = 0
        ' 
        ' HeaderSubtitle
        ' 
        HeaderSubtitle.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        HeaderSubtitle.ForeColor = Color.FromArgb(CByte(196), CByte(220), CByte(210))
        HeaderSubtitle.Location = New Point(20, 33)
        HeaderSubtitle.Margin = New Padding(0)
        HeaderSubtitle.Name = "HeaderSubtitle"
        HeaderSubtitle.Size = New Size(1100, 18)
        HeaderSubtitle.TabIndex = 1
        HeaderSubtitle.Text = "Tampilan referensi tiap layar. UI asli dibangun lewat kode (code-first); form ini untuk preview desain."
        HeaderSubtitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' HeaderTitle
        ' 
        HeaderTitle.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        HeaderTitle.ForeColor = Color.White
        HeaderTitle.Location = New Point(18, 7)
        HeaderTitle.Margin = New Padding(0)
        HeaderTitle.Name = "HeaderTitle"
        HeaderTitle.Size = New Size(600, 25)
        HeaderTitle.TabIndex = 0
        HeaderTitle.Text = "EDOM  ·  Preview Desain"
        HeaderTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Tabs
        ' 
        Tabs.Controls.Add(TabLogin)
        Tabs.Controls.Add(TabBeranda)
        Tabs.Controls.Add(TabPenilaian)
        Tabs.Controls.Add(TabTinjau)
        Tabs.Controls.Add(TabTerkirim)
        Tabs.Controls.Add(TabRiwayat)
        Tabs.Dock = DockStyle.Fill
        Tabs.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Tabs.Location = New Point(0, 58)
        Tabs.Margin = New Padding(0)
        Tabs.Name = "Tabs"
        Tabs.Padding = New Point(14, 4)
        Tabs.SelectedIndex = 0
        Tabs.Size = New Size(1360, 812)
        Tabs.TabIndex = 1
        ' 
        ' TabLogin
        ' 
        TabLogin.BackColor = Color.White
        TabLogin.Controls.Add(PicLogin)
        TabLogin.Location = New Point(4, 28)
        TabLogin.Margin = New Padding(0)
        TabLogin.Name = "TabLogin"
        TabLogin.Padding = New Padding(8)
        TabLogin.Size = New Size(1352, 780)
        TabLogin.TabIndex = 0
        TabLogin.Text = "Masuk"
        ' 
        ' PicLogin
        ' 
        PicLogin.BackColor = Color.White
        PicLogin.Dock = DockStyle.Fill
        PicLogin.Image = CType(resources.GetObject("PicLogin.Image"), Image)
        PicLogin.Location = New Point(8, 8)
        PicLogin.Margin = New Padding(0)
        PicLogin.Name = "PicLogin"
        PicLogin.Size = New Size(1336, 764)
        PicLogin.SizeMode = PictureBoxSizeMode.Zoom
        PicLogin.TabIndex = 0
        PicLogin.TabStop = False
        ' 
        ' TabBeranda
        ' 
        TabBeranda.BackColor = Color.White
        TabBeranda.Controls.Add(PicBeranda)
        TabBeranda.Location = New Point(4, 28)
        TabBeranda.Margin = New Padding(0)
        TabBeranda.Name = "TabBeranda"
        TabBeranda.Padding = New Padding(8)
        TabBeranda.Size = New Size(1352, 780)
        TabBeranda.TabIndex = 1
        TabBeranda.Text = "Beranda"
        ' 
        ' PicBeranda
        ' 
        PicBeranda.BackColor = Color.White
        PicBeranda.Dock = DockStyle.Fill
        PicBeranda.Image = CType(resources.GetObject("PicBeranda.Image"), Image)
        PicBeranda.Location = New Point(8, 8)
        PicBeranda.Margin = New Padding(0)
        PicBeranda.Name = "PicBeranda"
        PicBeranda.Size = New Size(1336, 764)
        PicBeranda.SizeMode = PictureBoxSizeMode.Zoom
        PicBeranda.TabIndex = 0
        PicBeranda.TabStop = False
        ' 
        ' TabPenilaian
        ' 
        TabPenilaian.BackColor = Color.White
        TabPenilaian.Controls.Add(PicPenilaian)
        TabPenilaian.Location = New Point(4, 28)
        TabPenilaian.Margin = New Padding(0)
        TabPenilaian.Name = "TabPenilaian"
        TabPenilaian.Padding = New Padding(8)
        TabPenilaian.Size = New Size(1352, 780)
        TabPenilaian.TabIndex = 2
        TabPenilaian.Text = "Penilaian"
        ' 
        ' PicPenilaian
        ' 
        PicPenilaian.BackColor = Color.White
        PicPenilaian.Dock = DockStyle.Fill
        PicPenilaian.Image = CType(resources.GetObject("PicPenilaian.Image"), Image)
        PicPenilaian.Location = New Point(8, 8)
        PicPenilaian.Margin = New Padding(0)
        PicPenilaian.Name = "PicPenilaian"
        PicPenilaian.Size = New Size(1336, 764)
        PicPenilaian.SizeMode = PictureBoxSizeMode.Zoom
        PicPenilaian.TabIndex = 0
        PicPenilaian.TabStop = False
        ' 
        ' TabTinjau
        ' 
        TabTinjau.BackColor = Color.White
        TabTinjau.Controls.Add(PicTinjau)
        TabTinjau.Location = New Point(4, 28)
        TabTinjau.Margin = New Padding(0)
        TabTinjau.Name = "TabTinjau"
        TabTinjau.Padding = New Padding(8)
        TabTinjau.Size = New Size(1352, 780)
        TabTinjau.TabIndex = 3
        TabTinjau.Text = "Tinjau"
        ' 
        ' PicTinjau
        ' 
        PicTinjau.BackColor = Color.White
        PicTinjau.Dock = DockStyle.Fill
        PicTinjau.Image = CType(resources.GetObject("PicTinjau.Image"), Image)
        PicTinjau.Location = New Point(8, 8)
        PicTinjau.Margin = New Padding(0)
        PicTinjau.Name = "PicTinjau"
        PicTinjau.Size = New Size(1336, 764)
        PicTinjau.SizeMode = PictureBoxSizeMode.Zoom
        PicTinjau.TabIndex = 0
        PicTinjau.TabStop = False
        ' 
        ' TabTerkirim
        ' 
        TabTerkirim.BackColor = Color.White
        TabTerkirim.Controls.Add(PicTerkirim)
        TabTerkirim.Location = New Point(4, 28)
        TabTerkirim.Margin = New Padding(0)
        TabTerkirim.Name = "TabTerkirim"
        TabTerkirim.Padding = New Padding(8)
        TabTerkirim.Size = New Size(1352, 780)
        TabTerkirim.TabIndex = 4
        TabTerkirim.Text = "Terkirim"
        ' 
        ' PicTerkirim
        ' 
        PicTerkirim.BackColor = Color.White
        PicTerkirim.Dock = DockStyle.Fill
        PicTerkirim.Image = CType(resources.GetObject("PicTerkirim.Image"), Image)
        PicTerkirim.Location = New Point(8, 8)
        PicTerkirim.Margin = New Padding(0)
        PicTerkirim.Name = "PicTerkirim"
        PicTerkirim.Size = New Size(1336, 764)
        PicTerkirim.SizeMode = PictureBoxSizeMode.Zoom
        PicTerkirim.TabIndex = 0
        PicTerkirim.TabStop = False
        ' 
        ' TabRiwayat
        ' 
        TabRiwayat.BackColor = Color.White
        TabRiwayat.Controls.Add(PicRiwayat)
        TabRiwayat.Location = New Point(4, 28)
        TabRiwayat.Margin = New Padding(0)
        TabRiwayat.Name = "TabRiwayat"
        TabRiwayat.Padding = New Padding(8)
        TabRiwayat.Size = New Size(1352, 780)
        TabRiwayat.TabIndex = 5
        TabRiwayat.Text = "Riwayat"
        ' 
        ' PicRiwayat
        ' 
        PicRiwayat.BackColor = Color.White
        PicRiwayat.Dock = DockStyle.Fill
        PicRiwayat.Image = CType(resources.GetObject("PicRiwayat.Image"), Image)
        PicRiwayat.Location = New Point(8, 8)
        PicRiwayat.Margin = New Padding(0)
        PicRiwayat.Name = "PicRiwayat"
        PicRiwayat.Size = New Size(1336, 764)
        PicRiwayat.SizeMode = PictureBoxSizeMode.Zoom
        PicRiwayat.TabIndex = 0
        PicRiwayat.TabStop = False
        ' 
        ' FooterNote
        ' 
        FooterNote.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(244))
        FooterNote.Dock = DockStyle.Fill
        FooterNote.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FooterNote.ForeColor = Color.FromArgb(CByte(110), CByte(120), CByte(114))
        FooterNote.Location = New Point(0, 870)
        FooterNote.Margin = New Padding(0)
        FooterNote.Name = "FooterNote"
        FooterNote.Padding = New Padding(14, 0, 14, 0)
        FooterNote.Size = New Size(1360, 30)
        FooterNote.TabIndex = 2
        FooterNote.Text = "Preview statis: untuk mengubah layout, edit file layar .vb. Navigasi dan data aktif hanya ada saat aplikasi dijalankan."
        FooterNote.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' DesignPreviewForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1360, 900)
        Controls.Add(Root)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MinimumSize = New Size(1100, 720)
        Name = "DesignPreviewForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EDOM  ·  Preview Desain"
        Root.ResumeLayout(False)
        HeaderPanel.ResumeLayout(False)
        Tabs.ResumeLayout(False)
        TabLogin.ResumeLayout(False)
        CType(PicLogin, ComponentModel.ISupportInitialize).EndInit()
        TabBeranda.ResumeLayout(False)
        CType(PicBeranda, ComponentModel.ISupportInitialize).EndInit()
        TabPenilaian.ResumeLayout(False)
        CType(PicPenilaian, ComponentModel.ISupportInitialize).EndInit()
        TabTinjau.ResumeLayout(False)
        CType(PicTinjau, ComponentModel.ISupportInitialize).EndInit()
        TabTerkirim.ResumeLayout(False)
        CType(PicTerkirim, ComponentModel.ISupportInitialize).EndInit()
        TabRiwayat.ResumeLayout(False)
        CType(PicRiwayat, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Root As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents HeaderPanel As System.Windows.Forms.Panel
    Friend WithEvents HeaderTitle As System.Windows.Forms.Label
    Friend WithEvents HeaderSubtitle As System.Windows.Forms.Label
    Friend WithEvents Tabs As System.Windows.Forms.TabControl
    Friend WithEvents TabLogin As System.Windows.Forms.TabPage
    Friend WithEvents PicLogin As System.Windows.Forms.PictureBox
    Friend WithEvents TabBeranda As System.Windows.Forms.TabPage
    Friend WithEvents PicBeranda As System.Windows.Forms.PictureBox
    Friend WithEvents TabPenilaian As System.Windows.Forms.TabPage
    Friend WithEvents PicPenilaian As System.Windows.Forms.PictureBox
    Friend WithEvents TabTinjau As System.Windows.Forms.TabPage
    Friend WithEvents PicTinjau As System.Windows.Forms.PictureBox
    Friend WithEvents TabTerkirim As System.Windows.Forms.TabPage
    Friend WithEvents PicTerkirim As System.Windows.Forms.PictureBox
    Friend WithEvents TabRiwayat As System.Windows.Forms.TabPage
    Friend WithEvents PicRiwayat As System.Windows.Forms.PictureBox
    Friend WithEvents FooterNote As System.Windows.Forms.Label
End Class
