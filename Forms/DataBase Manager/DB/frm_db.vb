Imports DevExpress.XtraEditors
Imports System.Data.SqlClient

Public Class frm_db
    Dim cmd As New SqlCommand
    Dim da As New SqlDataAdapter
    Dim dr As SqlDataReader

    Sub select_db()
        If Tech_Functions.con_db.State = ConnectionState.Open Then
            Tech_Functions.con_db.Close()
        End If
        Tech_Functions.con_db.Open()
        cmd = New SqlCommand("Select * From v_dbs Where db_name ='" & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString & "'", Tech_Functions.con_db)
        da = New SqlDataAdapter(cmd)
        dr = cmd.ExecuteReader
        dr.Read()
        If dr.HasRows Then
            Server.db = dr("db_dbs")
            Server.server = dr("Server")
            Server.user_name = dr("Username")
            Server.pass = dr("pass")

        End If
        dr.Close()
        Tech_Functions.con_db.Close()
    End Sub
    Private Sub frm_db_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Tech_Functions.con_db.State = ConnectionState.Open Then
            Tech_Functions.con_db.Close()
        End If
        Tech_Functions.con_db.Open()
        cmd = New SqlCommand("Select db_name From v_dbs", Tech_Functions.con_db)
        da = New SqlDataAdapter(cmd)
        dr = cmd.ExecuteReader
        If (dr.Read()) Then
            If Tech_Functions.con_db.State = ConnectionState.Open Then
                Tech_Functions.con_db.Close()
            End If
            Tech_Functions.FillgridControl(dgv, gv, "Select db_name AS 'File Name' From v_dbs Order by id DESC", Tech_Functions.con_db, False, False)
        Else
            frm_createdb.ShowDialog()
            Me.Close()
        End If
        dr.Close()
        Tech_Functions.con_db.Close()
    End Sub

    Private Sub btn_choose_Click(sender As Object, e As EventArgs) Handles btn_choose.Click
        If lbl_constring.Text = String.Empty Then
            XtraMessageBox.Show("2401103:Warning" & vbNewLine & "Please Choose A File To Continue", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
            Exit Sub
        Else
            Tech_Functions.con.Close()
            Server.con_string = lbl_constring.Text
            Tech_Functions.con.ConnectionString = Server.con_string
            select_db()
            'frm_main.lbl_db_name.Caption = Server.db
            'get_extended()
            Me.Close()
            ' frm_login.txt_user.Focus()
            ' frm_login.ShowDialog()
            'WriteXmlInfo(lbl_constring.Text)

        End If
    End Sub

    Private Sub btn_edit_Click(sender As Object, e As EventArgs) Handles btn_edit.Click
        If Tech_Functions.con_db.State = ConnectionState.Open Then
            Tech_Functions.con_db.Close()
        End If
        Tech_Functions.con_db.Open()
        cmd = New SqlCommand("Select * From v_dbs Where db_name ='" & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString & "'", Tech_Functions.con_db)
        da = New SqlDataAdapter(cmd)
        dr = cmd.ExecuteReader
        dr.Read()
        If dr.HasRows Then
            frm_editdb.txt_no.Text = dr("id").ToString
            frm_editdb.txt_db.Text = dr("db_name").ToString
        End If
        dr.Close()
        Tech_Functions.con_db.Close()
        frm_editdb.Show()
    End Sub

    Private Sub btn_del_Click(sender As Object, e As EventArgs) Handles btn_del.Click
        If XtraMessageBox.Show("Warning:2401104" & vbNewLine & "Are you sure for deletion" & Space(8) & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
            Tech_Functions.SQLExicute("Delete From dbs Where db_name ='" & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString & "'", Tech_Functions.con_db)
            Tech_Functions.SQLExicute("Delete From config Where db_name ='" & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString & "'", Tech_Functions.con_db)
            If Tech_Functions.con_db.State = ConnectionState.Open Then
                Tech_Functions.con_db.Close()
            End If
            Tech_Functions.FillgridControl(dgv, gv, "Select db_name AS 'File Name' From v_dbs", Tech_Functions.con_db, False, False)
            XtraMessageBox.Show("Successful Opreation:2401106" & vbNewLine & "Deletion Successfully", "Successful Opreation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1)
            Exit Sub
        Else
            XtraMessageBox.Show("Warning:2401105" & vbNewLine & "Deletion Canceled", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
            Exit Sub
        End If
    End Sub

    Private Sub btn_newdb_Click(sender As Object, e As EventArgs) Handles btn_newdb.Click
        Me.Close()
        frm_createdb.Show()
    End Sub

    Private Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Me.Close()
    End Sub

    Private Sub gv_Click(sender As Object, e As EventArgs) Handles gv.Click
        If Tech_Functions.con_db.State = ConnectionState.Open Then
            Tech_Functions.con_db.Close()
        End If
        Tech_Functions.con_db.Open()
        cmd = New SqlCommand("Select * From v_dbs Where db_name ='" & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString & "'", Tech_Functions.con_db)
        da = New SqlDataAdapter(cmd)
        dr = cmd.ExecuteReader
        dr.Read()
        If dr.HasRows Then
            lbl_constring.Text = dr("con_string").ToString
            'Server.db = dr("db").ToString
        End If
        dr.Close()
        Tech_Functions.con_db.Close()
    End Sub

    Private Sub gv_KeyDown(sender As Object, e As KeyEventArgs) Handles gv.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Tech_Functions.con_db.State = ConnectionState.Open Then
                Tech_Functions.con_db.Close()
            End If
            Tech_Functions.con_db.Open()
            cmd = New SqlCommand("Select * From v_dbs Where db_name ='" & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString & "'", Tech_Functions.con_db)
            da = New SqlDataAdapter(cmd)
            dr = cmd.ExecuteReader
            dr.Read()
            If dr.HasRows Then
                lbl_constring.Text = dr("con_string").ToString
                'Server.db = dr("db").ToString
            End If
            dr.Close()
            Tech_Functions.con_db.Close()
            btn_choose.PerformClick()
        End If
    End Sub

    Private Sub dgv_KeyDown(sender As Object, e As KeyEventArgs) Handles dgv.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Tech_Functions.con_db.State = ConnectionState.Open Then
                Tech_Functions.con_db.Close()
            End If
            Tech_Functions.con_db.Open()
            cmd = New SqlCommand("Select * From v_dbs Where db_name ='" & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString & "'", Tech_Functions.con_db)
            da = New SqlDataAdapter(cmd)
            dr = cmd.ExecuteReader
            dr.Read()
            If dr.HasRows Then
                lbl_constring.Text = dr("con_string").ToString
                'Server.db = dr("db").ToString
            End If
            dr.Close()
            Tech_Functions.con_db.Close()
            btn_choose.PerformClick()
        End If
    End Sub

    Private Sub dgv_DoubleClick(sender As Object, e As EventArgs) Handles dgv.DoubleClick

        If Tech_Functions.con_db.State = ConnectionState.Open Then
            Tech_Functions.con_db.Close()
        End If
        Tech_Functions.con_db.Open()
        cmd = New SqlCommand("Select * From v_dbs Where db_name ='" & gv.GetRowCellValue(gv.FocusedRowHandle, "File Name").ToString & "'", Tech_Functions.con_db)
        da = New SqlDataAdapter(cmd)
        dr = cmd.ExecuteReader
        dr.Read()
        If dr.HasRows Then
            lbl_constring.Text = dr("con_string").ToString
            'Server.db = dr("db").ToString
        End If
        dr.Close()
        Tech_Functions.con_db.Close()
        btn_choose.PerformClick()

    End Sub
End Class