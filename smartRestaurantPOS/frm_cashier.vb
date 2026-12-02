Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Reflection
Imports System.Text

Public Class frm_cashier

    ' --- MENU ITEM MODEL ---
    Private Class PosMenuItem
        Public Property Name As String
        Public Property Category As String
        Public Property Price As Decimal
        Public Property RowPanel As Panel
        Public Property CheckBox As CheckBox
        Public Property Spinner As NumericUpDown
    End Class

    ' --- CONSTANTS (Rates & Promo) ---
    Private Const TAKEAWAY_FEE As Decimal = 50D
    Private Const VAT_RATE As Decimal = 0.16D
    Private Const PROMO_CODE As String = "SAVE10"
    Private Const DISCOUNT_RATE As Decimal = 0.1D
    Private Const SEARCH_PLACEHOLDER As String = "Search menu items..."
    Private Const ROW_HEIGHT As Integer = 38

    ' --- STATE VARIABLES ---
    Private ReadOnly menuItems As New List(Of PosMenuItem)
    Private selectedCategory As String = "All"
    Private currentSubtotal As Decimal = 0D
    Private currentVat As Decimal = 0D
    Private currentDiscount As Decimal = 0D
    Private currentGrandTotal As Decimal = 0D

    ' 1. FORM LOAD: Build dynamic menu & set initial state
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        EnableDoubleBuffering(Me)
        EnableDoubleBuffering(flpMenu)
        flpMenu.VerticalScroll.SmallChange = ROW_HEIGHT + 1

        InitializeMenuCatalog()
        AlignMenuHeaders()
        StyleRoundedMenuHeader()
        UpdateCategoryTabStyles()
        SetSearchPlaceholder()

        If cboPayment.Items.Count > 0 Then
            cboPayment.SelectedIndex = 0
        End If
        lblClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  HH:mm:ss")
        CalculateOrder()
        Me.ActiveControl = btnCatAll
    End Sub

    Private Sub EnableDoubleBuffering(ctrl As Control)
        Dim prop As PropertyInfo = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
        If prop IsNot Nothing Then
            prop.SetValue(ctrl, True, Nothing)
        End If
    End Sub

    ' Keep fast scrolling crisp without smearing or bundling rows
    Private Sub flpMenu_Scroll(sender As Object, e As ScrollEventArgs) Handles flpMenu.Scroll
        flpMenu.Update()
    End Sub

    Private Sub flpMenu_MouseWheel(sender As Object, e As MouseEventArgs) Handles flpMenu.MouseWheel
        flpMenu.Update()
    End Sub

    ' --- BUILD JAVA HOUSE MENU CATALOG IN MEMORY ---
    Private Sub InitializeMenuCatalog()
        menuItems.Clear()
        flpMenu.SuspendLayout()
        flpMenu.Controls.Clear()

        ' Breakfast (10 items)
        AddMenuItem("Fruit Salad", "Breakfast", 420D)
        AddMenuItem("Spanish Omelette", "Breakfast", 730D)
        AddMenuItem("Classic Pancakes", "Breakfast", 760D)
        AddMenuItem("Denver Omelette", "Breakfast", 830D)
        AddMenuItem("Sausage & Egg Burrito", "Breakfast", 920D)
        AddMenuItem("Pancakes Combo", "Breakfast", 940D)
        AddMenuItem("Full Java Breakfast", "Breakfast", 1040D)
        AddMenuItem("Sweet Crepes Combo", "Breakfast", 1040D)
        AddMenuItem("Classic Brunch", "Breakfast", 1290D)
        AddMenuItem("Hungry Man's Breakfast", "Breakfast", 1490D)

        ' Lunch / Dinner (16 items)
        AddMenuItem("Giant Samosa", "Lunch / Dinner", 320D)
        AddMenuItem("Chips Masala", "Lunch / Dinner", 490D)
        AddMenuItem("1/4 Chicken & Chips", "Lunch / Dinner", 600D)
        AddMenuItem("BBQ Chicken Club", "Lunch / Dinner", 750D)
        AddMenuItem("Margherita Pizza", "Lunch / Dinner", 870D)
        AddMenuItem("BBQ Chicken Pizza", "Lunch / Dinner", 940D)
        AddMenuItem("Teriyaki Chicken Salad", "Lunch / Dinner", 950D)
        AddMenuItem("Beef Burger", "Lunch / Dinner", 1010D)
        AddMenuItem("Grilled Chicken Burger", "Lunch / Dinner", 1010D)
        AddMenuItem("BBQ Chicken Wrap", "Lunch / Dinner", 1090D)
        AddMenuItem("Loaded Fries", "Lunch / Dinner", 1090D)
        AddMenuItem("Slopstack Burger", "Lunch / Dinner", 1180D)
        AddMenuItem("Java Club Sandwich", "Lunch / Dinner", 1240D)
        AddMenuItem("Butter Chicken Korma", "Lunch / Dinner", 1250D)
        AddMenuItem("Swahili Fish Curry", "Lunch / Dinner", 1410D)
        AddMenuItem("Grilled Steak", "Lunch / Dinner", 1750D)

        ' Drinks (18 items)
        AddMenuItem("Soda", "Drinks", 180D)
        AddMenuItem("Mineral Water 500ml", "Drinks", 200D)
        AddMenuItem("Americano", "Drinks", 240D)
        AddMenuItem("Masala Tea", "Drinks", 240D)
        AddMenuItem("House Coffee", "Drinks", 260D)
        AddMenuItem("Classic Kenyan Dawa", "Drinks", 280D)
        AddMenuItem("Cappuccino", "Drinks", 290D)
        AddMenuItem("Caffe Latte", "Drinks", 300D)
        AddMenuItem("Cinnamon Dawa", "Drinks", 310D)
        AddMenuItem("Hot Chocolate", "Drinks", 320D)
        AddMenuItem("Mocha", "Drinks", 350D)
        AddMenuItem("Kenyan Tea Pot", "Drinks", 360D)
        AddMenuItem("Iced Latte", "Drinks", 390D)
        AddMenuItem("Fresh Juice (Large)", "Drinks", 420D)
        AddMenuItem("Minty Pineade (Large)", "Drinks", 420D)
        AddMenuItem("Tropical Smoothie", "Drinks", 530D)
        AddMenuItem("Double Mocha Shake", "Drinks", 570D)
        AddMenuItem("Espresso Caramel Shake", "Drinks", 570D)

        ' Desserts (13 items)
        AddMenuItem("Plain Croissant", "Desserts", 260D)
        AddMenuItem("Ice Cream (1 Scoop)", "Desserts", 280D)
        AddMenuItem("Cinnamon Roll", "Desserts", 290D)
        AddMenuItem("Banana Bread", "Desserts", 300D)
        AddMenuItem("Brownie", "Desserts", 320D)
        AddMenuItem("Almond Croissant", "Desserts", 350D)
        AddMenuItem("Java Biscoff Cake", "Desserts", 480D)
        AddMenuItem("Chocolate Fudge Cake", "Desserts", 480D)
        AddMenuItem("Carrot Cake", "Desserts", 480D)
        AddMenuItem("Crepe & Ice Cream", "Desserts", 480D)
        AddMenuItem("Hot Fudge Sundae", "Desserts", 640D)
        AddMenuItem("Banana Split", "Desserts", 640D)
        AddMenuItem("Brownie Fudge Sundae", "Desserts", 770D)

        flpMenu.ResumeLayout()
    End Sub

    Private Function GetMenuRowWidth() As Integer
        ' Reserve 22px so prices and QTY never clip behind the vertical scrollbar
        Return Math.Max(220, flpMenu.ClientSize.Width - 22)
    End Function

    Private Sub AddMenuItem(itemName As String, category As String, price As Decimal)
        Dim rowWidth As Integer = GetMenuRowWidth()

        Dim row As New Panel With {
            .Width = rowWidth,
            .Height = ROW_HEIGHT,
            .Margin = New Padding(0, 0, 0, 1),
            .BackColor = Color.White
        }
        EnableDoubleBuffering(row)

        ' Draw a subtle bottom divider line so rows never visually blend together
        AddHandler row.Paint, Sub(s, pe)
                                  Using linePen As New Pen(Color.FromArgb(226, 232, 240), 1)
                                      pe.Graphics.DrawLine(linePen, 0, row.Height - 1, row.Width, row.Height - 1)
                                  End Using
                              End Sub

        Dim chk As New CheckBox With {
            .Text = itemName,
            .UseMnemonic = False,
            .Left = 6,
            .Top = 8,
            .Width = Math.Max(90, rowWidth - 122),
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular),
            .AutoEllipsis = True
        }

        Dim lblPrice As New Label With {
            .Text = price.ToString("N0"),
            .Left = rowWidth - 114,
            .Top = 10,
            .Width = 54,
            .TextAlign = ContentAlignment.MiddleRight,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(51, 65, 85)
        }

        Dim num As New NumericUpDown With {
            .Left = rowWidth - 54,
            .Top = 7,
            .Width = 48,
            .Minimum = 0,
            .Maximum = 20,
            .Value = 0,
            .Enabled = False,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        }

        AddHandler chk.CheckedChanged, Sub(s, ev)
                                           num.Enabled = chk.Checked
                                           If chk.Checked AndAlso num.Value = 0 Then
                                               num.Value = 1
                                           ElseIf Not chk.Checked Then
                                               num.Value = 0
                                           End If
                                           row.BackColor = If(chk.Checked, Color.FromArgb(240, 249, 255), Color.White)
                                           CalculateOrder()
                                       End Sub

        AddHandler num.ValueChanged, Sub(s, ev)
                                         CalculateOrder()
                                     End Sub

        row.Controls.Add(chk)
        row.Controls.Add(lblPrice)
        row.Controls.Add(num)
        flpMenu.Controls.Add(row)

        menuItems.Add(New PosMenuItem With {
            .Name = itemName,
            .Category = category,
            .Price = price,
            .RowPanel = row,
            .CheckBox = chk,
            .Spinner = num
        })
    End Sub

    Private Sub AlignMenuHeaders()
        If flpMenu.Parent Is Nothing Then Exit Sub

        Dim rowWidth As Integer = GetMenuRowWidth()

        For Each ctrl As Control In flpMenu.Parent.Controls
            If TypeOf ctrl Is Label Then
                Dim lbl As Label = DirectCast(ctrl, Label)
                Select Case lbl.Text.Trim().ToUpper()
                    Case "ITEM"
                        lbl.Left = flpMenu.Left + 6
                    Case "PRICE (KES)", "PRICE(KES)", "PRICE"
                        lbl.Left = flpMenu.Left + rowWidth - 57 - lbl.Width
                    Case "QTY"
                        lbl.Left = flpMenu.Left + rowWidth - 46
                End Select
            End If
        Next
    End Sub

    ' 2. CATEGORY TAB CLICKS
    Private Sub CategoryButton_Click(sender As Object, e As EventArgs) _
        Handles btnCatAll.Click, btnCatBreakfast.Click, btnCatLunchDinner.Click,
                btnCatDrinks.Click, btnCatDesserts.Click

        Dim clickedBtn As Button = DirectCast(sender, Button)
        If clickedBtn Is btnCatAll Then
            selectedCategory = "All"
        Else
            selectedCategory = clickedBtn.Text.Trim()
        End If

        SetSearchPlaceholder()
        UpdateCategoryTabStyles()
        FilterMenu()
    End Sub

    ' 3. LIVE SEARCH BAR FILTER + PLACEHOLDER EVENTS
    Private Sub SetSearchPlaceholder()
        txtSearchMenu.Text = SEARCH_PLACEHOLDER
        txtSearchMenu.ForeColor = Color.Gray
    End Sub

    Private Sub txtSearchMenu_GotFocus(sender As Object, e As EventArgs) Handles txtSearchMenu.GotFocus
        If txtSearchMenu.Text = SEARCH_PLACEHOLDER Then
            txtSearchMenu.Text = ""
            txtSearchMenu.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtSearchMenu_LostFocus(sender As Object, e As EventArgs) Handles txtSearchMenu.LostFocus
        If String.IsNullOrWhiteSpace(txtSearchMenu.Text) Then
            SetSearchPlaceholder()
        End If
    End Sub

    Private Sub txtSearchMenu_TextChanged(sender As Object, e As EventArgs) Handles txtSearchMenu.TextChanged
        Dim rawText As String = txtSearchMenu.Text.Trim()
        If rawText <> "" AndAlso rawText <> SEARCH_PLACEHOLDER AndAlso selectedCategory <> "All" Then
            selectedCategory = "All"
            UpdateCategoryTabStyles()
        End If
        FilterMenu()
    End Sub

    Private Sub FilterMenu()
        Dim rawText As String = txtSearchMenu.Text.Trim()
        Dim query As String = If(rawText = SEARCH_PLACEHOLDER, "", rawText.ToLower())

        flpMenu.SuspendLayout()
        flpMenu.AutoScrollPosition = New Point(0, 0)

        For Each item In menuItems
            Dim matchesCategory As Boolean = (selectedCategory = "All") OrElse
                                             item.Category.Equals(selectedCategory, StringComparison.OrdinalIgnoreCase)
            Dim matchesSearch As Boolean = (query = "") OrElse
                                           item.Name.ToLower().Contains(query)

            item.RowPanel.Visible = (matchesCategory AndAlso matchesSearch)
        Next

        flpMenu.ResumeLayout(True)
        flpMenu.AutoScrollPosition = New Point(0, 0)
        flpMenu.Update()
    End Sub

    Private Sub UpdateCategoryTabStyles()
        Dim tabs As Button() = {btnCatAll, btnCatBreakfast, btnCatLunchDinner, btnCatDrinks, btnCatDesserts}
        For Each btn In tabs
            Dim isSelected As Boolean = (btn Is btnCatAll AndAlso selectedCategory = "All") OrElse
                                        btn.Text.Trim().Equals(selectedCategory, StringComparison.OrdinalIgnoreCase)
            If isSelected Then
                btn.BackColor = Color.FromArgb(30, 41, 59)
                btn.ForeColor = Color.White
            Else
                btn.BackColor = Color.FromArgb(226, 232, 240)
                btn.ForeColor = Color.FromArgb(30, 41, 59)
            End If
            btn.Invalidate()
        Next
    End Sub

    ' 4. TIMER TICK EVENT: Live clock update every second
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        lblClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  HH:mm:ss")
    End Sub

    ' 5. SHARED RECALCULATION EVENTS: RadioButtons & Promo Code
    Private Sub OrderInput_Changed(sender As Object, e As EventArgs) _
        Handles rdoDineIn.CheckedChanged, rdoTakeaway.CheckedChanged, txtPromo.TextChanged
        CalculateOrder()
    End Sub

    ' 6. LIVE CHANGE CALCULATOR
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        UpdateChangeDisplay()
    End Sub

    ' --- CORE CALCULATION LOGIC ---
    Private Sub CalculateOrder()
        currentSubtotal = 0D
        For Each item In menuItems
            If item.Spinner.Value > 0 Then
                currentSubtotal += (item.Spinner.Value * item.Price)
            End If
        Next

        If currentSubtotal > 0 AndAlso rdoTakeaway.Checked Then
            currentSubtotal += TAKEAWAY_FEE
        End If

        If txtPromo.Text.Trim().ToUpper() = PROMO_CODE Then
            currentDiscount = currentSubtotal * DISCOUNT_RATE
        Else
            currentDiscount = 0D
        End If

        Dim taxableAmount As Decimal = currentSubtotal - currentDiscount
        currentVat = taxableAmount * VAT_RATE
        currentGrandTotal = taxableAmount + currentVat

        lblSubtotal.Text = $"Subtotal: KES {currentSubtotal:N2}"
        lblDiscount.Text = $"Discount: KES {currentDiscount:N2}"
        lblVat.Text = $"VAT (16%): KES {currentVat:N2}"
        lblTotal.Text = $"Grand Total: KES {currentGrandTotal:N2}"

        btnCheckout.Enabled = (currentSubtotal > 0)
        UpdateChangeDisplay()
    End Sub

    Private Sub UpdateChangeDisplay()
        Dim cashTendered As Decimal
        If Decimal.TryParse(txtCash.Text.Trim(), cashTendered) Then
            Dim change As Decimal = cashTendered - currentGrandTotal
            If change >= 0 Then
                lblChange.Text = $"Change: KES {change:N2}"
            Else
                lblChange.Text = "Change: Insufficient"
            End If
        Else
            lblChange.Text = "Change: KES 0.00"
        End If
    End Sub

    ' 7. CHECKOUT BUTTON: Input Validation + Receipt Generation + CSV Logging
    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        Try
            Dim enteredPromo As String = txtPromo.Text.Trim().ToUpper()
            If enteredPromo <> "" AndAlso enteredPromo <> PROMO_CODE Then
                MessageBox.Show("Invalid promo code. Use 'SAVE10' for 10% off or leave blank.",
                                "Promo Code Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPromo.Focus()
                Exit Sub
            End If

            Dim cashTendered As Decimal = currentGrandTotal
            If cboPayment.Text = "Cash" Then
                If Not Decimal.TryParse(txtCash.Text.Trim(), cashTendered) Then
                    MessageBox.Show("Please enter a valid numeric amount for Cash Tendered.",
                                    "Input Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtCash.Focus()
                    Exit Sub
                End If

                If cashTendered < currentGrandTotal Then
                    MessageBox.Show($"Insufficient cash! Customer still owes KES {(currentGrandTotal - cashTendered):N2}.",
                                    "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtCash.Focus()
                    Exit Sub
                End If
            End If

            GenerateReceipt(cashTendered)
            LogSaleToCsv()
            btnSaveReceipt.Enabled = True

            MessageBox.Show("Order completed and logged to database!", "Checkout Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                            "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- CSV DATABASE LOGGER ---
    Private Sub LogSaleToCsv()
        Dim orderedItems As New List(Of String)
        For Each item In menuItems
            If item.Spinner.Value > 0 Then
                orderedItems.Add($"{item.Name} x{item.Spinner.Value}")
            End If
        Next

        Dim folderPath As String = Path.GetDirectoryName(AppPaths.SalesLog)
        If Not Directory.Exists(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If

        If Not File.Exists(AppPaths.SalesLog) Then
            Dim header As String = "DateTime,OrderType,PaymentMethod,Items,Subtotal,VAT,Discount,GrandTotal"
            File.AppendAllText(AppPaths.SalesLog, header & Environment.NewLine)
        End If

        Dim timestamp As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Dim orderType As String = If(rdoDineIn.Checked, "Dine-In", "Takeaway")
        Dim itemsSummary As String = String.Join("; ", orderedItems).Replace("""", "'")
        Dim row As String = $"{timestamp},{orderType},{cboPayment.Text},""{itemsSummary}"",{currentSubtotal:F2},{currentVat:F2},{currentDiscount:F2},{currentGrandTotal:F2}"

        File.AppendAllText(AppPaths.SalesLog, row & Environment.NewLine)
    End Sub

    ' --- RECEIPT BUILDER ---
    Private Sub GenerateReceipt(cashPaid As Decimal)
        Dim sb As New StringBuilder()
        sb.AppendLine("====================================")
        sb.AppendLine("        SMART RESTAURANT POS        ")
        sb.AppendLine("====================================")
        sb.AppendLine($"Date: {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
        sb.AppendLine($"Type: {If(rdoDineIn.Checked, "Dine-In", "Takeaway")}")
        sb.AppendLine($"Pay : {cboPayment.Text}")
        sb.AppendLine("------------------------------------")
        sb.AppendLine(String.Format("{0,-18} {1,3} {2,10}", "ITEM", "QTY", "AMOUNT"))
        sb.AppendLine("------------------------------------")

        For Each item In menuItems
            If item.Spinner.Value > 0 Then
                Dim shortName As String = If(item.Name.Length > 18, item.Name.Substring(0, 17) & ".", item.Name)
                sb.AppendLine(String.Format("{0,-18} {1,3} {2,10:N2}", shortName, CInt(item.Spinner.Value), item.Spinner.Value * item.Price))
            End If
        Next

        If rdoTakeaway.Checked Then
            sb.AppendLine(String.Format("{0,-18} {1,3} {2,10:N2}", "Takeaway Pack", 1, TAKEAWAY_FEE))
        End If

        sb.AppendLine("------------------------------------")
        sb.AppendLine(String.Format("{0,-20} {1,12:N2}", "Subtotal:", currentSubtotal))
        sb.AppendLine(String.Format("{0,-20} {1,12:N2}", "Discount:", -currentDiscount))
        sb.AppendLine(String.Format("{0,-20} {1,12:N2}", "VAT (16%):", currentVat))
        sb.AppendLine(String.Format("{0,-20} {1,12:N2}", "GRAND TOTAL:", currentGrandTotal))
        sb.AppendLine("------------------------------------")
        sb.AppendLine(String.Format("{0,-20} {1,12:N2}", "Amount Paid:", cashPaid))
        sb.AppendLine(String.Format("{0,-20} {1,12:N2}", "Change:", cashPaid - currentGrandTotal))
        sb.AppendLine("====================================")
        sb.AppendLine("      Thank you for dining with us! ")

        rtbReceipt.Text = sb.ToString()
    End Sub

    ' 8. CLEAR ORDER BUTTON: Reset all controls
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        For Each item In menuItems
            item.CheckBox.Checked = False
        Next

        SetSearchPlaceholder()
        selectedCategory = "All"
        UpdateCategoryTabStyles()
        FilterMenu()

        rdoDineIn.Checked = True
        If cboPayment.Items.Count > 0 Then cboPayment.SelectedIndex = 0
        txtPromo.Clear()
        txtCash.Clear()
        rtbReceipt.Clear()
        btnSaveReceipt.Enabled = False
        CalculateOrder()
    End Sub

    ' 9. SAVE RECEIPT BUTTON: Export receipt to a .txt file
    Private Sub btnSaveReceipt_Click(sender As Object, e As EventArgs) Handles btnSaveReceipt.Click
        Try
            Using sfd As New SaveFileDialog()
                sfd.Filter = "Text Files (*.txt)|*.txt"
                sfd.FileName = $"Receipt_{DateTime.Now:yyyyMMdd_HHmmss}.txt"

                If sfd.ShowDialog() = DialogResult.OK Then
                    File.WriteAllText(sfd.FileName, rtbReceipt.Text)
                    MessageBox.Show("Receipt saved successfully!", "File Saved",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show($"Could not save receipt: {ex.Message}",
                            "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    ' --- CRISP ANTI-ALIASED PILL STYLING FOR SEARCH BAR & CATEGORY TABS ---
    Private Sub StyleRoundedMenuHeader()
        Dim tabs As Button() = {btnCatAll, btnCatBreakfast, btnCatLunchDinner, btnCatDrinks, btnCatDesserts}
        For Each btn In tabs
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Cursor = Cursors.Hand

            AddHandler btn.Paint, Sub(s, pe)
                                      Dim b As Button = DirectCast(s, Button)
                                      pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                      pe.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

                                      Dim parentBg As Color = If(b.Parent IsNot Nothing, b.Parent.BackColor, SystemColors.Control)
                                      Using bgBrush As New SolidBrush(parentBg)
                                          pe.Graphics.FillRectangle(bgBrush, b.ClientRectangle)
                                      End Using

                                      Using path As GraphicsPath = CreateRoundedPath(b.Width, b.Height, b.Height)
                                          Using fillBrush As New SolidBrush(b.BackColor)
                                              pe.Graphics.FillPath(fillBrush, path)
                                          End Using
                                      End Using

                                      TextRenderer.DrawText(pe.Graphics, b.Text, b.Font, b.ClientRectangle, b.ForeColor,
                                                            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                                  End Sub
        Next

        ' Wrap txtSearchMenu inside an anti-aliased white rounded pill container
        If txtSearchMenu.Parent IsNot Nothing AndAlso txtSearchMenu.Parent.Name <> "pnlSearchRounded" Then
            Dim parentContainer As Control = txtSearchMenu.Parent
            Dim pillHeight As Integer = Math.Max(30, txtSearchMenu.Height + 8)

            Dim pnlSearch As New Panel With {
                .Name = "pnlSearchRounded",
                .Left = txtSearchMenu.Left,
                .Top = Math.Max(18, txtSearchMenu.Top - 4),
                .Width = txtSearchMenu.Width,
                .Height = pillHeight,
                .BackColor = Color.White
            }

            AddHandler pnlSearch.Paint, Sub(s, pe)
                                            Dim p As Panel = DirectCast(s, Panel)
                                            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                            pe.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

                                            Dim parentBg As Color = If(p.Parent IsNot Nothing, p.Parent.BackColor, SystemColors.Control)
                                            Using bgBrush As New SolidBrush(parentBg)
                                                pe.Graphics.FillRectangle(bgBrush, p.ClientRectangle)
                                            End Using

                                            Using path As GraphicsPath = CreateRoundedPath(p.Width, p.Height, p.Height)
                                                Using fillBrush As New SolidBrush(Color.White)
                                                    pe.Graphics.FillPath(fillBrush, path)
                                                End Using
                                                Using borderPen As New Pen(Color.FromArgb(203, 213, 225), 1.0F)
                                                    pe.Graphics.DrawPath(borderPen, path)
                                                End Using
                                            End Using
                                        End Sub

            parentContainer.Controls.Add(pnlSearch)
            txtSearchMenu.Parent = pnlSearch
            txtSearchMenu.BorderStyle = BorderStyle.None
            txtSearchMenu.BackColor = Color.White
            txtSearchMenu.Left = 14
            txtSearchMenu.Width = pnlSearch.Width - 28
            txtSearchMenu.Top = (pnlSearch.Height - txtSearchMenu.Height) \ 2
        End If
    End Sub

    Private Function CreateRoundedPath(width As Integer, height As Integer, cornerDiameter As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim w As Single = Math.Max(2.0F, width - 1.5F)
        Dim h As Single = Math.Max(2.0F, height - 1.5F)
        Dim d As Single = Math.Min(cornerDiameter - 1.5F, Math.Min(w, h))

        path.StartFigure()
        path.AddArc(0.5F, 0.5F, d, d, 180, 90)
        path.AddArc(w - d + 0.5F, 0.5F, d, d, 270, 90)
        path.AddArc(w - d + 0.5F, h - d + 0.5F, d, d, 0, 90)
        path.AddArc(0.5F, h - d + 0.5F, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

End Class