Public Class HistoryScreen
    Inherits UserControl

    Private ReadOnly _navigate As Action(Of String)
    Private _grid As DataGridView
    Private _detailTitle As Label
    Private _detailMeta As Label
    Private _detailDate As Label
    Private _detailScore As Label
    Private _detailCaption As Label
    Private _detailReady As Boolean
    Private _searchActive As Boolean = True
    Private Const SearchHint As String = "Cari mata kuliah atau dosen…"

    Public Sub New(navigate As Action(Of String))
        _navigate = navigate
        BackColor = Theme.Canvas
        Dock = DockStyle.Fill
        Margin = New Padding(0)
        BuildUi()
        ShowDetail(0)
    End Sub

    Private Sub BuildUi()
        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 67))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(BuildTableCard(), 0, 0)
        root.Controls.Add(BuildRail(), 1, 0)
        Controls.Add(root)
    End Sub

    Private Function BuildTableCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(0),
            .Margin = New Padding(0, 0, 14, 0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 54))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim header As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 0, 16, 0)
        }
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 220))
        header.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        header.Controls.Add(Ui.Label("Riwayat penilaian", Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        header.Controls.Add(Ui.Label(SampleData.History.Count & " penilaian selesai · Ganjil 2026/2027", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleRight), 1, 0)
        stack.Controls.Add(header, 0, 0)

        Dim toolbar As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0),
            .Padding = New Padding(16, 4, 16, 8)
        }
        toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 292))
        toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        toolbar.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim searchBox As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 8,
            .FillColor = Theme.Soft,
            .BorderColor = Theme.Line,
            .Padding = New Padding(10, 5, 10, 4),
            .Margin = New Padding(0)
        }
        Dim search As New TextBox With {
            .BorderStyle = BorderStyle.None,
            .BackColor = Theme.Soft,
            .ForeColor = Theme.Ink35,
            .Font = Theme.FontUI,
            .Dock = DockStyle.Fill,
            .Text = SearchHint,
            .Margin = New Padding(0)
        }
        AddHandler searchBox.Click, Sub() search.Focus()
        AddHandler search.GotFocus, Sub()
                                         If _searchActive Then
                                             _searchActive = False
                                             search.Text = ""
                                             search.ForeColor = Theme.Ink
                                         End If
                                     End Sub
        AddHandler search.LostFocus, Sub()
                                          If search.Text.Length = 0 Then
                                              _searchActive = True
                                              search.Text = SearchHint
                                              search.ForeColor = Theme.Ink35
                                          End If
                                      End Sub
        searchBox.Controls.Add(search)
        toolbar.Controls.Add(searchBox, 0, 0)

        Dim reset = Ui.Link("Tampilkan semua")
        reset.Anchor = AnchorStyles.Right
        toolbar.Controls.Add(reset, 1, 0)

        stack.Controls.Add(toolbar, 0, 1)

        _grid = New DataGridView With {
            .Dock = DockStyle.Fill,
            .BackgroundColor = Theme.Surface,
            .BorderStyle = BorderStyle.None,
            .GridColor = Theme.LineSoft,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            .RowHeadersVisible = False,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .AllowUserToOrderColumns = False,
            .ReadOnly = True,
            .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .ColumnHeadersHeight = 34,
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            .RowTemplate = New DataGridViewRow With {.Height = 44},
            .EnableHeadersVisualStyles = False,
            .Font = Theme.FontUI,
            .Margin = New Padding(16, 0, 16, 16)
        }
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Surface
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Ink35
        _grid.ColumnHeadersDefaultCellStyle.Font = Theme.FontMicro
        _grid.ColumnHeadersDefaultCellStyle.Padding = New Padding(6, 0, 6, 0)
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Surface
        _grid.DefaultCellStyle.BackColor = Theme.Surface
        _grid.DefaultCellStyle.ForeColor = Theme.Ink
        _grid.DefaultCellStyle.SelectionBackColor = Theme.GreenSoft
        _grid.DefaultCellStyle.SelectionForeColor = Theme.Ink
        _grid.DefaultCellStyle.Padding = New Padding(6, 0, 6, 0)
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Soft
        _grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.GreenSoft

        AddColumn("Mata kuliah", 25)
        AddColumn("Kode", 11)
        AddColumn("Dosen", 18)
        AddColumn("Kelas", 5)
        AddColumn("Dikirim", 17)
        AddColumn("Skor", 6)
        AddColumn("Status", 12)

        For Each entry In SampleData.History
            _grid.Rows.Add(entry.Name, entry.Code, entry.Lecturer, entry.ClassName, entry.Submitted, entry.Score.ToString("0.0"), entry.Status)
        Next

        AddHandler _grid.CellFormatting, Sub(sender As Object, e As DataGridViewCellFormattingEventArgs)
                                             If e.RowIndex < 0 Then Return
                                             If e.ColumnIndex = 5 OrElse e.ColumnIndex = 6 Then
                                                 e.CellStyle.ForeColor = Theme.Green
                                                 e.CellStyle.Font = Theme.FontUISemi
                                             End If
                                         End Sub
        AddHandler _grid.SelectionChanged, Sub()
                                               If _grid.SelectedRows.Count > 0 Then ShowDetail(_grid.SelectedRows(0).Index)
                                           End Sub
        AddHandler search.TextChanged, Sub()
                                             If _searchActive Then Return
                                             ApplyFilter(search.Text)
                                         End Sub
        AddHandler reset.LinkClicked, Sub()
                                          _searchActive = True
                                          search.Text = SearchHint
                                          search.ForeColor = Theme.Ink35
                                          ApplyFilter("")
                                      End Sub

        Dim gridHost As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        gridHost.Controls.Add(_grid)
        stack.Controls.Add(gridHost, 0, 2)
        card.Controls.Add(stack)
        Return card
    End Function

    Private Sub AddColumn(headerText As String, weight As Single)
        Dim column As New DataGridViewTextBoxColumn With {
            .HeaderText = headerText,
            .FillWeight = weight,
            .SortMode = DataGridViewColumnSortMode.NotSortable,
            .MinimumWidth = 46
        }
        _grid.Columns.Add(column)
    End Sub

    Private Sub ApplyFilter(filter As String)
        Dim needle = If(filter Is Nothing, "", filter.Trim())
        _grid.ClearSelection()
        For Each row As DataGridViewRow In _grid.Rows
            If needle.Length = 0 Then
                row.Visible = True
            Else
                Dim haystack = (row.Cells(0).Value?.ToString() & " " & row.Cells(2).Value?.ToString()).ToLowerInvariant()
                row.Visible = haystack.Contains(needle.ToLowerInvariant())
            End If
        Next
        For Each row As DataGridViewRow In _grid.Rows
            If row.Visible Then
                row.Selected = True
                Exit For
            End If
        Next
    End Sub

    Private Function BuildRail() As Control
        Dim rail As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Canvas,
            .Margin = New Padding(0)
        }
        rail.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        rail.RowStyles.Add(New RowStyle(SizeType.Absolute, 300))
        rail.RowStyles.Add(New RowStyle(SizeType.Absolute, 14))
        rail.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        rail.Controls.Add(BuildDetailCard(), 0, 0)
        rail.Controls.Add(BuildInfoCard(), 0, 2)
        Return rail
    End Function

    Private Function BuildDetailCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(16, 12, 16, 12),
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 6,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 1))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 80))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        stack.Controls.Add(Ui.Label("DETAIL PENILAIAN", Theme.FontMicro, Theme.Ink35, ContentAlignment.MiddleLeft), 0, 0)
        _detailTitle = Ui.Label("Algoritma & Struktur Data", Theme.FontH3, Theme.Ink, ContentAlignment.MiddleLeft)
        stack.Controls.Add(_detailTitle, 0, 1)

        Dim metaStack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        metaStack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        metaStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        metaStack.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        _detailMeta = Ui.Label("TI4102 · Kelas A · Dr. Bayu Prakoso, M.T.", Theme.FontSmall, Theme.Ink50, ContentAlignment.TopLeft)
        _detailDate = Ui.Label("Dikirim 12 November 2026", Theme.FontSmall, Theme.Ink35, ContentAlignment.TopLeft)
        metaStack.Controls.Add(_detailMeta, 0, 0)
        metaStack.Controls.Add(_detailDate, 0, 1)
        stack.Controls.Add(metaStack, 0, 2)
        stack.Controls.Add(Ui.Line(Theme.LineSoft), 0, 3)

        Dim scorePanel As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 10,
            .FillColor = Theme.GreenSoft,
            .BorderColor = Color.Empty,
            .Padding = New Padding(12, 8, 12, 8),
            .Margin = New Padding(0, 6, 0, 6)
        }
        Dim scoreGrid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.GreenSoft,
            .Margin = New Padding(0)
        }
        scoreGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        scoreGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 104))
        scoreGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        _detailCaption = Ui.Label("Skor EDOM · 0–100", Theme.FontSmall, Theme.Green, ContentAlignment.MiddleLeft)
        scoreGrid.Controls.Add(_detailCaption, 0, 0)
        _detailScore = Ui.Label("4.6", Theme.FontValue, Theme.Green, ContentAlignment.MiddleRight)
        scoreGrid.Controls.Add(_detailScore, 1, 0)
        scorePanel.Controls.Add(scoreGrid)
        stack.Controls.Add(scorePanel, 0, 4)

        _detailReady = True
        card.Controls.Add(stack)
        Return card
    End Function

    Private Function BuildInfoCard() As Control
        Dim card As New RoundedPanel With {
            .Dock = DockStyle.Fill,
            .CornerRadius = 12,
            .FillColor = Theme.Surface,
            .BorderColor = Theme.LineSoft,
            .Padding = New Padding(16, 12, 16, 12),
            .Margin = New Padding(0)
        }

        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 5,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 38))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 38))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 38))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        stack.Controls.Add(Ui.Label("Tentang riwayat", Theme.FontUISemi, Theme.Ink, ContentAlignment.MiddleLeft), 0, 0)
        stack.Controls.Add(InfoRow("Penilaian yang telah dikirim bersifat final."), 0, 1)
        stack.Controls.Add(InfoRow("Identitas Anda tidak ditampilkan ke dosen."), 0, 2)
        stack.Controls.Add(InfoRow("Riwayat dapat diakses sepanjang semester."), 0, 3)

        Dim note As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Soft,
            .Margin = New Padding(0, 8, 0, 0),
            .Padding = New Padding(10, 0, 10, 0)
        }
        note.Controls.Add(Ui.Label("Butuh bantuan? Buka panduan melalui menu di sidebar.", Theme.FontSmall, Theme.Ink50, ContentAlignment.MiddleLeft))
        stack.Controls.Add(note, 0, 4)
        card.Controls.Add(stack)
        Return card
    End Function

    Private Function InfoRow(text As String) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Surface,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        row.Controls.Add(Ui.Label("·", Theme.FontUI, Theme.Green, ContentAlignment.MiddleLeft), 0, 0)
        row.Controls.Add(Ui.Label(text, Theme.FontSmall, Theme.Ink70, ContentAlignment.MiddleLeft), 1, 0)
        Return row
    End Function

    Private Sub ShowDetail(index As Integer)
        If Not _detailReady Then Return
        If index < 0 OrElse index >= SampleData.History.Count Then Return
        Dim entry = SampleData.History(index)
        _detailTitle.Text = entry.Name
        _detailMeta.Text = entry.Code & " · Kelas " & entry.ClassName & " · " & entry.Lecturer
        _detailDate.Text = "Dikirim " & entry.Submitted
        _detailScore.Text = entry.Score.ToString("0.0")
        _detailCaption.Text = "Skor EDOM · 0–100" & Environment.NewLine & "Predikat: " & entry.Predikat
        If _grid IsNot Nothing AndAlso _grid.SelectedRows.Count = 0 AndAlso _grid.Rows.Count > index Then
            _grid.Rows(index).Selected = True
        End If
    End Sub
End Class
