Public Class frm_admin
    Private Sub btn_sub_Click(sender As Object, e As EventArgs) Handles btn_sub.Click
        If txt_pass.Text = "USB&123%" Then
            frm_USB.btn_allusb.Visible = True
            frm_USB.btn_create_db.Visible = True
            MsgBox("The Admin Mode Has Been Activated")
            Me.Close()
        Else
            MsgBox("The Password Is Incorrect Please Try Again")
            txt_pass.Focus()
        End If
    End Sub
End Class