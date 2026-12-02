Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Reflection
Imports Microsoft.VisualBasic.FileIO

Public Class frm_full_log

    Private dgvSalesLog As DataGridView
    Private pnlBottomBar As Panel
    Private lblSummary As Label
    Private lblEmptyState As Label
    Private WithEvents btnRefresh As Button
    Private WithEvents btnExportCsv As Button

    Private Sub frmManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeSalesGrid()
        CenterHeaderTitle()
        LoadSalesLog()
    End Sub

    Private Sub frmManager_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        CenterHeaderTitle()
        CenterEmptyState()
    End Sub

    Private Sub CenterHeaderTitle()
        If lblManagerInfo.Parent IsNot Nothing Then
            lblManagerInfo.Left = (lblManagerInfo.Parent.Width - lblManagerInfo.Width) \ 2
            lblManagerInfo.Top = (lblManagerInfo.Parent.Height - lblManagerInfo.Height) \ 2
        End If
    End Sub

    Private Sub CenterEmptyState()
        If lblEmptyState IsNot Nothing AndAlso dgvSalesLog IsNot Nothing Then
            lblEmptyState.Left = (dgvSalesLog.Width - lblEmptyState.Width) \ 2
            lblEmptyState.Top = (dgvSalesLog.Height - lblEmptyState.Height) \ 2
        End If
    End Sub

    ' --- BUILD CLEAN DATAGRIDVIEW & SUMMARY FOOTER ---
    Private Sub InitializeSalesGrid()
        If dgvSalesLog IsNot Nothing Then Exit Sub

        Dim hostContainer As Control = If(rtbSalesLog.Parent IsNot Nothing, rtbSalesLog.Parent, Me)
        rtbSalesLog.Visible = False

        ' Bottom summary & action bar
        pnlBottomBar = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 50,
            .BackColor = Color.FromArgb(241, 245, 249),
            .Padding = New Padding(16, 8, 16, 8)
        }

        AddHandler pnlBottomBar.Paint, Sub(s, pe)
                                           Using pen As New Pen(Color.FromArgb(203, 213, 225), 1)
                                               pe.Graphics.DrawLine(pen, 0, 0, pnlBottomBar.Width, 0)
                                           End Using
                                       End Sub

        lblSummary = New Label With {
            .Text = "Orders: 0   |   Total Revenue: KES 0.00",
            .AutoSize = True,
            .Left = 16,
            .Top = 15,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(30, 41, 59)
        }

        btnExportCsv = New Button With {
            .Text = "Export CSV",
            .Width = 105,
            .Height = 32,
            .Dock = DockStyle.Right,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.FromArgb(30, 41, 59),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        btnExportCsv.FlatAppearance.BorderSize = 0

        Dim spacer As New Panel With {
            .Dock = DockStyle.Right,
            .Width = 10,
            .BackColor = Color.Transparent
        }

        btnRefresh = New Button With {
            .Text = "Refresh",
            .Width = 90,
            .Height = 32,
            .Dock = DockStyle.Right,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(30, 41, 59),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
        btnRefresh.FlatAppearance.BorderSize = 1

        pnlBottomBar.Controls.Add(lblSummary)
        pnlBottomBar.Controls.Add(btnRefresh)
        pnlBottomBar.Controls.Add(spacer)
        pnlBottomBar.Controls.Add(btnExportCsv)

        ' Sales DataGridView table
        dgvSalesLog = New DataGridView With {
            .Dock = DockStyle.Fill,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .GridColor = Color.FromArgb(226, 232, 240),
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .EnableHeadersVisualStyles = False,
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        }

        ' Enable smooth scrolling via DoubleBuffered
        Dim prop As PropertyInfo = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
        If prop IsNot Nothing Then prop.SetValue(dgvSalesLog, True, Nothing)

        ' Header styling
        dgvSalesLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvSalesLog.ColumnHeadersHeight = 38
        dgvSalesLog.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvSalesLog.ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.FromArgb(30, 41, 59),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .Padding = New Padding(8, 0, 8, 0),
            .Alignment = DataGridViewContentAlignment.MiddleLeft
        }

        ' Row & cell styling
        dgvSalesLog.DefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(30, 41, 59),
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular),
            .SelectionBackColor = Color.FromArgb(224, 242, 254),
            .SelectionForeColor = Color.FromArgb(15, 23, 42),
            .Padding = New Padding(8, 6, 8, 6),
            .WrapMode = DataGridViewTriState.True
        }
        dgvSalesLog.AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.FromArgb(248, 250, 252)
        }

        ' Define columns matching sales_log.csv
        dgvSalesLog.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colDateTime", .HeaderText = "Date & Time", .Width = 145})
        dgvSalesLog.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colOrderType", .HeaderText = "Type", .Width = 85})
        dgvSalesLog.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPayment", .HeaderText = "Payment", .Width = 85})
        dgvSalesLog.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colItems",
            .HeaderText = "Items Ordered",
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            .MinimumWidth = 180
        })
        dgvSalesLog.Columns.Add(CreateMoneyColumn("colSubtotal", "Subtotal (KES)", 105, False))
        dgvSalesLog.Columns.Add(CreateMoneyColumn("colVat", "VAT (KES)", 90, False))
        dgvSalesLog.Columns.Add(CreateMoneyColumn("colDiscount", "Discount (KES)", 105, False))
        dgvSalesLog.Columns.Add(CreateMoneyColumn("colGrandTotal", "Total (KES)", 110, True))

        ' Empty state message
        lblEmptyState = New Label With {
            .Text = "No sales logged yet. Complete an order in Cashier mode to see records here.",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10.5F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .BackColor = Color.White,
            .Visible = False
        }
        dgvSalesLog.Controls.Add(lblEmptyState)

        hostContainer.Controls.Add(pnlBottomBar)
        hostContainer.Controls.Add(dgvSalesLog)

        ' Keep top header bar docked first, and table filling the middle
        If lblManagerInfo.Parent IsNot Nothing AndAlso lblManagerInfo.Parent IsNot hostContainer Then
            lblManagerInfo.Parent.SendToBack()
        Else
            lblManagerInfo.SendToBack()
        End If
        dgvSalesLog.BringToFront()
    End Sub

    Private Function CreateMoneyColumn(colName As String, headerText As String, colWidth As Integer, isBold As Boolean) As DataGridViewTextBoxColumn
        Dim col As New DataGridViewTextBoxColumn With {
            .Name = colName,
            .HeaderText = headerText,
            .Width = colWidth
        }
        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        col.DefaultCellStyle = New DataGridViewCellStyle With {
            .Alignment = DataGridViewContentAlignment.MiddleRight,
            .Font = New Font("Segoe UI", 9.5F, If(isBold, FontStyle.Bold, FontStyle.Regular))
        }
        Return col
    End Function

    ' --- PARSE CSV INTO DATAGRIDVIEW ---
    Private Sub LoadSalesLog()
        dgvSalesLog.Rows.Clear()
        Dim totalOrders As Integer = 0
        Dim totalRevenue As Decimal = 0D

        If File.Exists(AppPaths.SalesLog) Then
            Try
                Using parser As New TextFieldParser(AppPaths.SalesLog)
                    parser.TextFieldType = FieldType.Delimited
                    parser.SetDelimiters(",")
                    parser.HasFieldsEnclosedInQuotes = True

                    ' Skip header row
                    If Not parser.EndOfData Then
                        parser.ReadFields()
                    End If

                    While Not parser.EndOfData
                        Dim fields As String() = parser.ReadFields()
                        If fields IsNot Nothing AndAlso fields.Length >= 8 Then
                            Dim subVal As Decimal = ParseDecimal(fields(4))
                            Dim vatVal As Decimal = ParseDecimal(fields(5))
                            Dim discVal As Decimal = ParseDecimal(fields(6))
                            Dim grandVal As Decimal = ParseDecimal(fields(7))

                            ' Insert at index 0 so newest transactions appear at the top
                            dgvSalesLog.Rows.Insert(0,
                                fields(0),
                                fields(1),
                                fields(2),
                                fields(3),
                                subVal.ToString("N2"),
                                vatVal.ToString("N2"),
                                discVal.ToString("N2"),
                                grandVal.ToString("N2")
                            )

                            totalOrders += 1
                            totalRevenue += grandVal
                        End If
                    End While
                End Using
            Catch ex As Exception
                MessageBox.Show($"Could not read sales log: {ex.Message}",
                                "CSV Read Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If

        lblSummary.Text = $"Orders: {totalOrders}   |   Total Revenue: KES {totalRevenue:N2}"
        lblEmptyState.Visible = (totalOrders = 0)
        CenterEmptyState()
        dgvSalesLog.ClearSelection()
    End Sub

    Private Function ParseDecimal(raw As String) As Decimal
        Dim result As Decimal = 0D
        Decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, result)
        Return result
    End Function

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadSalesLog()
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
        If Not File.Exists(AppPaths.SalesLog) OrElse dgvSalesLog.Rows.Count = 0 Then
            MessageBox.Show("There are no sales records to export yet.", "Export CSV",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            Using sfd As New SaveFileDialog()
                sfd.Filter = "CSV Files (*.csv)|*.csv"
                sfd.FileName = $"JavaHouse_Sales_{DateTime.Now:yyyyMMdd_HHmmss}.csv"

                If sfd.ShowDialog() = DialogResult.OK Then
                    File.Copy(AppPaths.SalesLog, sfd.FileName, True)
                    MessageBox.Show("Sales log exported successfully!", "Export Complete",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show($"Could not export CSV: {ex.Message}", "Export Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub rtbSalesLog_TextChanged(sender As Object, e As EventArgs) Handles rtbSalesLog.TextChanged

    End Sub
End Class