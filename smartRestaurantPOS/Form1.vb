Imports System.Globalization
Imports System.IO
Imports System.Text

Public Class Form1

    ' --- CONSTANTS (In-Memory Menu Prices & Rates) ---
    Private Const PRICE_BURGER As Decimal = 450D
    Private Const PRICE_FRIES As Decimal = 200D
    Private Const PRICE_CHICKEN As Decimal = 650D
    Private Const PRICE_SODA As Decimal = 120D
    Private Const TAKEAWAY_FEE As Decimal = 50D
    Private Const VAT_RATE As Decimal = 0.16D
    Private Const PROMO_CODE As String = "SAVE10"
    Private Const DISCOUNT_RATE As Decimal = 0.1D

    ' --- STATE VARIABLES ---
    Private currentSubtotal As Decimal = 0D
    Private currentVat As Decimal = 0D
    Private currentDiscount As Decimal = 0D
    Private currentGrandTotal As Decimal = 0D

    ' 1. FORM LOAD: Set initial state
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If cboPayment.Items.Count > 0 Then
            cboPayment.SelectedIndex = 0
        End If
        lblClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  HH:mm:ss")
        CalculateOrder()
    End Sub

    ' 2. TIMER TICK EVENT: Live clock update every second
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        lblClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  HH:mm:ss")
    End Sub

    ' 3. CHECKBOX EVENTS: Enable/disable quantity spinners & recalculate
    Private Sub MenuCheckBox_CheckedChanged(sender As Object, e As EventArgs) _
        Handles chkBurger.CheckedChanged, chkFries.CheckedChanged,
                chkChicken.CheckedChanged, chkSoda.CheckedChanged

        ToggleSpinner(chkBurger, numBurger)
        ToggleSpinner(chkFries, numFries)
        ToggleSpinner(chkChicken, numChicken)
        ToggleSpinner(chkSoda, numSoda)

        CalculateOrder()
    End Sub

    Private Sub ToggleSpinner(chk As CheckBox, num As NumericUpDown)
        num.Enabled = chk.Checked
        If chk.Checked AndAlso num.Value = 0 Then
            num.Value = 1
        ElseIf Not chk.Checked Then
            num.Value = 0
        End If
    End Sub

    ' 4. SHARED RECALCULATION EVENTS: Spinners, RadioButtons, Promo Code
    Private Sub OrderInput_Changed(sender As Object, e As EventArgs) _
        Handles numBurger.ValueChanged, numFries.ValueChanged,
                numChicken.ValueChanged, numSoda.ValueChanged,
                rdoDineIn.CheckedChanged, rdoTakeaway.CheckedChanged,
                txtPromo.TextChanged

        CalculateOrder()
    End Sub

    ' 5. LIVE CHANGE CALCULATOR (TextChanged Event)
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        UpdateChangeDisplay()
    End Sub

    ' --- CORE CALCULATION LOGIC ---
    Private Sub CalculateOrder()
        currentSubtotal = (numBurger.Value * PRICE_BURGER) +
                          (numFries.Value * PRICE_FRIES) +
                          (numChicken.Value * PRICE_CHICKEN) +
                          (numSoda.Value * PRICE_SODA)

        ' Add takeaway packaging fee only if items are selected
        If currentSubtotal > 0 AndAlso rdoTakeaway.Checked Then
            currentSubtotal += TAKEAWAY_FEE
        End If

        ' Apply 10% promo discount if SAVE10 is entered
        If txtPromo.Text.Trim().ToUpper() = PROMO_CODE Then
            currentDiscount = currentSubtotal * DISCOUNT_RATE
        Else
            currentDiscount = 0D
        End If

        Dim taxableAmount As Decimal = currentSubtotal - currentDiscount
        currentVat = taxableAmount * VAT_RATE
        currentGrandTotal = taxableAmount + currentVat

        ' Update UI labels
        lblSubtotal.Text = $"Subtotal: KES {currentSubtotal:N2}"
        lblDiscount.Text = $"Discount: KES {currentDiscount:N2}"
        lblVat.Text = $"VAT (16%): KES {currentVat:N2}"
        lblTotal.Text = $"Grand Total: KES {currentGrandTotal:N2}"

        ' State transition: Only allow Checkout when at least 1 item is selected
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

    ' 6. CHECKOUT BUTTON: Input Validation + Receipt Generation
    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        Try
            ' Validate promo code if user typed something invalid
            Dim enteredPromo As String = txtPromo.Text.Trim().ToUpper()
            If enteredPromo <> "" AndAlso enteredPromo <> PROMO_CODE Then
                MessageBox.Show("Invalid promo code. Use 'SAVE10' for 10% off or leave blank.",
                                "Promo Code Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPromo.Focus()
                Exit Sub
            End If

            ' Validate cash tendered when paying by Cash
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

            ' Generate itemized receipt
            GenerateReceipt(cashTendered)
            LogOrderToCsv(cashTendered)
            btnSaveReceipt.Enabled = True

            MessageBox.Show("Order completed successfully!", "Checkout Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)


        Catch ex As Exception
            MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                            "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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
        sb.AppendLine(String.Format("{0,-16} {1,3} {2,12}", "ITEM", "QTY", "AMOUNT"))
        sb.AppendLine("------------------------------------")

        If numBurger.Value > 0 Then
            sb.AppendLine(String.Format("{0,-16} {1,3} {2,12:N2}", "Burger", numBurger.Value, numBurger.Value * PRICE_BURGER))
        End If
        If numFries.Value > 0 Then
            sb.AppendLine(String.Format("{0,-16} {1,3} {2,12:N2}", "Fries", numFries.Value, numFries.Value * PRICE_FRIES))
        End If
        If numChicken.Value > 0 Then
            sb.AppendLine(String.Format("{0,-16} {1,3} {2,12:N2}", "Grilled Chicken", numChicken.Value, numChicken.Value * PRICE_CHICKEN))
        End If
        If numSoda.Value > 0 Then
            sb.AppendLine(String.Format("{0,-16} {1,3} {2,12:N2}", "Soda", numSoda.Value, numSoda.Value * PRICE_SODA))
        End If
        If rdoTakeaway.Checked Then
            sb.AppendLine(String.Format("{0,-16} {1,3} {2,12:N2}", "Takeaway Pack", 1, TAKEAWAY_FEE))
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

    '----LOG FORMATTING----
    Private Sub LogOrderToCsv(cashPaid As Decimal)
        Dim folderPath As String = Path.GetDirectoryName(AppPaths.SalesLog)
        If Not String.IsNullOrWhiteSpace(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If

        Dim writeHeader As Boolean = Not File.Exists(AppPaths.SalesLog) OrElse New FileInfo(AppPaths.SalesLog).Length = 0
        Dim ci As CultureInfo = CultureInfo.InvariantCulture
        Dim orderType As String = If(rdoTakeaway.Checked, "Takeaway", "Dine-In")
        Dim changeAmount As Decimal = cashPaid - currentGrandTotal

        Using writer As New StreamWriter(AppPaths.SalesLog, append:=True)
            If writeHeader Then
                writer.WriteLine("Timestamp,OrderType,Payment,Burger,Fries,Chicken,Soda,Subtotal,Discount,Vat,GrandTotal,AmountPaid,Change")
            End If

            Dim fields As String() = {
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", ci),
                orderType,
                cboPayment.Text,
                CInt(numBurger.Value).ToString(ci),
                CInt(numFries.Value).ToString(ci),
                CInt(numChicken.Value).ToString(ci),
                CInt(numSoda.Value).ToString(ci),
                currentSubtotal.ToString("0.##", ci),
                currentDiscount.ToString("0.##", ci),
                currentVat.ToString("0.##", ci),
                currentGrandTotal.ToString("0.##", ci),
                cashPaid.ToString("0.##", ci),
                changeAmount.ToString("0.##", ci)
            }

            writer.WriteLine(String.Join(",", fields))
        End Using
    End Sub

    ' 7. CLEAR ORDER BUTTON: Reset all controls
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        chkBurger.Checked = False
        chkFries.Checked = False
        chkChicken.Checked = False
        chkSoda.Checked = False

        rdoDineIn.Checked = True
        If cboPayment.Items.Count > 0 Then cboPayment.SelectedIndex = 0
        txtPromo.Clear()
        txtCash.Clear()
        rtbReceipt.Clear()
        btnSaveReceipt.Enabled = False
        CalculateOrder()
    End Sub

    ' 8. SAVE RECEIPT BUTTON: Export receipt to a .txt file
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
End Class