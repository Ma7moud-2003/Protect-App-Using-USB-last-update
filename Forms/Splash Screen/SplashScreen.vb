Imports System.Data.SqlClient
Imports System.IO
Imports DevExpress

Public Class SplashScreen
    Dim da As New SqlDataAdapter
    Dim cmd As New SqlCommand
    Dim dr As SqlDataReader
    Dim dr2 As SqlDataReader
    Private Function read_dbs()
        Tech_Functions.con_db.Close()
        'Tech_Functions.con_db.Open()
        'cmd = New SqlCommand("Select * From config", Tech_Functions.con_db)
        'dr = cmd.ExecuteReader
        'dr.Read()
        'If dr.HasRows Then
        '    Server.server = dr("Server").ToString
        '    Server.db = dr("db").ToString
        '    Server.user_name = dr("user_name").ToString
        '    Server.pass = dr("password").ToString
        '    Server.mode = dr("mode").ToString
        'End If
        'dr.Close()
        'Tech_Functions.con_db.Close()
        Try
            Tech_Functions.con_db.Open()
            cmd = New SqlCommand("Select * From v_dbs", Tech_Functions.con_db)
            dr2 = cmd.ExecuteReader
            dr2.Read()
            If dr2.HasRows Then
                If dr2("con_string").ToString = String.Empty Then
                    frm_createdb.ShowDialog()
                    Exit Function
                    Me.Close()
                Else
                    Server.con_string = dr2("con_string").ToString
                End If

            End If
            dr2.Close()
            Tech_Functions.con_db.Close()

            Tech_Functions.con.ConnectionString = Server.con_string

        Catch ex As Exception
            frm_createdb.Show()
            Timer1.Stop()
            Exit Try
        End Try

    End Function

    Public Function Trail_App()
        If My.Settings.SDate = String.Empty Then
            My.Settings.SDate = Date.Now
        End If
        Dim sdate As Date = My.Settings.SDate
        Dim ndate As Date = Date.Now

        Dim diff As Integer = DateDiff(DateInterval.Day, sdate, ndate).ToString

        If diff > 5 Then
            MsgBox("Please Go Back To The Developer To Purchase The FullVersion")
            Application.Exit()
        Else
            Me.Show()
        End If

    End Function

    Private Sub SplashScreen_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Trail_App()

        If File.Exists(Application.StartupPath & "\Protect App Using USB_old.exe") Then
            File.Delete(Application.StartupPath & "\Protect App Using USB_old.exe")
        End If

        Me.labelCopyright.Text = "Copyright © 2022-" & DateTime.Now.Year.ToString()
        '    frm_main.LookAndFeel.LookAndFeel.SkinName = My.Settings.skin

        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        pbc.EditValue += 1
        If pbc.EditValue = 20 Then
            labelStatus.Text = "Checking For Database"
            read_dbs()
        ElseIf pbc.EditValue = 60 Then
            labelStatus.Text = "Loading"
        ElseIf pbc.EditValue = 80 Then
            labelStatus.Text = "Logging In"
        ElseIf pbc.EditValue = 100 Then
            If Server.mode = "Custom" Then
                read_dbs()
                'frm_main.Show()
                'frm_login.ShowDialog()
                Verify_USB.Show()
                frm_createdb.Close()
                Server.con_string = dr2("con_string").ToString
                Me.Close()
            Else
                read_dbs()
                'frm_main.Show()
                Verify_USB.Show()
                frm_db.Show()
                Me.Close()
                Exit Sub
            End If

        End If
        'If read_dbs() = False Then
        '    frm_cretedb.Show()
        '    Me.Close()
        'Else
        '    frm_main.Show()
        '    frm_login.Show()
        '    Me.Close()
        'End If


        'If read_dbs() = False Then
        '    frm_cretedb.Show()
        '    Me.Close()
        'End If
    End Sub
End Class
