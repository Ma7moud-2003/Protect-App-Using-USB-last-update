Imports System.Data.SqlClient
Imports System.IO
Imports System.Text.RegularExpressions

Public Class frm_new_ver
    Dim str_connection_newdatabase As String

    Sub create_back_tb()
        str_connection_newdatabase = " Data Source=.\SQLEXPRESS;Initial Catalog=" & Trim(Server.db) & ";Integrated Security=True"


        Dim cn_new As New SqlConnection(str_connection_newdatabase)
        If (cn_new.State = ConnectionState.Open) Then
            cn_new.Close()
        End If
        cn_new.Open()
        Dim script As String = File.ReadAllText(Application.StartupPath + "\Database\back_000.sql")
        Dim commandStrings As IEnumerable(Of String) = Regex.Split(script, "^\s*GO\s*$", (RegexOptions.Multiline Or RegexOptions.IgnoreCase))
        For Each commandString As String In commandStrings
            If commandString.Contains("back_res_000") Then
                'cn_new.Close()
                Tech_Functions.con.Close()
                Tech_Functions.con.ConnectionString = frm_db.lbl_constring.Text
                Exit Sub
            End If
            If (commandString.Trim <> String.Empty) Then
                Dim command = New SqlCommand(commandString, cn_new)
                command.ExecuteNonQuery()
            End If
        Next
        cn_new.Close()
        Tech_Functions.con.Close()
        Tech_Functions.con.ConnectionString = frm_db.lbl_constring.Text

    End Sub
    Public Function create_back_table()
        'Try

        Tech_Functions.CloseCon()


        'Tech_Functions.create_db(txt_dbname.Text)
        'Server.db = txt_dbname.Text
        'My.Settings.Save()
        Tech_Functions.con.ConnectionString = "Data Source=.\SQLEXPRESS;Integrated Security=True"
        'Tech_Functions.create_tb(txt_dbname.Text)





        If (Tech_Functions.con.State = ConnectionState.Open) Then
            Tech_Functions.con.Close()
        End If
        Tech_Functions.con.Open()
        Dim dt_ As New DataTable
        dt_.Clear()
        Dim sqlAdp As SqlDataAdapter
        Dim STR_S As String = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'Base Table' And Table_name='back_res_000' AND TABLE_CATALOG='" & Server.db & "' "
        sqlAdp = New SqlDataAdapter(STR_S, Tech_Functions.con)
        sqlAdp.Fill(dt_)
        If dt_.Rows.Count > 0 Then
            Exit Function
        Else
            create_back_tb()
        End If
        'Catch ex As Exception
        '    MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'End Try
    End Function

    Function add_extended()
        Tech_Functions.execute_str("EXEC sp_addextendedproperty @name = N'db_version', @value = '2.0.0.203'")
    End Function
    Function Update_db()
        add_extended()
        create_back_table()
    End Function
    Private Sub frm_new_ver_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        pbc.EditValue += 1
        If pbc.EditValue = 20 Then
            lbl_status.Text = "جاري التحقق من قاعدة البيانات و ملفات النظام"
        ElseIf pbc.EditValue = 60 Then
            lbl_status.Text = "جاري التهيئة"
        ElseIf pbc.EditValue = 80 Then
            lbl_status.Text = "جاري تسجيل الدخول"
        ElseIf pbc.EditValue = 100 Then
            Update_db()
        End If

    End Sub


End Class