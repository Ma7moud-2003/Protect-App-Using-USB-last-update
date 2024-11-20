Imports DevExpress.XtraEditors
Imports Microsoft.Win32
Imports System.Data.SqlClient

Module mdl_server
    Public str As String
    Public IsOk_ As Boolean
    Public Txt_Conn_Folder As String = "DB"
    Public Txt_CONN As String = "Tech_connection.txt"
    Public Txt_CONN_SERVER As String = "Server_Config.txt"
    Public SqlDB_SCR_DB_Name__ As String = "Tech_DB.sql"
#Region "Load Data"
    'تحميل السيرفرات الموجودة على الجهاز
    Public Sub LoadServer(ByVal Combo As ComboBoxEdit)
        Try
            Dim LocalMachine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)
            Dim Rk = LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Microsoft SQL Server")
            Dim Instance = CType(Rk.GetValue("InstalledInstances"), String())
            If Instance.Length > 0 Then
                For Each Element As String In Instance
                    If Element = "MSSQLSERVER" Then
                        Combo.Properties.Items.Add(System.Environment.MachineName)
                    Else
                        Combo.Properties.Items.Add(System.Environment.MachineName + "\" + Element)
                    End If
                Next Element
            End If
        Catch ex As Exception
            Dim msg As String = String.Empty
            msg &= "تأكد من وجود برنامج" & vbNewLine
            msg &= "Microsoft sql sever" & vbNewLine
            msg &= "مثبت على جهازك وأن السيرفر يعمل بالفعل" & vbNewLine
            msg &= "ثم من فضلك أعد المحاولة مرة أخرى ..." & vbNewLine
            msg &= String.Empty & vbNewLine
            msg &= (ex.Message)
            XtraMessageBox.Show(msg, "رسالة تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
        End Try
    End Sub
#End Region
    Public Sub ADD_Database(ByVal Database As String)
        If (Tech_Functions.Con.State = ConnectionState.Open) Then
            Tech_Functions.Con.Close()
        End If
        Tech_Functions.Con.Open()
        Dim cmd As New SqlCommand(("Create Database " & Strings.Trim(Database) & String.Empty), Tech_Functions.con)
        cmd.ExecuteNonQuery()
        Tech_Functions.Con.Close()
    End Sub

    Public Sub check_Folder__(ByVal Folder_Name__ As String)
        Dim folderExists As Boolean
        folderExists = My.Computer.FileSystem.DirectoryExists(Application.StartupPath & "\" & Folder_Name__ & String.Empty)
        If folderExists = False Then
            My.Computer.FileSystem.CreateDirectory(Application.StartupPath & "\" & Folder_Name__ & String.Empty)
        Else
        End If
    End Sub
    Public Sub check_file__(ByVal File_Name__ As String)
        Dim fileExists As Boolean
        fileExists = My.Computer.FileSystem.FileExists(Application.StartupPath & "\" & Txt_Conn_Folder & "\" & File_Name__ & String.Empty)
        If fileExists = False Then
            My.Computer.FileSystem.WriteAllText(Application.StartupPath & "\" & Txt_Conn_Folder & "\" & File_Name__ & String.Empty, String.Empty, False)
        Else
        End If
    End Sub
    Public Sub DBinCONN(ByVal SqlDB_Script_Name__ As String)
        Dim fileExists1 As Boolean
        fileExists1 = My.Computer.FileSystem.FileExists(Application.StartupPath & "\" & Txt_Conn_Folder & "\" & SqlDB_Script_Name__ & String.Empty)
        Try
            If fileExists1 = False Then
                My.Computer.FileSystem.CopyFile(Application.StartupPath & "\" & SqlDB_Script_Name__ & String.Empty, Application.StartupPath & "\" & Txt_Conn_Folder & "\" & SqlDB_Script_Name__ & String.Empty)
            Else
            End If
        Catch ex As Exception
            Dim msg As String = String.Empty
            msg &= "تأكد من وجود ملف القاعدة في مجلد البرنامج" & vbNewLine
            msg &= "أو قم بنسخة يدويا إلى مجلد Database" & vbNewLine
            msg &= "من فضلك أعد المحاولة مرة أخرى ..." & vbNewLine
            msg &= String.Empty & vbNewLine
            msg &= (ex.Message)
            XtraMessageBox.Show(msg, "رسالة تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            Exit Sub
        End Try
    End Sub
End Module
