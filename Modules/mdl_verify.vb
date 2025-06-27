Imports System.Management
Imports DevExpress.XtraEditors


Module mdl_verify

    Function get_USB_serial(lbl_usb As TextBox, cmb As Windows.Forms.ComboBox)

        'Please Comment/Stop One Of Them Based On Your Needs & Rebuild The Program

        Dim collection As ManagementObjectCollection

        If cmb.SelectedItem = Nothing Then
            MsgBox("Error!! Please Choose A Protection Type")
            Exit Function
        ElseIf cmb.SelectedItem = "Hard-Drive" Then

            ' If you want to get the serial number of any connected device of type IDE    For HardDrives

            Using id = New ManagementObjectSearcher("Select * From Win32_DiskDrive Where InterfaceType='IDE'")
                collection = id.Get()
            End Using
            For Each device In collection

                lbl_usb.Text = device.GetPropertyValue("SerialNumber")
            Next

        ElseIf cmb.SelectedItem = "USB" Then
            ' If you want to get the serial number of any connected device of type IDE    For USB's

            Using id = New ManagementObjectSearcher("Select * From Win32_DiskDrive Where InterfaceType='USB'")
                collection = id.Get()
            End Using
            For Each device In collection

                lbl_usb.Text = device.GetPropertyValue("SerialNumber")
            Next
        End If







    End Function

    Function gen_code(txt_code As TextBox, txt_usb As TextBox)
        If txt_usb.Text = "" Then
            XtraMessageBox.Show("Please Connect A IDE Of Type Hard-Drives Or Type USB", "Error")
            Exit Function
        Else
            Dim no As Double
            Dim random As New Random()
            Dim n As Integer = random.[Next](0, 2000000000)

            no += n.ToString("D8") * (22 / Math.Log(1980))

            txt_code.Text = Math.Round(no)
        End If

    End Function
End Module

