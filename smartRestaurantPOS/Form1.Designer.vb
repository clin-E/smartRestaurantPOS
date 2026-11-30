<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        grpMenu = New GroupBox()
        numSoda = New NumericUpDown()
        numChicken = New NumericUpDown()
        numFries = New NumericUpDown()
        numBurger = New NumericUpDown()
        chkSoda = New CheckBox()
        chkChicken = New CheckBox()
        chkFries = New CheckBox()
        chkBurger = New CheckBox()
        grpPayment = New GroupBox()
        btnSaveReceipt = New Button()
        btnClear = New Button()
        btnCheckout = New Button()
        lblChange = New Label()
        lblTotal = New Label()
        lblDiscount = New Label()
        lblVat = New Label()
        lblSubtotal = New Label()
        txtCash = New TextBox()
        Label3 = New Label()
        txtPromo = New TextBox()
        Label2 = New Label()
        cboPayment = New ComboBox()
        Label1 = New Label()
        rdoTakeaway = New RadioButton()
        rdoDineIn = New RadioButton()
        grpReceipt = New GroupBox()
        rtbReceipt = New RichTextBox()
        lblClock = New Label()
        tmrClock = New Timer(components)
        btnBack = New Button()
        grpMenu.SuspendLayout()
        CType(numSoda, ComponentModel.ISupportInitialize).BeginInit()
        CType(numChicken, ComponentModel.ISupportInitialize).BeginInit()
        CType(numFries, ComponentModel.ISupportInitialize).BeginInit()
        CType(numBurger, ComponentModel.ISupportInitialize).BeginInit()
        grpPayment.SuspendLayout()
        grpReceipt.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpMenu
        ' 
        grpMenu.Controls.Add(numSoda)
        grpMenu.Controls.Add(numChicken)
        grpMenu.Controls.Add(numFries)
        grpMenu.Controls.Add(numBurger)
        grpMenu.Controls.Add(chkSoda)
        grpMenu.Controls.Add(chkChicken)
        grpMenu.Controls.Add(chkFries)
        grpMenu.Controls.Add(chkBurger)
        grpMenu.Location = New Point(20, 40)
        grpMenu.Name = "grpMenu"
        grpMenu.Size = New Size(254, 464)
        grpMenu.TabIndex = 0
        grpMenu.TabStop = False
        grpMenu.Text = "Menu Items"
        ' 
        ' numSoda
        ' 
        numSoda.Enabled = False
        numSoda.Location = New Point(183, 122)
        numSoda.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        numSoda.Name = "numSoda"
        numSoda.Size = New Size(65, 23)
        numSoda.TabIndex = 7
        ' 
        ' numChicken
        ' 
        numChicken.Enabled = False
        numChicken.Location = New Point(183, 93)
        numChicken.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        numChicken.Name = "numChicken"
        numChicken.Size = New Size(65, 23)
        numChicken.TabIndex = 6
        ' 
        ' numFries
        ' 
        numFries.Enabled = False
        numFries.Location = New Point(183, 64)
        numFries.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        numFries.Name = "numFries"
        numFries.Size = New Size(65, 23)
        numFries.TabIndex = 5
        ' 
        ' numBurger
        ' 
        numBurger.Enabled = False
        numBurger.Location = New Point(183, 31)
        numBurger.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        numBurger.Name = "numBurger"
        numBurger.Size = New Size(65, 23)
        numBurger.TabIndex = 4
        ' 
        ' chkSoda
        ' 
        chkSoda.AutoSize = True
        chkSoda.Location = New Point(8, 126)
        chkSoda.Name = "chkSoda"
        chkSoda.Size = New Size(103, 19)
        chkSoda.TabIndex = 3
        chkSoda.Text = "Soda - KES 120"
        chkSoda.UseVisualStyleBackColor = True
        ' 
        ' chkChicken
        ' 
        chkChicken.AutoSize = True
        chkChicken.Location = New Point(8, 94)
        chkChicken.Name = "chkChicken"
        chkChicken.Size = New Size(157, 19)
        chkChicken.TabIndex = 2
        chkChicken.Text = "Grilled Chicken - KES 650"
        chkChicken.UseVisualStyleBackColor = True
        ' 
        ' chkFries
        ' 
        chkFries.AutoSize = True
        chkFries.Location = New Point(8, 65)
        chkFries.Name = "chkFries"
        chkFries.Size = New Size(101, 19)
        chkFries.TabIndex = 1
        chkFries.Text = "Fries - KES 200"
        chkFries.UseVisualStyleBackColor = True
        ' 
        ' chkBurger
        ' 
        chkBurger.AutoSize = True
        chkBurger.Location = New Point(8, 35)
        chkBurger.Name = "chkBurger"
        chkBurger.Size = New Size(112, 19)
        chkBurger.TabIndex = 0
        chkBurger.Text = "Burger - KES 450"
        chkBurger.UseVisualStyleBackColor = True
        ' 
        ' grpPayment
        ' 
        grpPayment.Controls.Add(btnSaveReceipt)
        grpPayment.Controls.Add(btnClear)
        grpPayment.Controls.Add(btnCheckout)
        grpPayment.Controls.Add(lblChange)
        grpPayment.Controls.Add(lblTotal)
        grpPayment.Controls.Add(lblDiscount)
        grpPayment.Controls.Add(lblVat)
        grpPayment.Controls.Add(lblSubtotal)
        grpPayment.Controls.Add(txtCash)
        grpPayment.Controls.Add(Label3)
        grpPayment.Controls.Add(txtPromo)
        grpPayment.Controls.Add(Label2)
        grpPayment.Controls.Add(cboPayment)
        grpPayment.Controls.Add(Label1)
        grpPayment.Controls.Add(rdoTakeaway)
        grpPayment.Controls.Add(rdoDineIn)
        grpPayment.Location = New Point(332, 40)
        grpPayment.Name = "grpPayment"
        grpPayment.Size = New Size(223, 464)
        grpPayment.TabIndex = 1
        grpPayment.TabStop = False
        grpPayment.Text = "Order && Payment"
        ' 
        ' btnSaveReceipt
        ' 
        btnSaveReceipt.Enabled = False
        btnSaveReceipt.Location = New Point(17, 435)
        btnSaveReceipt.Name = "btnSaveReceipt"
        btnSaveReceipt.Size = New Size(128, 23)
        btnSaveReceipt.TabIndex = 15
        btnSaveReceipt.Text = "Save Receipt (.txt)"
        btnSaveReceipt.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(17, 405)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 23)
        btnClear.TabIndex = 14
        btnClear.Text = "Clear Order"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnCheckout
        ' 
        btnCheckout.Enabled = False
        btnCheckout.Location = New Point(16, 376)
        btnCheckout.Name = "btnCheckout"
        btnCheckout.Size = New Size(75, 23)
        btnCheckout.TabIndex = 13
        btnCheckout.Text = "Checkout"
        btnCheckout.UseVisualStyleBackColor = True
        ' 
        ' lblChange
        ' 
        lblChange.AutoSize = True
        lblChange.Location = New Point(62, 346)
        lblChange.Name = "lblChange"
        lblChange.Size = New Size(97, 15)
        lblChange.TabIndex = 12
        lblChange.Text = "Change: KES 0.00"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblTotal.Location = New Point(62, 320)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(125, 15)
        lblTotal.TabIndex = 11
        lblTotal.Text = "Grand Total: KES 0.00"
        ' 
        ' lblDiscount
        ' 
        lblDiscount.AutoSize = True
        lblDiscount.Location = New Point(62, 288)
        lblDiscount.Name = "lblDiscount"
        lblDiscount.Size = New Size(103, 15)
        lblDiscount.TabIndex = 10
        lblDiscount.Text = "Discount: KES 0.00"
        ' 
        ' lblVat
        ' 
        lblVat.AutoSize = True
        lblVat.Location = New Point(62, 263)
        lblVat.Name = "lblVat"
        lblVat.Size = New Size(109, 15)
        lblVat.TabIndex = 9
        lblVat.Text = "VAT (16%): KES 0.00"
        ' 
        ' lblSubtotal
        ' 
        lblSubtotal.AutoSize = True
        lblSubtotal.Location = New Point(62, 237)
        lblSubtotal.Name = "lblSubtotal"
        lblSubtotal.Size = New Size(100, 15)
        lblSubtotal.TabIndex = 8
        lblSubtotal.Text = "Subtotal: KES 0.00"
        ' 
        ' txtCash
        ' 
        txtCash.Location = New Point(151, 198)
        txtCash.Name = "txtCash"
        txtCash.Size = New Size(35, 23)
        txtCash.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(21, 201)
        Label3.Name = "Label3"
        Label3.Size = New Size(124, 15)
        Label3.TabIndex = 6
        Label3.Text = "Cash Tendered (KES) : "
        ' 
        ' txtPromo
        ' 
        txtPromo.Location = New Point(39, 166)
        txtPromo.Name = "txtPromo"
        txtPromo.Size = New Size(121, 23)
        txtPromo.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(17, 139)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 15)
        Label2.TabIndex = 4
        Label2.Text = "Promo Code (SAVE10) :"
        ' 
        ' cboPayment
        ' 
        cboPayment.DropDownStyle = ComboBoxStyle.DropDownList
        cboPayment.FormattingEnabled = True
        cboPayment.Items.AddRange(New Object() {"Cash", "M-pesa", "Card"})
        cboPayment.Location = New Point(128, 98)
        cboPayment.Name = "cboPayment"
        cboPayment.Size = New Size(58, 23)
        cboPayment.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(17, 101)
        Label1.Name = "Label1"
        Label1.Size = New Size(105, 15)
        Label1.TabIndex = 2
        Label1.Text = "Payment Method :"
        ' 
        ' rdoTakeaway
        ' 
        rdoTakeaway.AutoSize = True
        rdoTakeaway.Location = New Point(16, 65)
        rdoTakeaway.Name = "rdoTakeaway"
        rdoTakeaway.Size = New Size(129, 19)
        rdoTakeaway.TabIndex = 1
        rdoTakeaway.TabStop = True
        rdoTakeaway.Text = "Takeaway (+KES 50)"
        rdoTakeaway.UseVisualStyleBackColor = True
        ' 
        ' rdoDineIn
        ' 
        rdoDineIn.AutoSize = True
        rdoDineIn.Checked = True
        rdoDineIn.Location = New Point(17, 38)
        rdoDineIn.Name = "rdoDineIn"
        rdoDineIn.Size = New Size(64, 19)
        rdoDineIn.TabIndex = 0
        rdoDineIn.TabStop = True
        rdoDineIn.Text = "Dine-In"
        rdoDineIn.UseVisualStyleBackColor = True
        ' 
        ' grpReceipt
        ' 
        grpReceipt.Controls.Add(rtbReceipt)
        grpReceipt.Location = New Point(621, 40)
        grpReceipt.Name = "grpReceipt"
        grpReceipt.Size = New Size(231, 464)
        grpReceipt.TabIndex = 2
        grpReceipt.TabStop = False
        grpReceipt.Text = "Itemized Receipt"
        ' 
        ' rtbReceipt
        ' 
        rtbReceipt.Dock = DockStyle.Fill
        rtbReceipt.Font = New Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rtbReceipt.Location = New Point(3, 19)
        rtbReceipt.Name = "rtbReceipt"
        rtbReceipt.ReadOnly = True
        rtbReceipt.Size = New Size(225, 442)
        rtbReceipt.TabIndex = 0
        rtbReceipt.Text = ""
        ' 
        ' lblClock
        ' 
        lblClock.AutoSize = True
        lblClock.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblClock.Location = New Point(394, 9)
        lblClock.Name = "lblClock"
        lblClock.Size = New Size(55, 15)
        lblClock.TabIndex = 3
        lblClock.Text = "00:00:00"
        ' 
        ' tmrClock
        ' 
        tmrClock.Enabled = True
        tmrClock.Interval = 1000
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.Transparent
        btnBack.Cursor = Cursors.Hand
        btnBack.FlatAppearance.BorderSize = 0
        btnBack.FlatAppearance.MouseDownBackColor = Color.Transparent
        btnBack.FlatAppearance.MouseOverBackColor = Color.Transparent
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(20, 6)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(42, 28)
        btnBack.TabIndex = 4
        btnBack.Text = "←"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(934, 561)
        Controls.Add(btnBack)
        Controls.Add(lblClock)
        Controls.Add(grpReceipt)
        Controls.Add(grpPayment)
        Controls.Add(grpMenu)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Smart Restaurant POS"
        grpMenu.ResumeLayout(False)
        grpMenu.PerformLayout()
        CType(numSoda, ComponentModel.ISupportInitialize).EndInit()
        CType(numChicken, ComponentModel.ISupportInitialize).EndInit()
        CType(numFries, ComponentModel.ISupportInitialize).EndInit()
        CType(numBurger, ComponentModel.ISupportInitialize).EndInit()
        grpPayment.ResumeLayout(False)
        grpPayment.PerformLayout()
        grpReceipt.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grpMenu As GroupBox
    Friend WithEvents grpPayment As GroupBox
    Friend WithEvents grpReceipt As GroupBox
    Friend WithEvents numSoda As NumericUpDown
    Friend WithEvents numChicken As NumericUpDown
    Friend WithEvents numFries As NumericUpDown
    Friend WithEvents numBurger As NumericUpDown
    Friend WithEvents chkSoda As CheckBox
    Friend WithEvents chkChicken As CheckBox
    Friend WithEvents chkFries As CheckBox
    Friend WithEvents chkBurger As CheckBox
    Friend WithEvents cboPayment As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents rdoTakeaway As RadioButton
    Friend WithEvents rdoDineIn As RadioButton
    Friend WithEvents txtPromo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents lblChange As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblDiscount As Label
    Friend WithEvents lblVat As Label
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents btnCheckout As Button
    Friend WithEvents btnSaveReceipt As Button
    Friend WithEvents rtbReceipt As RichTextBox
    Friend WithEvents lblClock As Label
    Friend WithEvents tmrClock As Timer
    Friend WithEvents btnBack As Button

End Class
