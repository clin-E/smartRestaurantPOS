<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_cashier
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
        flpMenu = New FlowLayoutPanel()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        btnCatDesserts = New Button()
        btnCatDrinks = New Button()
        btnCatLunchDinner = New Button()
        btnCatBreakfast = New Button()
        btnCatAll = New Button()
        txtSearchMenu = New TextBox()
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
        grpPayment.SuspendLayout()
        grpReceipt.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpMenu
        ' 
        grpMenu.Controls.Add(flpMenu)
        grpMenu.Controls.Add(Label6)
        grpMenu.Controls.Add(Label5)
        grpMenu.Controls.Add(Label4)
        grpMenu.Controls.Add(btnCatDesserts)
        grpMenu.Controls.Add(btnCatDrinks)
        grpMenu.Controls.Add(btnCatLunchDinner)
        grpMenu.Controls.Add(btnCatBreakfast)
        grpMenu.Controls.Add(btnCatAll)
        grpMenu.Controls.Add(txtSearchMenu)
        grpMenu.Location = New Point(20, 34)
        grpMenu.Name = "grpMenu"
        grpMenu.Size = New Size(399, 464)
        grpMenu.TabIndex = 0
        grpMenu.TabStop = False
        grpMenu.Text = "Menu Items (All Prices in KES)"
        ' 
        ' flpMenu
        ' 
        flpMenu.AutoScroll = True
        flpMenu.FlowDirection = FlowDirection.TopDown
        flpMenu.Location = New Point(21, 166)
        flpMenu.Name = "flpMenu"
        flpMenu.Size = New Size(362, 292)
        flpMenu.TabIndex = 9
        flpMenu.WrapContents = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label6.Location = New Point(353, 139)
        Label6.Name = "Label6"
        Label6.Size = New Size(30, 15)
        Label6.TabIndex = 8
        Label6.Text = "QTY"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label5.Location = New Point(276, 139)
        Label5.Name = "Label5"
        Label5.Size = New Size(71, 15)
        Label5.TabIndex = 7
        Label5.Text = "PRICE (KES)"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label4.Location = New Point(21, 139)
        Label4.Name = "Label4"
        Label4.Size = New Size(35, 15)
        Label4.TabIndex = 6
        Label4.Text = "ITEM"
        ' 
        ' btnCatDesserts
        ' 
        btnCatDesserts.FlatStyle = FlatStyle.Flat
        btnCatDesserts.Location = New Point(21, 97)
        btnCatDesserts.Name = "btnCatDesserts"
        btnCatDesserts.Size = New Size(67, 23)
        btnCatDesserts.TabIndex = 5
        btnCatDesserts.Text = "Desserts"
        btnCatDesserts.UseVisualStyleBackColor = True
        ' 
        ' btnCatDrinks
        ' 
        btnCatDrinks.FlatStyle = FlatStyle.Flat
        btnCatDrinks.Location = New Point(255, 61)
        btnCatDrinks.Name = "btnCatDrinks"
        btnCatDrinks.Size = New Size(64, 23)
        btnCatDrinks.TabIndex = 4
        btnCatDrinks.Text = "Drinks"
        btnCatDrinks.UseVisualStyleBackColor = True
        ' 
        ' btnCatLunchDinner
        ' 
        btnCatLunchDinner.FlatStyle = FlatStyle.Flat
        btnCatLunchDinner.Location = New Point(133, 61)
        btnCatLunchDinner.Name = "btnCatLunchDinner"
        btnCatLunchDinner.Size = New Size(105, 23)
        btnCatLunchDinner.TabIndex = 3
        btnCatLunchDinner.Text = "Lunch / Dinner"
        btnCatLunchDinner.UseVisualStyleBackColor = True
        ' 
        ' btnCatBreakfast
        ' 
        btnCatBreakfast.FlatStyle = FlatStyle.Flat
        btnCatBreakfast.Location = New Point(59, 61)
        btnCatBreakfast.Name = "btnCatBreakfast"
        btnCatBreakfast.Size = New Size(68, 23)
        btnCatBreakfast.TabIndex = 2
        btnCatBreakfast.Text = "Breakfast"
        btnCatBreakfast.UseVisualStyleBackColor = True
        ' 
        ' btnCatAll
        ' 
        btnCatAll.FlatStyle = FlatStyle.Flat
        btnCatAll.Location = New Point(21, 61)
        btnCatAll.Name = "btnCatAll"
        btnCatAll.Size = New Size(32, 23)
        btnCatAll.TabIndex = 1
        btnCatAll.Text = "All"
        btnCatAll.UseVisualStyleBackColor = True
        ' 
        ' txtSearchMenu
        ' 
        txtSearchMenu.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSearchMenu.Location = New Point(21, 24)
        txtSearchMenu.Name = "txtSearchMenu"
        txtSearchMenu.Size = New Size(213, 25)
        txtSearchMenu.TabIndex = 0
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
        grpPayment.Location = New Point(465, 34)
        grpPayment.Name = "grpPayment"
        grpPayment.Size = New Size(230, 464)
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
        txtCash.Size = New Size(63, 23)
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
        grpReceipt.Location = New Point(743, 34)
        grpReceipt.Name = "grpReceipt"
        grpReceipt.Size = New Size(253, 464)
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
        rtbReceipt.Size = New Size(247, 442)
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
        ' frm_cashier
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1024, 561)
        Controls.Add(btnBack)
        Controls.Add(lblClock)
        Controls.Add(grpReceipt)
        Controls.Add(grpPayment)
        Controls.Add(grpMenu)
        Name = "frm_cashier"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Smart Restaurant POS"
        grpMenu.ResumeLayout(False)
        grpMenu.PerformLayout()
        grpPayment.ResumeLayout(False)
        grpPayment.PerformLayout()
        grpReceipt.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grpMenu As GroupBox
    Friend WithEvents grpPayment As GroupBox
    Friend WithEvents grpReceipt As GroupBox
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
    Friend WithEvents txtSearchMenu As TextBox
    Friend WithEvents btnCatDesserts As Button
    Friend WithEvents btnCatDrinks As Button
    Friend WithEvents btnCatLunchDinner As Button
    Friend WithEvents btnCatBreakfast As Button
    Friend WithEvents btnCatAll As Button
    Friend WithEvents flpMenu As FlowLayoutPanel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label

End Class
