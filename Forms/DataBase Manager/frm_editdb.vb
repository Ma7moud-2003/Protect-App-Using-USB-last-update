Imports DevExpress.XtraEditors

Public Class frm_editdb
    Private Sub btn_edit_Click(sender As Object, e As EventArgs) Handles btn_edit.Click
        Tech_Functions.SQLExicute("Update dbs Set db_name='" & txt_db.Text & "' Where id ='" & txt_no.Text & "'", Tech_Functions.con_db)
        Tech_Functions.SQLExicute("Update config Set db_name='" & txt_db.Text & "' Where id ='" & txt_no.Text & "'", Tech_Functions.con_db)
        Tech_Functions.FillgridControl(frm_db.dgv, frm_db.gv, "Select db_name AS 'File Name' From v_dbs", Tech_Functions.con_db, False, False)
        XtraMessageBox.Show("Updated Successfully")
        Me.Close()
    End Sub
End Class