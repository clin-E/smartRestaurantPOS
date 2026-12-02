<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_RoleSelect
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
        lblPrompt = New Label()
        picCashier = New PictureBox()
        lblCashier = New Label()
        picManager = New PictureBox()
        lblManager = New Label()
        CType(picCashier, ComponentModel.ISupportInitialize).BeginInit()
        CType(picManager, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblPrompt
        ' 
        lblPrompt.AutoSize = True
        lblPrompt.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPrompt.Location = New Point(181, 38)
        lblPrompt.Name = "lblPrompt"
        lblPrompt.Size = New Size(133, 21)
        lblPrompt.TabIndex = 0
        lblPrompt.Text = "Select Your Role"
        ' 
        ' picCashier
        ' 
        picCashier.Cursor = Cursors.Hand
        picCashier.Location = New Point(85, 85)
        picCashier.Name = "picCashier"
        picCashier.Size = New Size(130, 130)
        picCashier.TabIndex = 1
        picCashier.TabStop = False
        ' 
        ' lblCashier
        ' 
        lblCashier.Cursor = Cursors.Hand
        lblCashier.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCashier.Location = New Point(85, 222)
        lblCashier.Name = "lblCashier"
        lblCashier.Size = New Size(130, 30)
        lblCashier.TabIndex = 2
        lblCashier.Text = "Cashier"
        lblCashier.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' picManager
        ' 
        picManager.Cursor = Cursors.Hand
        picManager.Location = New Point(285, 85)
        picManager.Name = "picManager"
        picManager.Size = New Size(130, 130)
        picManager.TabIndex = 3
        picManager.TabStop = False
        ' 
        ' lblManager
        ' 
        lblManager.Cursor = Cursors.Hand
        lblManager.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblManager.Location = New Point(285, 222)
        lblManager.Name = "lblManager"
        lblManager.Size = New Size(130, 30)
        lblManager.TabIndex = 4
        lblManager.Text = "Manager"
        lblManager.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmRoleSelect
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(504, 311)
        Controls.Add(lblManager)
        Controls.Add(picManager)
        Controls.Add(lblCashier)
        Controls.Add(picCashier)
        Controls.Add(lblPrompt)
        Name = "frmRoleSelect"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Smart Restaurant POS - Select Role"
        CType(picCashier, ComponentModel.ISupportInitialize).EndInit()
        CType(picManager, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblPrompt As Label
    Friend WithEvents picCashier As PictureBox
    Friend WithEvents lblCashier As Label
    Friend WithEvents picManager As PictureBox
    Friend WithEvents lblManager As Label
End Class
