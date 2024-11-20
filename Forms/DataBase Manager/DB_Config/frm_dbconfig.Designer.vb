Partial Public Class frm_dbconfig
    Inherits DevExpress.XtraEditors.XtraForm

    ''' <summary>
    ''' Required designer variable.
    ''' </summary>
    Private components As System.ComponentModel.IContainer = Nothing

    ''' <summary>
    ''' Clean up any resources being used.
    ''' </summary>
    ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso (components IsNot Nothing) Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

#Region "Windows Form Designer generated code"

    ''' <summary>
    ''' Required method for Designer support - do not modify
    ''' the contents of this method with the code editor.
    ''' </summary>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_dbconfig))
        Me.cb_db = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.btn_server = New DevExpress.XtraEditors.SimpleButton()
        Me.txt_pass = New DevExpress.XtraEditors.TextEdit()
        Me.txt_user = New DevExpress.XtraEditors.TextEdit()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.txt_port = New DevExpress.XtraEditors.TextEdit()
        Me.btn_save = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_close = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.cb_mode = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.txt_namedb = New DevExpress.XtraEditors.TextEdit()
        Me.cb_server = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.gc_custom = New DevExpress.XtraEditors.GroupControl()
        Me.txt_custom = New DevExpress.XtraEditors.MemoEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.PanelControl2 = New DevExpress.XtraEditors.PanelControl()
        Me.PanelControl3 = New DevExpress.XtraEditors.PanelControl()
        CType(Me.cb_db.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_pass.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_user.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.txt_port.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.cb_mode.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.txt_namedb.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_server.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.gc_custom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gc_custom.SuspendLayout()
        CType(Me.txt_custom.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl2.SuspendLayout()
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl3.SuspendLayout()
        Me.SuspendLayout()
        '
        'cb_db
        '
        Me.cb_db.Location = New System.Drawing.Point(359, 190)
        Me.cb_db.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cb_db.Name = "cb_db"
        Me.cb_db.Properties.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_db.Properties.Appearance.Options.UseFont = True
        Me.cb_db.Properties.Appearance.Options.UseTextOptions = True
        Me.cb_db.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_db.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.cb_db.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_db.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cb_db.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cb_db.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_db.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_db.Size = New System.Drawing.Size(624, 44)
        Me.cb_db.TabIndex = 2
        '
        'btn_server
        '
        Me.btn_server.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_server.Appearance.Options.UseFont = True
        Me.btn_server.Appearance.Options.UseTextOptions = True
        Me.btn_server.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.btn_server.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.btn_server.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btn_server.ImageOptions.SvgImage = CType(resources.GetObject("btn_server.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_server.Location = New System.Drawing.Point(865, 55)
        Me.btn_server.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btn_server.Name = "btn_server"
        Me.btn_server.Size = New System.Drawing.Size(82, 45)
        Me.btn_server.TabIndex = 11
        '
        'txt_pass
        '
        Me.txt_pass.Location = New System.Drawing.Point(359, 300)
        Me.txt_pass.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txt_pass.Name = "txt_pass"
        Me.txt_pass.Properties.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_pass.Properties.Appearance.Options.UseFont = True
        Me.txt_pass.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_pass.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_pass.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_pass.Size = New System.Drawing.Size(624, 44)
        Me.txt_pass.TabIndex = 4
        '
        'txt_user
        '
        Me.txt_user.Location = New System.Drawing.Point(359, 243)
        Me.txt_user.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txt_user.Name = "txt_user"
        Me.txt_user.Properties.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_user.Properties.Appearance.Options.UseFont = True
        Me.txt_user.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_user.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_user.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_user.Size = New System.Drawing.Size(624, 44)
        Me.txt_user.TabIndex = 3
        '
        'GroupControl3
        '
        Me.GroupControl3.Controls.Add(Me.LabelControl7)
        Me.GroupControl3.Controls.Add(Me.txt_port)
        Me.GroupControl3.Location = New System.Drawing.Point(3, 704)
        Me.GroupControl3.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(1004, 106)
        Me.GroupControl3.TabIndex = 45
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Sylfaen", 15.0!)
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseTextOptions = True
        Me.LabelControl7.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl7.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl7.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl7.Dock = System.Windows.Forms.DockStyle.Left
        Me.LabelControl7.Location = New System.Drawing.Point(2, 36)
        Me.LabelControl7.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(140, 68)
        Me.LabelControl7.TabIndex = 20
        Me.LabelControl7.Text = "IP"
        '
        'txt_port
        '
        Me.txt_port.Dock = System.Windows.Forms.DockStyle.Right
        Me.txt_port.Location = New System.Drawing.Point(189, 36)
        Me.txt_port.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txt_port.Name = "txt_port"
        Me.txt_port.Properties.Appearance.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_port.Properties.Appearance.Options.UseFont = True
        Me.txt_port.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_port.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_port.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_port.Properties.AutoHeight = False
        Me.txt_port.Size = New System.Drawing.Size(813, 68)
        Me.txt_port.TabIndex = 0
        '
        'btn_save
        '
        Me.btn_save.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_save.Appearance.Options.UseFont = True
        Me.btn_save.Appearance.Options.UseTextOptions = True
        Me.btn_save.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.btn_save.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.btn_save.Dock = System.Windows.Forms.DockStyle.Left
        Me.btn_save.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight
        Me.btn_save.ImageOptions.SvgImage = CType(resources.GetObject("btn_save.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_save.Location = New System.Drawing.Point(2, 36)
        Me.btn_save.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(330, 88)
        Me.btn_save.TabIndex = 0
        Me.btn_save.Text = "Save"
        '
        'btn_close
        '
        Me.btn_close.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_close.Appearance.Options.UseFont = True
        Me.btn_close.Appearance.Options.UseTextOptions = True
        Me.btn_close.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.btn_close.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.btn_close.Dock = System.Windows.Forms.DockStyle.Right
        Me.btn_close.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight
        Me.btn_close.ImageOptions.SvgImage = CType(resources.GetObject("btn_close.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_close.Location = New System.Drawing.Point(673, 36)
        Me.btn_close.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btn_close.Name = "btn_close"
        Me.btn_close.Size = New System.Drawing.Size(330, 88)
        Me.btn_close.TabIndex = 1
        Me.btn_close.Text = "Exit"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.btn_save)
        Me.GroupControl2.Controls.Add(Me.btn_close)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.GroupControl2.Location = New System.Drawing.Point(2, -28)
        Me.GroupControl2.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1005, 126)
        Me.GroupControl2.TabIndex = 44
        '
        'cb_mode
        '
        Me.cb_mode.Location = New System.Drawing.Point(359, 134)
        Me.cb_mode.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cb_mode.Name = "cb_mode"
        Me.cb_mode.Properties.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_mode.Properties.Appearance.Options.UseFont = True
        Me.cb_mode.Properties.Appearance.Options.UseTextOptions = True
        Me.cb_mode.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_mode.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.cb_mode.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_mode.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cb_mode.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cb_mode.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_mode.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_mode.Size = New System.Drawing.Size(624, 44)
        Me.cb_mode.TabIndex = 1
        '
        'GroupControl1
        '
        Me.GroupControl1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupControl1.Controls.Add(Me.LabelControl9)
        Me.GroupControl1.Controls.Add(Me.LabelControl5)
        Me.GroupControl1.Controls.Add(Me.LabelControl4)
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.cb_db)
        Me.GroupControl1.Controls.Add(Me.txt_namedb)
        Me.GroupControl1.Controls.Add(Me.btn_server)
        Me.GroupControl1.Controls.Add(Me.txt_pass)
        Me.GroupControl1.Controls.Add(Me.txt_user)
        Me.GroupControl1.Controls.Add(Me.cb_mode)
        Me.GroupControl1.Controls.Add(Me.cb_server)
        Me.GroupControl1.Location = New System.Drawing.Point(6, 118)
        Me.GroupControl1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(996, 409)
        Me.GroupControl1.TabIndex = 43
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Appearance.Options.UseTextOptions = True
        Me.LabelControl9.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl9.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl9.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl9.Location = New System.Drawing.Point(9, 356)
        Me.LabelControl9.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(262, 39)
        Me.LabelControl9.TabIndex = 20
        Me.LabelControl9.Text = "File Name"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseTextOptions = True
        Me.LabelControl5.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl5.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl5.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl5.Location = New System.Drawing.Point(9, 302)
        Me.LabelControl5.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(262, 39)
        Me.LabelControl5.TabIndex = 21
        Me.LabelControl5.Text = "Password"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseTextOptions = True
        Me.LabelControl4.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl4.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl4.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl4.Location = New System.Drawing.Point(9, 246)
        Me.LabelControl4.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(262, 39)
        Me.LabelControl4.TabIndex = 22
        Me.LabelControl4.Text = "Username"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseTextOptions = True
        Me.LabelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl3.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl3.Location = New System.Drawing.Point(9, 190)
        Me.LabelControl3.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(262, 39)
        Me.LabelControl3.TabIndex = 23
        Me.LabelControl3.Text = "Database Name"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseTextOptions = True
        Me.LabelControl2.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl2.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl2.Location = New System.Drawing.Point(9, 137)
        Me.LabelControl2.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(262, 39)
        Me.LabelControl2.TabIndex = 24
        Me.LabelControl2.Text = "Connection Type"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseTextOptions = True
        Me.LabelControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl1.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl1.Location = New System.Drawing.Point(8, 59)
        Me.LabelControl1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(262, 39)
        Me.LabelControl1.TabIndex = 19
        Me.LabelControl1.Text = "Server Name"
        '
        'txt_namedb
        '
        Me.txt_namedb.Location = New System.Drawing.Point(359, 356)
        Me.txt_namedb.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txt_namedb.Name = "txt_namedb"
        Me.txt_namedb.Properties.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_namedb.Properties.Appearance.Options.UseFont = True
        Me.txt_namedb.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_namedb.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_namedb.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_namedb.Size = New System.Drawing.Size(624, 44)
        Me.txt_namedb.TabIndex = 5
        '
        'cb_server
        '
        Me.cb_server.Location = New System.Drawing.Point(403, 57)
        Me.cb_server.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cb_server.Name = "cb_server"
        Me.cb_server.Properties.Appearance.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_server.Properties.Appearance.Options.UseFont = True
        Me.cb_server.Properties.Appearance.Options.UseTextOptions = True
        Me.cb_server.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_server.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.cb_server.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_server.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cb_server.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cb_server.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_server.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_server.Size = New System.Drawing.Size(450, 44)
        Me.cb_server.TabIndex = 0
        '
        'PanelControl1
        '
        Me.PanelControl1.Controls.Add(Me.LabelControl6)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl1.Location = New System.Drawing.Point(2, 2)
        Me.PanelControl1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(1009, 108)
        Me.PanelControl1.TabIndex = 46
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Sylfaen", 30.0!)
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseTextOptions = True
        Me.LabelControl6.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl6.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl6.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LabelControl6.Location = New System.Drawing.Point(2, 2)
        Me.LabelControl6.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(1005, 104)
        Me.LabelControl6.TabIndex = 0
        Me.LabelControl6.Text = "Database Connection Configuration"
        '
        'gc_custom
        '
        Me.gc_custom.Controls.Add(Me.txt_custom)
        Me.gc_custom.Controls.Add(Me.LabelControl8)
        Me.gc_custom.Location = New System.Drawing.Point(0, 534)
        Me.gc_custom.Margin = New System.Windows.Forms.Padding(6, 1, 6, 1)
        Me.gc_custom.Name = "gc_custom"
        Me.gc_custom.Size = New System.Drawing.Size(1004, 165)
        Me.gc_custom.TabIndex = 48
        '
        'txt_custom
        '
        Me.txt_custom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txt_custom.Location = New System.Drawing.Point(197, 36)
        Me.txt_custom.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txt_custom.Name = "txt_custom"
        Me.txt_custom.Size = New System.Drawing.Size(805, 127)
        Me.txt_custom.TabIndex = 0
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Sylfaen", 15.0!)
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Appearance.Options.UseTextOptions = True
        Me.LabelControl8.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl8.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl8.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl8.Dock = System.Windows.Forms.DockStyle.Left
        Me.LabelControl8.Location = New System.Drawing.Point(2, 36)
        Me.LabelControl8.Margin = New System.Windows.Forms.Padding(6, 1, 6, 1)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(195, 127)
        Me.LabelControl8.TabIndex = 20
        Me.LabelControl8.Text = "Connection String"
        '
        'PanelControl2
        '
        Me.PanelControl2.Controls.Add(Me.PanelControl3)
        Me.PanelControl2.Controls.Add(Me.gc_custom)
        Me.PanelControl2.Controls.Add(Me.GroupControl1)
        Me.PanelControl2.Controls.Add(Me.GroupControl3)
        Me.PanelControl2.Controls.Add(Me.PanelControl1)
        Me.PanelControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl2.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.PanelControl2.Name = "PanelControl2"
        Me.PanelControl2.Size = New System.Drawing.Size(1013, 925)
        Me.PanelControl2.TabIndex = 25
        '
        'PanelControl3
        '
        Me.PanelControl3.Controls.Add(Me.GroupControl2)
        Me.PanelControl3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelControl3.Location = New System.Drawing.Point(2, 823)
        Me.PanelControl3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.PanelControl3.Name = "PanelControl3"
        Me.PanelControl3.Size = New System.Drawing.Size(1009, 100)
        Me.PanelControl3.TabIndex = 25
        '
        'frm_dbconfig
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1013, 925)
        Me.Controls.Add(Me.PanelControl2)
        Me.IconOptions.SvgImage = CType(resources.GetObject("frm_dbconfig.IconOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.Name = "frm_dbconfig"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.cb_db.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_pass.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_user.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        CType(Me.txt_port.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.cb_mode.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.txt_namedb.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_server.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.gc_custom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gc_custom.ResumeLayout(False)
        CType(Me.txt_custom.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl2.ResumeLayout(False)
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cb_db As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents btn_server As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txt_pass As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txt_user As DevExpress.XtraEditors.TextEdit
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btn_save As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_close As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents cb_mode As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents cb_server As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents txt_port As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gc_custom As DevExpress.XtraEditors.GroupControl
    Friend WithEvents txt_custom As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_namedb As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents PanelControl2 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl3 As DevExpress.XtraEditors.PanelControl

#End Region

End Class
