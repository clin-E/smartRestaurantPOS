Imports System.IO

Public Class frmManager

    Private Sub frmManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterHeaderTitle()
        LoadSalesLog()
    End Sub

    Private Sub frmManager_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        CenterHeaderTitle()
    End Sub

    Private Sub CenterHeaderTitle()
        If lblManagerInfo.Parent IsNot Nothing Then
            lblManagerInfo.Left = (lblManagerInfo.Parent.Width - lblManagerInfo.Width) \ 2
            lblManagerInfo.Top = (lblManagerInfo.Parent.Height - lblManagerInfo.Height) \ 2
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub LoadSalesLog()
        If File.Exists(AppPaths.SalesLog) Then
            rtbSalesLog.Text = File.ReadAllText(AppPaths.SalesLog)
        Else
            rtbSalesLog.Text = "No sales logged yet."
        End If
    End Sub

End Class