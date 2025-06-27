Imports DevExpress.DataProcessing.InMemoryDataProcessor.AddSurrogateOperationAlgorithm
Imports DevExpress.Diagram.Core
Imports DevExpress.Dialogs.Core
Imports DevExpress.XtraEditors
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.IO
Imports System.Text.RegularExpressions

Public Class frm_createdb
    Public str_connection_config As String
    Public str_connection_newdatabase As String
    Dim cmd As New SqlCommand

    Sub create_tb()

        Dim cn_new As New SqlConnection(str_connection_newdatabase)
        If (cn_new.State = ConnectionState.Open) Then
            cn_new.Close()
        End If
        cn_new.Open()
        Dim script As String = File.ReadAllText(Application.StartupPath + "\Database\TLOT_Protect_db.sql") 'اسم قاعدة البيانات الأساسية الخاصة بالبرنامح وليست الخاصة بعملية التفعيل
        Dim commandStrings As IEnumerable(Of String) = Regex.Split(script, "^\s*GO\s*$", (RegexOptions.Multiline Or RegexOptions.IgnoreCase))
        For Each commandString As String In commandStrings
            If (commandString.Trim <> String.Empty) Then
                Dim command = New SqlCommand(commandString, cn_new)
                command.ExecuteNonQuery()
            End If
        Next
        cn_new.Close()

        'cn_new.Open()
        'Dim script2 As String = File.ReadAllText(Application.StartupPath + "\Database\back_000.sql")
        'Dim commandStrings2 As IEnumerable(Of String) = Regex.Split(script2, "^\s*GO\s*$", (RegexOptions.Multiline Or RegexOptions.IgnoreCase))
        'For Each commandString As String In commandStrings2
        '    If (commandString.Trim <> "") Then
        '        Dim command = New SqlCommand(commandString, cn_new)
        '        command.ExecuteNonQuery()
        '    End If
        'Next
        'cn_new.Close()
    End Sub

    Sub createconfig()
        Dim Con_1 As New SqlConnection(Tech_Functions.con.ConnectionString)

        If (Con_1.State = ConnectionState.Open) Then
            Con_1.Close()
        End If
        Con_1.Open()

        If (Con_1.State = ConnectionState.Open) Then
            Con_1.Close()
        End If
        Con_1.Open()
        Dim CMD As New SqlCommand("CREATE DATABASE [Tech_config]  COLLATE  Arabic_CI_AS  ", Con_1)
        CMD.ExecuteNonQuery()
        Con_1.Close()






        Dim cn_cngig As New SqlConnection(str_connection_config)

        If (cn_cngig.State = ConnectionState.Open) Then
            cn_cngig.Close()
        End If
        cn_cngig.Open()
        Dim script As String = File.ReadAllText(Application.StartupPath + "\Database\master_dbs.sql")
        Dim commandStrings As IEnumerable(Of String) = Regex.Split(script, "^\s*GO\s*$", (RegexOptions.Multiline Or RegexOptions.IgnoreCase))
        For Each commandString As String In commandStrings
            If (commandString.Trim <> String.Empty) Then
                Dim command = New SqlCommand(commandString, cn_cngig)
                command.ExecuteNonQuery()
            End If
        Next
        cn_cngig.Close()

    End Sub
    Sub connectiondatatbase()
        'If Server.server <> "" Then
        '    str_connection_config = "Data Source=.;Initial Catalog=Lab_config;User ID=" + (Server.user_name) + ";password=" + (Server.pass) + ";Integrated Security=false"
        '    str_connection_newdatabase = "Data Source=.;Initial Catalog=" & Trim(txt_dbname.Text) & ";Integrated Security=True"

        'Else
        '
        ' Server = myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;

        str_connection_config = "Server = " & My.Settings.Server & ";Database=" & My.Settings.DB & ";User Id=" & My.Settings.User & ";Password=" & My.Settings.Pass & ";"
        str_connection_newdatabase = " Data Source=" & My.Settings.Server & ";Initial Catalog=" & Trim(txt_dbname.Text) & ";Integrated Security=True"

        'End If
    End Sub
    Private Sub checker__()
        IsOk_ = True
        If cb_server.Text = String.Empty Then
            Dim msg As String = String.Empty
            msg &= "Must Choose Server Name" & vbNewLine
            msg &= "Please Try again Later" & vbNewLine
            XtraMessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            cb_server.Focus()
            IsOk_ = False
            Exit Sub
        End If
        If cb_mode.SelectedIndex = -1 Then
            Dim msg As String = String.Empty
            msg &= "Must Choose Connection Type" & vbNewLine
            msg &= "Please Try again Later" & vbNewLine
            XtraMessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            cb_mode.Focus()
            IsOk_ = False
            Exit Sub
        End If
        If cb_mode.SelectedIndex = 1 Then
            If txt_user.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Must Enter Username" & vbNewLine
                msg &= "Please Try again Later" & vbNewLine
                XtraMessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                txt_user.Focus()
                IsOk_ = False
                Exit Sub
            End If
            If txt_pass.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Must Enter Password" & vbNewLine
                msg &= "Please Try again Later" & vbNewLine
                XtraMessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                txt_pass.Focus()
                IsOk_ = False
                Exit Sub
            End If
        End If
        If cb_mode.SelectedIndex = 2 Then
            If txt_user.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Must Enter Username" & vbNewLine
                msg &= "Please Try again Later" & vbNewLine
                XtraMessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                txt_user.Focus()
                IsOk_ = False
                Exit Sub
            End If
            If txt_pass.Text = String.Empty Then
                Dim msg As String = String.Empty
                msg &= "Must Enter Password" & vbNewLine
                msg &= "Please Try again Later" & vbNewLine
                XtraMessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)

                txt_pass.Focus()
                IsOk_ = False
                Exit Sub
            End If
        End If

        Server.server = cb_server.Text
        Server.mode = cb_mode.Text
        Server.user_name = txt_user.Text
        Server.pass = txt_pass.Text

        IsOk_ = True
    End Sub

    Private Sub frm_createdb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pg_inst.AllowNext = False
        pg_con.AllowNext = False
        pg_db.AllowNext = False

        GroupControl2.Visible = False

        txt_dbname.Text = "Tech_Protect_" & Date.Now.Day & "_" & Date.Now.Month & "_" & Date.Now.Year
        btn_server.PerformClick()

        With cb_mode
            .Properties.Items.Clear()
            .Properties.Items.Add("SQL Server Authentication")
        End With

        MemoEdit1.Text = "This wizard is very important for creating a database, and you must complete this wizard until the end until the database is created correctly" & vbNewLine & "There are many important steps to complete this process correctly and without errors" & vbNewLine & "First: You must write a name for the database" & vbNewLine & "Second: You must write a name for the user and a password for the system, and this is for the first time after creating the database" & vbNewLine & "The last and third step: You will be required to choose permissions for this user that you have created. By creating and selecting the Users screen and their permissions, they will be mandatory, but you can modify them from within the screen later. " & vbNewLine & " Note: There is a protection system for the program that gives you access to the program’s features, and it is not possible to control or access any of these features or places without the protection system. Please refer back. To the developer of the program or one of its distributors."
    End Sub

    Private Sub CheckEdit1_CheckStateChanged(sender As Object, e As EventArgs) Handles CheckEdit1.CheckStateChanged
        If CheckEdit1.CheckState = CheckState.Checked Then
            pg_inst.AllowNext = True
            pg_con.AllowCancel = False
        Else
            pg_inst.AllowNext = False
        End If
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        If cb_mode.SelectedIndex = 0 And txt_user.Text <> "" And txt_pass.Text <> "" Then
            My.Settings.Server = cb_server.Text
            My.Settings.User = txt_user.Text
            My.Settings.Pass = txt_pass.Text
            My.Settings.DB = String.Empty
            My.Settings.Save()
            XtraMessageBox.Show("Successfully Saved Connection Settings...Please complete the wizard", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            pg_con.AllowNext = True
        Else
            XtraMessageBox.Show("Please enter a username & password to continue", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
            txt_user.BackColor = Color.OrangeRed
            txt_pass.BackColor = Color.OrangeRed
            ToastNotificationsManager1.ShowNotification("b17b6dfa-95b0-4dff-8f9e-03149cf68286")
            pg_con.AllowNext = False
        End If

    End Sub

    Private Sub btn_createdb_Click(sender As Object, e As EventArgs) Handles btn_createdb.Click
        Try

            Tech_Functions.CloseCon()

            If txt_dbname.Text = String.Empty Or txt_filename.Text = String.Empty Then
                XtraMessageBox.Show("Must Enter Database Name & File Name To Continue", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1)
                pg_db.AllowNext = False
                Exit Sub
            Else

                'Tech_Functions.create_db(txt_dbname.Text)
                'Server.db = txt_dbname.Text
                'My.Settings.Save()
                Tech_Functions.con.ConnectionString = "Data Source=.\sqlexpress;Integrated Security=True"
                'Tech_Functions.con.ConnectionString = "Server = " & My.Settings.Server & ";Database=" & My.Settings.DB & ";User Id=" & My.Settings.User & ";Password=" & My.Settings.Pass & ";"
                'Tech_Functions.create_tb(txt_dbname.Text)




                connectiondatatbase()



                If (Tech_Functions.con.State = ConnectionState.Open) Then
                    Tech_Functions.con.Close()
                End If
                Tech_Functions.con.Open()
                Dim dt_ As New DataTable
                dt_.Clear()
                Dim sqlAdp As SqlDataAdapter
                Dim STR_S As String = "USE MASTER select suser_sname(owner_sid) from sys.databases where name = 'Tech_config'"
                sqlAdp = New SqlDataAdapter(STR_S, Tech_Functions.con)
                sqlAdp.Fill(dt_)
                If dt_.Rows.Count > 0 Then
                    Dim STR_DBS As String = "USE Tech_config; SELECT [db] from dbs where [db] = '" & txt_dbname.Text & "'"
                    Dim sqlAdp_DBS As New SqlDataAdapter(STR_DBS, Tech_Functions.con)
                    Dim dt_Dbs As New DataTable
                    sqlAdp_DBS.Fill(dt_Dbs)
                    If dt_Dbs.Rows.Count > 0 Then
                        MsgBox("Database name already exist")
                        Exit Sub
                    End If

                Else
                    createconfig()
                End If

                If (Tech_Functions.con.State = ConnectionState.Open) Then
                    Tech_Functions.con.Close()
                End If
                Tech_Functions.con.Open()
                Dim CMD As New SqlCommand("CREATE DATABASE " & Trim(txt_dbname.Text) & "  COLLATE  Arabic_CI_AS  ", Tech_Functions.con)
                CMD.ExecuteNonQuery()
                Tech_Functions.con.Close()


                'If (Con_1.State = ConnectionState.Open) Then
                '    Con_1.Close()
                'End If


                create_tb()





            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
        Try
            Tech_Functions.CloseCon()

            Tech_Functions.con.ConnectionString = " Server = " & My.Settings.Server & ";Database=Tech_Config;User Id=" & My.Settings.User & ";Password=" & My.Settings.Pass & ";"

            Tech_Functions.cmd = New SqlCommand("Insert Into dbs(db,con_string,db_name,Server,Username,Pass) Values(@db,@con_string,@db_name,@Server,@Username,@Pass)", Tech_Functions.con)
            Tech_Functions.cmd.Parameters.Add("@db", SqlDbType.NVarChar).Value = txt_dbname.Text
            Tech_Functions.cmd.Parameters.Add("@con_string", SqlDbType.NVarChar).Value = "Data Source=" & My.Settings.Server & ";Initial Catalog=" & txt_dbname.Text & ";User ID=" & My.Settings.User & ";Password=" & My.Settings.Pass & ";Integrated Security=True"

            '" Server = " & My.Settings.Server & ";Database=" & txt_dbname.Text & ";User Id=" & My.Settings.User & ";Password=" & My.Settings.Pass & ";"
            Tech_Functions.cmd.Parameters.Add("@db_name", SqlDbType.NVarChar).Value = txt_filename.Text
            Tech_Functions.cmd.Parameters.Add("@Server", SqlDbType.NVarChar).Value = My.Settings.Server
            Tech_Functions.cmd.Parameters.Add("@Username", SqlDbType.NVarChar).Value = My.Settings.User
            Tech_Functions.cmd.Parameters.Add("@Pass", SqlDbType.NVarChar).Value = My.Settings.Pass

            Tech_Functions.con.Open()
            Tech_Functions.cmd.ExecuteNonQuery()
            Tech_Functions.con.Close()

            MessageBox.Show("File Successfully Created", "New File", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Tech_Functions.con.ConnectionString = "Data Source=" & My.Settings.Server & ";Initial Catalog=" & txt_dbname.Text & ";User ID=" & My.Settings.User & ";Password=" & My.Settings.Pass & ";Integrated Security=True"

            '"Data Source=.;Initial Catalog=" & Trim(txt_dbname.Text) & ";Integrated Security=True"
            'btn_saveuser.Enabled = True
            'txt_username.Enabled = True
            'txt_password.Enabled = True
            'txt_username.Focus()

            pg_db.AllowNext = True
            WizardControl1.GetNextControl(CompletionWizardPage1, 1)
            My.Settings.Reset()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Try
        End Try

    End Sub

    Private Sub btn_saveuser_Click(sender As Object, e As EventArgs) Handles btn_saveuser.Click
        If txt_user.Text = String.Empty Or txt_pass.Text = String.Empty Then
            XtraMessageBox.Show("Must Enter All Credentials", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
            pg_db.AllowNext = False
            Exit Sub
        Else
            Tech_Functions.CloseCon()
            Tech_Functions.con.ConnectionString = " Server = " & My.Settings.Server & ";Database=" & txt_dbname.Text & ";User Id=" & My.Settings.User & ";Password=" & My.Settings.Pass & ";"
            Tech_Functions.cmd = New SqlCommand("Insert Into users(username,password,[Barcode]
           ,[QR]
           ,[Borrow Quantities]
           ,[Item Coding]
           ,[E Verification R]
           ,[Elecrtonic Verification]
           ,[Expiry Monitoring]
           ,[Item Receive]
           ,[User Register]
           ,[Lot Verification]
           ,[Search Lot]
           ,[Verify Now]
           ,[Lot Track]
           ,[Quantity Receive]
           ,[Tracking All Quantity Used]
           ,[Quantity Loand]
           ,[Reagent Registration]
           ,[Dashboard Designer]
           ,[Description]
           ,[Lot To Lot Verification]
           ,[MSDS]
           ,[Web 1]
           ,[Backup Database]
           ,[Restore Database]
           ,[Tracking All Quantity Received]
           ,[Create Database]
           ,[Configure Database]
           ,[Receiving From Other Facility / Company]
           ,[Sending  To Other Facility / company]
           ,[Quantitys Statistic]
           ,[MSDS report]
           ,[Dashboard Details]
           ,[Leaflets]
           ,[Reagent Withdrawals]
           ,[Temp Monitoring]
           ,[Themes]
           ,[Configure Database icon]
           ,[Invoice]
           ,[Customers-Suppliers]) Values(@username,@password,@Barcode,@QR,@Borrow,@Item,@E,@Elecrtonic,@Expiry,@ItemReceive,@UserRegister,@LotVerification,@SearchLot,@VerifyNow,@LotTrack,@QuantityReceive,@TrackingAllQuantityUsed,@QuantityLoand,@ReagentRegistration,@DashboardDesigner,@Description,@Lot2,@MSDS,@Web,@Back,@Rest,@tq,@Cr_db,@Co_db,@Receiving,@Sending,@Qs,@MS_rep,@dd,@Leaflets,@rw,@Tm,@Themes,@Co_d_i,@Invoice,@cs)", Tech_Functions.con)


            Tech_Functions.cmd.Parameters.Add("@username", SqlDbType.NVarChar).Value = txt_username.Text
            Tech_Functions.cmd.Parameters.Add("@password", SqlDbType.NVarChar).Value = txt_password.Text
            Tech_Functions.cmd.Parameters.Add("@Barcode", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@QR", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Borrow", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Item", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@E", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Elecrtonic", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Expiry", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@ItemReceive", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@UserRegister", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@LotVerification", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@SearchLot", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@VerifyNow", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@LotTrack", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@QuantityReceive", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@TrackingAllQuantityUsed", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@QuantityLoand", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@ReagentRegistration", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@DashboardDesigner", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Description", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Lot2", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@MSDS", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Web", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Back", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Rest", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@tq", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Cr_db", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Co_db", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Receiving", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Sending", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Qs", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@MS_rep", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@dd", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Leaflets", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@rw", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Tm", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Themes", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Co_d_i", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@Invoice", SqlDbType.Bit).Value = True
            Tech_Functions.cmd.Parameters.Add("@cs", SqlDbType.Bit).Value = True

            Tech_Functions.con.Open()
            Tech_Functions.cmd.ExecuteNonQuery()
            Tech_Functions.con.Close()
            XtraMessageBox.Show("Successfully added username & password...Please complete the wizard", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            pg_db.AllowNext = True
            WizardControl1.GetNextControl(CompletionWizardPage1, 1)
            My.Settings.Reset()

        End If
    End Sub

    Private Sub WizardControl1_FinishClick(sender As Object, e As CancelEventArgs) Handles WizardControl1.FinishClick
        Me.Close()
        If Not Verify_USB.Visible Then
            ' If the form is not shown, then open it
            Dim frm_mainInstance As Verify_USB = New Verify_USB()
            frm_mainInstance.Show()
        End If

        If SplashScreen.Visible Then

            SplashScreen.Close()
        End If
        'frm_dbconfig.Show()
    End Sub

    Private Sub WizardControl1_CancelClick(sender As Object, e As CancelEventArgs) Handles WizardControl1.CancelClick
        Me.Close()
        '  frm_dbconfig.Show()
    End Sub

    Private Sub btn_server_Click(sender As Object, e As EventArgs) Handles btn_server.Click
        cb_server.Properties.Items.Clear()
        LoadServer(cb_server)
    End Sub


End Class