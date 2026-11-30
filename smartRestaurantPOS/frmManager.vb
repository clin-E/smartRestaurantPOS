Public Class frmManager

    Private Sub frmManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterHeaderTitle()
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

End Class