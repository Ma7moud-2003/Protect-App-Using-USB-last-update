Imports DevExpress.XtraEditors
Imports System.Data.SqlClient


Partial Public Class frm_dbconfig
    Dim cmd As New SqlCommand
    Public dt As New DataTable
    Dim da As New SqlDataAdapter
    Dim dr As SqlDataReader
    Dim ds As DataSet = New DataSet
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Fill_Combo_Database()
        On Error Resume Next
        cb_db.Properties.Items.Clear()
        Dim DS As New DataSet
        Dim SqlConnection1 As SqlClient.SqlConnection = New SqlClient.SqlConnection("Data Source=" & cb_server.Text & ";Initial Catalog=tempdb;Integrated Security=SSPI;")
        Dim str As String = "SELECT DISTINCT name from master.dbo.sysdatabases where name not IN('master','msdb','tempdb' ,'model') and has_dbaccess(Name) = 1 order by name "
        Dim ADP As SqlClient.SqlDataAdapter
        ADP = New SqlClient.SqlDataAdapter(str, SqlConnection1)
        DS.Clear()
        ADP.Fill(DS)
        cb_db.Properties.Items.Clear()
        Dim i As Integer
        For i = 0 To DS.Tables(0).Rows.Count - 1
            cb_db.Properties.Items.Add(DS.Tables(0).Rows(i).Item(0))
        Next
        ADP.Dispose()
        SqlConnection1.Dispose()
    End Sub

    Sub config()
        da = New SqlDataAdapter("select * from config Order by id", Tech_Functions.con)
        ds = New DataSet
        da.Fill(ds, "config")
        da.Fill(dt)
    End Sub
    'Private Sub Check_FF__()
    '    Try
    '        check_Folder__(Txt_Conn_Folder)
    '        check_file__(Txt_CONN)
    '        check_file__(Txt_CONN_SERVER)
    '        DBinCONN(SqlDB_SCR_DB_Name__)
    '    Catch ex As Exception
    '        Dim msg As String = ""
    '        msg &= "فشل الأتصال بالسيرفر" & vbNewLine
    '        msg &= "Please try again" & vbNewLine
    '        msg &= "" & vbNewLine
    '        msg &= (ex.Message)
    '            XtraMessageBox.Show(msg, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
    '    End Try
    'End Sub
    Private Sub checker__()
        IsOk_ = True
        If cb_server.Text = String.Empty Then
            Dim msg As String = String.Empty
            msg &= "Choose/Enter Server Name" & vbNewLine
            msg &= "Please try again" & vbNewLine
            XtraMessageBox.Show(msg, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            cb_server.Focus()
            IsOk_ = False
            Exit Sub
        End If
        If cb_mode.SelectedIndex = -1 Then
            Dim msg As String = String.Empty
            msg &= "Choose/Enter Connection Type" & vbNewLine
            msg &= "Please try again" & vbNewLine
            XtraMessageBox.Show(msg, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            cb_mode.Focus()
            IsOk_ = False
            Exit Sub
        End If
        If cb_mode.SelectedIndex = 1 Then
            If txt_user.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Enter Username" & vbNewLine
                msg &= "Please try again" & vbNewLine
                XtraMessageBox.Show(msg, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                txt_user.Focus()
                IsOk_ = False
                Exit Sub
            End If
            If txt_pass.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Enter Password" & vbNewLine
                msg &= "Please try again" & vbNewLine
                XtraMessageBox.Show(msg, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                txt_pass.Focus()
                IsOk_ = False
                Exit Sub
            End If
        End If
        If cb_mode.SelectedIndex = 2 Then
            If txt_user.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Enter Username" & vbNewLine
                msg &= "Please try again" & vbNewLine
                XtraMessageBox.Show(msg, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                txt_user.Focus()
                IsOk_ = False
                Exit Sub
            End If
            If txt_pass.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Enter Password" & vbNewLine
                msg &= "Please try again" & vbNewLine
                XtraMessageBox.Show(msg, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)

                txt_pass.Focus()
                IsOk_ = False
                Exit Sub
            End If
        End If
        If cb_mode.SelectedIndex = 3 Then
            If txt_custom.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Warning" & vbNewLine
                msg &= "Enter Connection String" & vbNewLine
                XtraMessageBox.Show(msg, "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                txt_user.Focus()
                IsOk_ = False
                Exit Sub
            End If
        End If
        Server.server = cb_server.Text
        Server.mode = cb_mode.Text
        Server.db = cb_db.Text
        Server.user_name = txt_user.Text
        Server.pass = txt_pass.Text

        IsOk_ = True
    End Sub

    Private Function read_dbs() As String
        Tech_Functions.con.Close()
        Tech_Functions.con.Open()
        Tech_Functions.cmd = New SqlCommand("Select * From config", Tech_Functions.con)
        Tech_Functions.dr = Tech_Functions.cmd.ExecuteReader
        Tech_Functions.dr.Read()
        If Tech_Functions.dr.HasRows Then
            Server.server = Tech_Functions.dr("Server").ToString
            Server.db = Tech_Functions.dr("db").ToString
            Server.user_name = Tech_Functions.dr("user_name").ToString
            Server.pass = Tech_Functions.dr("password").ToString
            Server.mode = Tech_Functions.dr("mode").ToString
        End If
        Tech_Functions.dr.Close()
        Tech_Functions.con.Close()
        Return read_dbs
    End Function
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With cb_mode
            .Properties.Items.Clear()
            .Properties.Items.Add("Windows Authentication")
            .Properties.Items.Add("SQL Server Authentication")
            .Properties.Items.Add("IP Connection")
            .Properties.Items.Add("Custom Connection")
        End With
        'Check_FF__()
        LoadServer(cb_server)
        'cb_server.Text = Server.server
        'cb_mode.Text = Server.mode
        'cb_db.Text = Server.db
        'txt_user.Text = Server.user_name
        'txt_pass.Text = Server.pass
        GroupControl3.Visible = False
        gc_custom.Visible = True
        'txt_custom.Text = Server.con_string
    End Sub

    Private Sub btn_server_Click(sender As Object, e As EventArgs) Handles btn_server.Click
        ' Check_FF__()
        cb_server.Properties.Items.Clear()
        LoadServer(cb_server)
    End Sub

    Private Sub btn_test_Click(sender As Object, e As EventArgs)
        checker__()
        If IsOk_ = True Then
            If cb_mode.SelectedIndex = 0 Or cb_mode.Text = "Windows" Then
                Server.con_string = "Data Source=" & Server.server & ";Initial Catalog=" & Server.db & ";Integrated Security=True"
            End If
            If cb_mode.SelectedIndex = 1 Or cb_mode.Text = "SQL" Then
                Server.con_string = "Data Source=" & Server.server & ";Initial Catalog=" & Server.db & ";User ID=" & Server.user_name & ";Password=" & Server.pass & String.Empty
            End If
            If cb_mode.SelectedIndex = 2 Or cb_mode.Text = "IP" Then
                Server.con_string = "Data Source=" & txt_port.Text & ",1433;Network Library=DBMSSOCN;Initial Catalog=" & cb_db.Text & ";User ID=" & txt_user.Text & ";Password=" & txt_pass.Text & ";"
            End If
            If cb_mode.SelectedIndex = 3 Or cb_mode.Text = "Custom" Then
                If txt_custom.Text = String.Empty Then
                    XtraMessageBox.Show("Warning" + Environment.NewLine + "Enter Connection String", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                    txt_custom.Focus()
                    Exit Sub
                Else
                    Server.con_string = txt_custom.Text
                End If
            End If
            Tech_Functions.CloseCon()
            Tech_Functions.con.ConnectionString = Server.con_string
            Tech_Functions.con.Open()
            '    Try
            '        
            '        XtraMessageBox.Show("تم الأتصال بالسيرفر بنجاح", "عملية ناجحة", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            '    Catch ex As Exception
            '        XtraMessageBox.Show("فشل الأتصال بالسيرفر" + Environment.NewLine + "Please try again", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            '    End Try
            'End If
        Else
            Exit Sub
        End If
        'My.Settings.Save()
    End Sub
    Private Sub cb_server_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_server.SelectedIndexChanged
        Fill_Combo_Database()
        cb_db.Text = String.Empty
        cb_mode.Text = String.Empty
    End Sub

    Private Sub cb_mode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_mode.SelectedIndexChanged
        If cb_mode.SelectedIndex = 0 Then
            txt_user.ReadOnly = True
            txt_pass.ReadOnly = True
            txt_user.Text = String.Empty
            txt_pass.Text = String.Empty
        ElseIf cb_mode.SelectedIndex = 2 Then
            GroupControl3.Visible = True
            txt_user.ReadOnly = True
            txt_pass.ReadOnly = True
            txt_user.Text = String.Empty
            txt_pass.Text = String.Empty

        ElseIf cb_mode.SelectedIndex = 3 Then
            GroupControl3.Visible = False
            txt_user.ReadOnly = False
            txt_pass.ReadOnly = False
            txt_user.Text = String.Empty
            txt_pass.Text = String.Empty
        Else
            gc_custom.Visible = True
            cb_server.Properties.Items.Clear()
            cb_db.Properties.Items.Clear()
            GroupControl3.Visible = False
            txt_user.ReadOnly = False
            txt_pass.ReadOnly = False
            txt_user.Text = String.Empty
            txt_pass.Text = String.Empty
        End If
        Fill_Combo_Database()
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        If cb_mode.Text = "Windows Authentication" Then
            Server.server = cb_server.Text
            Server.db = cb_db.Text
            Server.user_name = txt_user.Text
            Server.pass = txt_pass.Text
            ' My.Settings.Done = True
            If cb_mode.SelectedIndex = 0 Then
                Server.mode = "Windows"
            ElseIf cb_mode.SelectedIndex = 1 Then
                Server.mode = "SQL"
            ElseIf cb_mode.SelectedIndex = 2 Then
                Server.mode = "IP"
            ElseIf cb_mode.SelectedIndex = 3 Then
                Server.mode = "Custom"
            End If
            If cb_mode.SelectedIndex = 0 Or cb_mode.Text = "Windows" Then
                Server.con_string = "Data Source=" & Server.server & ";Initial Catalog=" & Server.db & ";Integrated Security=True"
            End If
            If cb_mode.SelectedIndex = 1 Or cb_mode.Text = "SQL" Then
                Server.con_string = "Data Source=" & Server.server & ";Initial Catalog=" & Server.db & ";User ID=" & Server.user_name & ";Password=" & Server.pass & ";"
            End If
            If cb_mode.SelectedIndex = 2 Or cb_mode.Text = "IP" Then
                Server.con_string = "Data Source=" & txt_port.Text & ",1433;Network Library=DBMSSOCN;Initial Catalog=" & cb_db.Text & ";User ID=" & txt_user.Text & ";Password=" & txt_pass.Text & ";"
            End If
            If cb_mode.SelectedIndex = 3 Or cb_mode.Text = "Custom" Then
                If txt_custom.Text = String.Empty Then
                    XtraMessageBox.Show("Warning" + Environment.NewLine + "Enter Connection String", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                    txt_custom.Focus()
                    Exit Sub
                Else
                    Server.con_string = txt_custom.Text
                End If
            End If
            Tech_Functions.CloseCon()
            Tech_Functions.con.ConnectionString = Server.con_string

            'Tech_Functions.CloseCon()
            'Tech_Functions.con_db.Open()
            'cmd = New SqlCommand("Truncate Table config", Tech_Functions.con_db)
            'cmd.ExecuteNonQuery()
            'Tech_Functions.con_db.Close()

            'Tech_Functions.CloseCon()
            'Tech_Functions.con_db.Open()
            'cmd = New SqlCommand("Truncate Table dbs", Tech_Functions.con_db)
            'cmd.ExecuteNonQuery()
            'Tech_Functions.con_db.Close()

            If txt_namedb.Text = String.Empty Then
                XtraMessageBox.Show("Warning" + Environment.NewLine + "Enter File Name", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                txt_namedb.Focus()
                Exit Sub
            Else
                For i As Integer = 0 To dt.Rows.Count - 1
                    If txt_namedb.Text = dt.Rows(i).Item("db_name").ToString Then
                        XtraMessageBox.Show("Error:2400301" & vbNewLine & "The FileName Is Exsits. Please Write A New One", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
                        txt_namedb.Select()
                        Exit Sub

                    End If
                Next

                If Tech_Functions.con_db.State = ConnectionState.Open Then
                    Tech_Functions.con_db.Close()
                End If
                cmd = New SqlCommand("Insert Into config(Server,db,user_name,password,mode,db_name) Values(@Server,@db,@user_name,@password,@mode,@db_name)", Tech_Functions.con_db)
                cmd.Parameters.Add("@Server", SqlDbType.NVarChar).Value = txt_user.Text
                cmd.Parameters.Add("@db", SqlDbType.NVarChar).Value = Server.db
                cmd.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = Server.user_name
                cmd.Parameters.Add("@password", SqlDbType.NVarChar).Value = Server.pass
                cmd.Parameters.Add("@mode", SqlDbType.NVarChar).Value = Server.mode
                cmd.Parameters.Add("@db_name", SqlDbType.NVarChar).Value = txt_namedb.Text
                Tech_Functions.con_db.Open()
                cmd.ExecuteNonQuery()
                Tech_Functions.con_db.Close()

                If Tech_Functions.con_db.State = ConnectionState.Open Then
                    Tech_Functions.con_db.Close()
                End If
                cmd = New SqlCommand("Insert Into dbs(db,con_string,db_name) Values(@db,@con_string,@db_name)", Tech_Functions.con_db)
                cmd.Parameters.Add("@db", SqlDbType.NVarChar).Value = Server.db
                cmd.Parameters.Add("@con_string", SqlDbType.NVarChar).Value = Server.con_string
                cmd.Parameters.Add("@db_name", SqlDbType.NVarChar).Value = txt_namedb.Text

                Tech_Functions.con_db.Open()
                cmd.ExecuteNonQuery()
                Tech_Functions.con_db.Close()

                XtraMessageBox.Show("Successfully Saved In The Application Settings", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)

                Me.Close()
                'frm_login.Show ()
            End If

        Else

            'If txt_user.Text = "" Or txt_pass.Text = "" Or cb_db.SelectedIndex = 0 Or cb_db.SelectedIndex = 1 Then
            '    XtraMessageBox.Show("Must Enter All Required Fields", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            '    txt_user.BackColor = Color.Red
            '    txt_pass.BackColor = Color.Red
            '    Exit Sub

            If cb_mode.SelectedIndex = 2 Then
                If txt_user.Text = String.Empty Or txt_pass.Text = String.Empty Then
                    XtraMessageBox.Show("Must Enter All Required Fields", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                    txt_user.BackColor = Color.Red
                    txt_pass.BackColor = Color.Red
                    txt_port.BackColor = Color.Red
                    txt_namedb.BackColor = Color.Red
                    Exit Sub
                End If

            Else


                Server.server = cb_server.Text
                Server.db = cb_db.Text
                If cb_mode.SelectedIndex = 0 Then
                    Server.mode = "Windows"
                ElseIf cb_mode.SelectedIndex = 1 Then
                    Server.mode = "SQL"
                ElseIf cb_mode.SelectedIndex = 2 Then
                    Server.mode = "IP"
                ElseIf cb_mode.SelectedIndex = 3 Then
                    Server.mode = "Custom"
                End If
                Server.user_name = txt_user.Text
                Server.pass = txt_pass.Text
                ' My.Settings.Done = True
                My.Settings.Default.Save()
                If cb_mode.SelectedIndex = 0 Or cb_mode.Text = "Windows" Then
                    Server.con_string = "Data Source=" & Server.server & ";Initial Catalog=" & Server.db & ";Integrated Security=True"
                End If
                If cb_mode.SelectedIndex = 1 Or cb_mode.Text = "SQL" Then
                    Server.con_string = "Data Source=" & Server.server & ";Initial Catalog=" & Server.db & ";User ID=" & Server.user_name & ";Password=" & Server.pass & ";"
                End If
                If cb_mode.SelectedIndex = 2 Or cb_mode.Text = "IP" Then
                    Server.con_string = "Data Source=" & txt_port.Text & ",1433;Network Library=DBMSSOCN;Initial Catalog=" & cb_db.Text & ";User ID=" & txt_user.Text & ";Password=" & txt_pass.Text & ";"
                End If
                If cb_mode.SelectedIndex = 3 Or cb_mode.Text = "Custom" Then
                    If txt_custom.Text = String.Empty Then
                        XtraMessageBox.Show("Warning" + Environment.NewLine + "Enter Connection String", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                        txt_custom.Focus()
                        Exit Sub
                    Else
                        Server.con_string = txt_custom.Text
                    End If
                End If
                Tech_Functions.CloseCon()
                Tech_Functions.con.ConnectionString = Server.con_string
                'End If
                'Tech_Functions.CloseCon()
                'Tech_Functions.con_db.Open()
                'cmd = New SqlCommand("Truncate Table config", Tech_Functions.con_db)
                'cmd.ExecuteNonQuery()
                'Tech_Functions.con_db.Close()

                'Tech_Functions.CloseCon()
                'Tech_Functions.con_db.Open()
                'cmd = New SqlCommand("Truncate Table dbs", Tech_Functions.con_db)
                'cmd.ExecuteNonQuery()
                'Tech_Functions.con_db.Close()

                If txt_namedb.Text = String.Empty Then
                    XtraMessageBox.Show("Warning" + Environment.NewLine + "Enter File Name", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                    txt_namedb.Focus()
                    Exit Sub
                Else
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If txt_namedb.Text = dt.Rows(i).Item("db_name").ToString Then
                            XtraMessageBox.Show("Error:2400301" & vbNewLine & "The FileName Is Exsits. Please Write A New One", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
                            txt_namedb.Select()
                            Exit Sub

                        End If
                    Next

                    If Tech_Functions.con_db.State = ConnectionState.Open Then
                        Tech_Functions.con_db.Close()
                    End If
                    cmd = New SqlCommand("Insert Into config(Server,db,user_name,password,mode,db_name) Values(@Server,@db,@user_name,@password,@mode,@db_name)", Tech_Functions.con_db)
                    cmd.Parameters.Add("@Server", SqlDbType.NVarChar).Value = Server.server
                    cmd.Parameters.Add("@db", SqlDbType.NVarChar).Value = Server.db
                    cmd.Parameters.Add("@user_name", SqlDbType.NVarChar).Value = Server.user_name
                    cmd.Parameters.Add("@password", SqlDbType.NVarChar).Value = Server.pass
                    cmd.Parameters.Add("@mode", SqlDbType.NVarChar).Value = Server.mode
                    cmd.Parameters.Add("@db_name", SqlDbType.NVarChar).Value = txt_namedb.Text
                    Tech_Functions.con_db.Open()
                    cmd.ExecuteNonQuery()
                    Tech_Functions.con_db.Close()

                    If Tech_Functions.con_db.State = ConnectionState.Open Then
                        Tech_Functions.con_db.Close()
                    End If
                    cmd = New SqlCommand("Insert Into dbs(db,con_string,db_name) Values(@db,@con_string,@db_name)", Tech_Functions.con_db)
                    cmd.Parameters.Add("@db", SqlDbType.NVarChar).Value = Server.db
                    cmd.Parameters.Add("@con_string", SqlDbType.NVarChar).Value = Server.con_string
                    cmd.Parameters.Add("@db_name", SqlDbType.NVarChar).Value = txt_namedb.Text

                    Tech_Functions.con_db.Open()
                    cmd.ExecuteNonQuery()
                    Tech_Functions.con_db.Close()

                    XtraMessageBox.Show("Successfully Saved In The Application Settings", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)

                    Me.Close()
                    'frm_login.Show()
                End If
            End If
        End If

    End Sub

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub
    'Private Sub cb_db_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_db.SelectedIndexChanged
    '    txt_db.Text = cb_db.Text
    'End Sub
End Class
