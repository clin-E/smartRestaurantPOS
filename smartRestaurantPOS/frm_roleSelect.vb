Imports System.Drawing.Drawing2D

Public Class frm_RoleSelect

    Private ReadOnly cardBgColor As Color = Color.FromArgb(243, 243, 243)
    Private ReadOnly avatarNormalColor As Color = Color.FromArgb(166, 166, 166)
    Private ReadOnly avatarHoverColor As Color = Color.FromArgb(110, 110, 110)
    Private Const MASTER_PIN As String = "7432"


    ' 1. Draw both circular user icons when the startup window opens
    Private Sub frmRoleSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        picCashier.Image = DrawUserAvatar(picCashier.Width, picCashier.Height, avatarNormalColor)
        picManager.Image = DrawUserAvatar(picManager.Width, picManager.Height, avatarNormalColor)
    End Sub

    ' 2. CASHIER REDIRECT: Hides role screen and opens your Form1 POS
    Private Sub OpenCashier_Click(sender As Object, e As EventArgs) _
        Handles picCashier.Click, lblCashier.Click

        Me.Hide()
        Using posForm As New frm_cashier()
            posForm.ShowDialog()
        End Using
        ' Brings back the role selector when you close the POS window
        Me.Show()
    End Sub

    ' 3. MANAGER PLACEHOLDER: Safe message until frmManager is added


    Private Sub OpenManager_Click(sender As Object, e As EventArgs) _
        Handles picManager.Click, lblManager.Click
        Dim typedpin As String = InputBox("Enter pin ")
        If typedpin <> MASTER_PIN Then
            MessageBox.Show("Incorrect PIN.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Me.Hide()
        Using managerForm As New frm_manager()
            managerForm.ShowDialog()
        End Using
        Me.Show()
    End Sub

    ' 4. Hover effects for Cashier and Manager
    Private Sub Cashier_MouseEnter(sender As Object, e As EventArgs) _
        Handles picCashier.MouseEnter, lblCashier.MouseEnter
        picCashier.Image = DrawUserAvatar(picCashier.Width, picCashier.Height, avatarHoverColor)
        lblCashier.ForeColor = Color.DodgerBlue
    End Sub

    Private Sub Cashier_MouseLeave(sender As Object, e As EventArgs) _
        Handles picCashier.MouseLeave, lblCashier.MouseLeave
        picCashier.Image = DrawUserAvatar(picCashier.Width, picCashier.Height, avatarNormalColor)
        lblCashier.ForeColor = Color.Black
    End Sub

    Private Sub Manager_MouseEnter(sender As Object, e As EventArgs) _
        Handles picManager.MouseEnter, lblManager.MouseEnter
        picManager.Image = DrawUserAvatar(picManager.Width, picManager.Height, avatarHoverColor)
        lblManager.ForeColor = Color.DodgerBlue
    End Sub

    Private Sub Manager_MouseLeave(sender As Object, e As EventArgs) _
        Handles picManager.MouseLeave, lblManager.MouseLeave
        picManager.Image = DrawUserAvatar(picManager.Width, picManager.Height, avatarNormalColor)
        lblManager.ForeColor = Color.Black
    End Sub

    ' Draws the rounded gray card + user silhouette icon
    Private Function DrawUserAvatar(width As Integer, height As Integer, circleColor As Color) As Bitmap
        Dim bmp As New Bitmap(width, height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.Clear(Me.BackColor)

            Dim radius As Integer = 24
            Using cardPath As New GraphicsPath()
                cardPath.AddArc(0, 0, radius, radius, 180, 90)
                cardPath.AddArc(width - radius - 1, 0, radius, radius, 270, 90)
                cardPath.AddArc(width - radius - 1, height - radius - 1, radius, radius, 0, 90)
                cardPath.AddArc(0, height - radius - 1, radius, radius, 90, 90)
                cardPath.CloseFigure()

                Using cardBrush As New SolidBrush(cardBgColor)
                    g.FillPath(cardBrush, cardPath)
                End Using
            End Using

            Dim pad As Integer = 10
            Dim circleRect As New Rectangle(pad, pad, width - (pad * 2), height - (pad * 2))

            Using circlePath As New GraphicsPath()
                circlePath.AddEllipse(circleRect)
                Using circleBrush As New SolidBrush(circleColor)
                    g.FillPath(circleBrush, circlePath)
                End Using

                g.SetClip(circlePath)
                Using silhouetteBrush As New SolidBrush(cardBgColor)
                    Dim headSize As Integer = CInt(width * 0.32)
                    Dim headX As Integer = (width - headSize) \ 2
                    Dim headY As Integer = CInt(height * 0.27)
                    g.FillEllipse(silhouetteBrush, headX, headY, headSize, headSize)

                    Dim shoulderW As Integer = CInt(width * 0.66)
                    Dim shoulderH As Integer = CInt(height * 0.5)
                    Dim shoulderX As Integer = (width - shoulderW) \ 2
                    Dim shoulderY As Integer = headY + headSize + 5
                    g.FillEllipse(silhouetteBrush, shoulderX, shoulderY, shoulderW, shoulderH)
                End Using
                g.ResetClip()
            End Using
        End Using
        Return bmp
    End Function

End Class