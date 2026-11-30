<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManager
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        dgvOrdersCsv = New DataGridView()
        pnlTopBar = New Panel()
        btnBack = New Button()
        lblManagerInfo = New Label()
        CType(dgvOrdersCsv, ComponentModel.ISupportInitialize).BeginInit()
        pnlTopBar.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvOrdersCsv
        ' 
        dgvOrdersCsv.AllowUserToAddRows = False
        dgvOrdersCsv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvOrdersCsv.Dock = DockStyle.Fill
        dgvOrdersCsv.Location = New Point(0, 0)
        dgvOrdersCsv.Name = "dgvOrdersCsv"
        dgvOrdersCsv.ReadOnly = True
        dgvOrdersCsv.Size = New Size(784, 461)
        dgvOrdersCsv.TabIndex = 1
        ' 
        ' pnlTopBar
        ' 
        pnlTopBar.Controls.Add(lblManagerInfo)
        pnlTopBar.Controls.Add(btnBack)
        pnlTopBar.Dock = DockStyle.Top
        pnlTopBar.Location = New Point(0, 0)
        pnlTopBar.Name = "pnlTopBar"
        pnlTopBar.Size = New Size(784, 45)
        pnlTopBar.TabIndex = 2
        ' 
        ' btnBack
        ' 
        btnBack.FlatAppearance.BorderSize = 0
        btnBack.FlatAppearance.MouseDownBackColor = Color.Transparent
        btnBack.FlatAppearance.MouseOverBackColor = Color.Transparent
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(12, 7)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(42, 28)
        btnBack.TabIndex = 0
        btnBack.Text = "←"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' lblManagerInfo
        ' 
        lblManagerInfo.AutoSize = True
        lblManagerInfo.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblManagerInfo.Location = New Point(300, 12)
        lblManagerInfo.Name = "lblManagerInfo"
        lblManagerInfo.Size = New Size(178, 20)
        lblManagerInfo.TabIndex = 2
        lblManagerInfo.Text = "Manager Database View"
        ' 
        ' frmManager
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(784, 461)
        Controls.Add(pnlTopBar)
        Controls.Add(dgvOrdersCsv)
        Name = "frmManager"
        Text = "Manager Portal - CSV Database"
        CType(dgvOrdersCsv, ComponentModel.ISupportInitialize).EndInit()
        pnlTopBar.ResumeLayout(False)
        pnlTopBar.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents dgvOrdersCsv As DataGridView
    Friend WithEvents pnlTopBar As Panel
    Friend WithEvents btnBack As Button
    Friend WithEvents lblManagerInfo As Label
End Class
