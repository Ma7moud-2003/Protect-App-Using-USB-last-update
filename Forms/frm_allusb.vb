Imports System.IO
Imports System.Management

Public Class frm_allusb
    Function get_usb()

        Dim collection As ManagementObjectCollection

        ' Initialize the ManagementObjectSearcher with the query
        Using searcher As New ManagementObjectSearcher("Select * From Win32_DiskDrive")
            collection = searcher.Get()
        End Using

        ' Create a DataTable to hold the data
        Dim dt As New DataTable()

        ' Add columns to the DataTable for each property you want to display
        ' Here, I'm using a generic approach where you add columns dynamically based on the properties
        Dim firstObject As ManagementObject = collection.Cast(Of ManagementObject)().FirstOrDefault()
        If firstObject IsNot Nothing Then
            For Each prop As PropertyData In firstObject.Properties
                dt.Columns.Add(prop.Name, GetType(String))
            Next
        End If

        ' Populate the DataTable with the data from each ManagementObject
        For Each device As ManagementObject In collection
            Dim row As DataRow = dt.NewRow()
            For Each prop As PropertyData In device.Properties
                row(prop.Name) = If(prop.Value IsNot Nothing, prop.Value.ToString(), String.Empty)
            Next
            dt.Rows.Add(row)
        Next

        ' Set the DataSource of your DataGridView to the populated DataTable
        dgv.DataSource = dt

    End Function
    Private Sub frm_allusb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        get_usb()
    End Sub

    Private Sub btn_ref_Click(sender As Object, e As EventArgs) Handles btn_ref.Click
        get_usb()
    End Sub
    '    Dim collection As ManagementObjectCollection


    '    Using id = New ManagementObjectSearcher("Select * From Win32_DiskDrive")
    '        collection = id.Get()
    '    End Using
    '    For Each device In collection
    '        ' If you want to get the serial number of any connected device of type serial
    '        dgv.DataSource = device.GetPropertyValue("*")


    '        ' If you want to connect only using the usb drive only  * Must have a uniqueid

    '        '     lbl_usb.Text = device.GetPropertyValue("signature")
    '    Next
    'End Sub
End Class