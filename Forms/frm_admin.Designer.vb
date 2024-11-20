<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_admin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_admin))
        Me.btn_sub = New System.Windows.Forms.Button()
        Me.txt_pass = New System.Windows.Forms.TextBox()
        Me.lbl_pass = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btn_sub
        '
        Me.btn_sub.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.btn_sub.Location = New System.Drawing.Point(328, 48)
        Me.btn_sub.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_sub.Name = "btn_sub"
        Me.btn_sub.Size = New System.Drawing.Size(88, 30)
        Me.btn_sub.TabIndex = 1
        Me.btn_sub.Text = "Submit"
        Me.btn_sub.UseVisualStyleBackColor = True
        '
        'txt_pass
        '
        Me.txt_pass.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!)
        Me.txt_pass.Location = New System.Drawing.Point(109, 49)
        Me.txt_pass.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_pass.Multiline = True
        Me.txt_pass.Name = "txt_pass"
        Me.txt_pass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_pass.Size = New System.Drawing.Size(199, 30)
        Me.txt_pass.TabIndex = 0
        Me.txt_pass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lbl_pass
        '
        Me.lbl_pass.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!)
        Me.lbl_pass.Location = New System.Drawing.Point(0, 50)
        Me.lbl_pass.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lbl_pass.Name = "lbl_pass"
        Me.lbl_pass.Size = New System.Drawing.Size(105, 28)
        Me.lbl_pass.TabIndex = 4
        Me.lbl_pass.Text = "Pass"
        Me.lbl_pass.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frm_admin
        '
        Me.AcceptButton = Me.btn_sub
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(436, 124)
        Me.Controls.Add(Me.btn_sub)
        Me.Controls.Add(Me.txt_pass)
        Me.Controls.Add(Me.lbl_pass)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(452, 163)
        Me.MinimumSize = New System.Drawing.Size(452, 163)
        Me.Name = "frm_admin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Admin Mode"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_sub As Button
    Friend WithEvents txt_pass As TextBox
    Friend WithEvents lbl_pass As Label
End Class
