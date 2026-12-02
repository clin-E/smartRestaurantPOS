Public Class frmManager_home
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Me.Hide()
        Using managerForm As New frm_full_log()
            managerForm.ShowDialog()
        End Using
        Me.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Me.Hide()
        Using managersum As New frmManagerSum()
            managersum.ShowDialog()
        End Using
        Me.Show()

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()

    End Sub
End Class