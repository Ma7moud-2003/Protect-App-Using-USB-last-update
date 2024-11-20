<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_createdb
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_createdb))
        Me.WizardControl1 = New DevExpress.XtraWizard.WizardControl()
        Me.WelcomeWizardPage1 = New DevExpress.XtraWizard.WelcomeWizardPage()
        Me.pg_inst = New DevExpress.XtraWizard.WizardPage()
        Me.CheckEdit1 = New DevExpress.XtraEditors.CheckEdit()
        Me.MemoEdit1 = New DevExpress.XtraEditors.MemoEdit()
        Me.CompletionWizardPage1 = New DevExpress.XtraWizard.CompletionWizardPage()
        Me.pg_db = New DevExpress.XtraWizard.WizardPage()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.btn_saveuser = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.txt_password = New DevExpress.XtraEditors.TextEdit()
        Me.txt_username = New DevExpress.XtraEditors.TextEdit()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.txt_filename = New DevExpress.XtraEditors.TextEdit()
        Me.btn_createdb = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.txt_dbname = New DevExpress.XtraEditors.TextEdit()
        Me.pg_con = New DevExpress.XtraWizard.WizardPage()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.btn_save = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.btn_server = New DevExpress.XtraEditors.SimpleButton()
        Me.txt_pass = New DevExpress.XtraEditors.TextEdit()
        Me.txt_user = New DevExpress.XtraEditors.TextEdit()
        Me.cb_mode = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.cb_server = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.ToastNotificationsManager1 = New DevExpress.XtraBars.ToastNotifications.ToastNotificationsManager(Me.components)
        CType(Me.WizardControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.WizardControl1.SuspendLayout()
        Me.pg_inst.SuspendLayout()
        CType(Me.CheckEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MemoEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pg_db.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.txt_password.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_username.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.txt_filename.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_dbname.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pg_con.SuspendLayout()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.txt_pass.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_user.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_mode.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_server.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToastNotificationsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WizardControl1
        '
        Me.WizardControl1.Controls.Add(Me.WelcomeWizardPage1)
        Me.WizardControl1.Controls.Add(Me.pg_inst)
        Me.WizardControl1.Controls.Add(Me.CompletionWizardPage1)
        Me.WizardControl1.Controls.Add(Me.pg_db)
        Me.WizardControl1.Controls.Add(Me.pg_con)
        Me.WizardControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WizardControl1.HeaderImageOptions.SvgImage = CType(resources.GetObject("WizardControl1.HeaderImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.WizardControl1.ImageOptions.ImageWidth = 123
        Me.WizardControl1.Margin = New System.Windows.Forms.Padding(2)
        Me.WizardControl1.MinimumSize = New System.Drawing.Size(67, 68)
        Me.WizardControl1.Name = "WizardControl1"
        Me.WizardControl1.Pages.AddRange(New DevExpress.XtraWizard.BaseWizardPage() {Me.WelcomeWizardPage1, Me.pg_inst, Me.pg_con, Me.pg_db, Me.CompletionWizardPage1})
        Me.WizardControl1.ShowHeaderImage = True
        Me.WizardControl1.Size = New System.Drawing.Size(690, 458)
        '
        'WelcomeWizardPage1
        '
        Me.WelcomeWizardPage1.IntroductionText = "This wizard let you create new database for the program"
        Me.WelcomeWizardPage1.Margin = New System.Windows.Forms.Padding(2)
        Me.WelcomeWizardPage1.Name = "WelcomeWizardPage1"
        Me.WelcomeWizardPage1.Size = New System.Drawing.Size(535, 325)
        Me.WelcomeWizardPage1.Text = "Welcome to the database creation wizard"
        '
        'pg_inst
        '
        Me.pg_inst.Controls.Add(Me.CheckEdit1)
        Me.pg_inst.Controls.Add(Me.MemoEdit1)
        Me.pg_inst.DescriptionText = "Approval Of Application Terms & Conditions"
        Me.pg_inst.Margin = New System.Windows.Forms.Padding(2)
        Me.pg_inst.Name = "pg_inst"
        Me.pg_inst.Size = New System.Drawing.Size(658, 313)
        Me.pg_inst.Text = "Terms & Conditions"
        '
        'CheckEdit1
        '
        Me.CheckEdit1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.CheckEdit1.Location = New System.Drawing.Point(0, 294)
        Me.CheckEdit1.Margin = New System.Windows.Forms.Padding(2)
        Me.CheckEdit1.Name = "CheckEdit1"
        Me.CheckEdit1.Properties.Caption = "Approve"
        Me.CheckEdit1.Size = New System.Drawing.Size(658, 19)
        Me.CheckEdit1.TabIndex = 9
        '
        'MemoEdit1
        '
        Me.MemoEdit1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MemoEdit1.Location = New System.Drawing.Point(0, 0)
        Me.MemoEdit1.Margin = New System.Windows.Forms.Padding(2)
        Me.MemoEdit1.Name = "MemoEdit1"
        Me.MemoEdit1.Properties.Appearance.Font = New System.Drawing.Font("Arial", 18.0!)
        Me.MemoEdit1.Properties.Appearance.Options.UseFont = True
        Me.MemoEdit1.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.MemoEdit1.Size = New System.Drawing.Size(658, 313)
        Me.MemoEdit1.TabIndex = 0
        '
        'CompletionWizardPage1
        '
        Me.CompletionWizardPage1.FinishText = "You have successfully completed the wizard...Click finish to use the application"
        Me.CompletionWizardPage1.Margin = New System.Windows.Forms.Padding(2)
        Me.CompletionWizardPage1.Name = "CompletionWizardPage1"
        Me.CompletionWizardPage1.Size = New System.Drawing.Size(535, 325)
        Me.CompletionWizardPage1.Text = "Successfully Database Creation"
        '
        'pg_db
        '
        Me.pg_db.Controls.Add(Me.GroupControl2)
        Me.pg_db.Controls.Add(Me.GroupControl1)
        Me.pg_db.DescriptionText = "Create Database Of SQL Type & Saving Admin User Data"
        Me.pg_db.Margin = New System.Windows.Forms.Padding(2)
        Me.pg_db.Name = "pg_db"
        Me.pg_db.Size = New System.Drawing.Size(658, 313)
        Me.pg_db.Text = "Database Creation & User Creation"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.btn_saveuser)
        Me.GroupControl2.Controls.Add(Me.LabelControl7)
        Me.GroupControl2.Controls.Add(Me.LabelControl8)
        Me.GroupControl2.Controls.Add(Me.txt_password)
        Me.GroupControl2.Controls.Add(Me.txt_username)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 143)
        Me.GroupControl2.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(658, 170)
        Me.GroupControl2.TabIndex = 1
        Me.GroupControl2.Text = "Admin User Creation"
        '
        'btn_saveuser
        '
        Me.btn_saveuser.Enabled = False
        Me.btn_saveuser.ImageOptions.SvgImage = CType(resources.GetObject("btn_saveuser.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_saveuser.Location = New System.Drawing.Point(462, 119)
        Me.btn_saveuser.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_saveuser.Name = "btn_saveuser"
        Me.btn_saveuser.Size = New System.Drawing.Size(188, 36)
        Me.btn_saveuser.TabIndex = 38
        Me.btn_saveuser.Text = "Save Admin User Data"
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseTextOptions = True
        Me.LabelControl7.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl7.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl7.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl7.Location = New System.Drawing.Point(35, 81)
        Me.LabelControl7.Margin = New System.Windows.Forms.Padding(4)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(175, 27)
        Me.LabelControl7.TabIndex = 36
        Me.LabelControl7.Text = "Password"
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Appearance.Options.UseTextOptions = True
        Me.LabelControl8.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl8.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl8.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl8.Location = New System.Drawing.Point(35, 43)
        Me.LabelControl8.Margin = New System.Windows.Forms.Padding(4)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(175, 27)
        Me.LabelControl8.TabIndex = 37
        Me.LabelControl8.Text = "Username"
        '
        'txt_password
        '
        Me.txt_password.Enabled = False
        Me.txt_password.Location = New System.Drawing.Point(236, 76)
        Me.txt_password.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_password.Name = "txt_password"
        Me.txt_password.Properties.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_password.Properties.Appearance.Options.UseFont = True
        Me.txt_password.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_password.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_password.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_password.Properties.UseSystemPasswordChar = True
        Me.txt_password.Size = New System.Drawing.Size(303, 22)
        Me.txt_password.TabIndex = 35
        '
        'txt_username
        '
        Me.txt_username.EditValue = "Admin"
        Me.txt_username.Enabled = False
        Me.txt_username.Location = New System.Drawing.Point(236, 37)
        Me.txt_username.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_username.Name = "txt_username"
        Me.txt_username.Properties.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_username.Properties.Appearance.Options.UseFont = True
        Me.txt_username.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_username.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_username.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_username.Size = New System.Drawing.Size(303, 22)
        Me.txt_username.TabIndex = 34
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.txt_filename)
        Me.GroupControl1.Controls.Add(Me.btn_createdb)
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.LabelControl6)
        Me.GroupControl1.Controls.Add(Me.txt_dbname)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(658, 143)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Database Creation"
        '
        'txt_filename
        '
        Me.txt_filename.Location = New System.Drawing.Point(225, 67)
        Me.txt_filename.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_filename.Name = "txt_filename"
        Me.txt_filename.Properties.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_filename.Properties.Appearance.Options.UseFont = True
        Me.txt_filename.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_filename.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_filename.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_filename.Size = New System.Drawing.Size(303, 22)
        Me.txt_filename.TabIndex = 35
        '
        'btn_createdb
        '
        Me.btn_createdb.ImageOptions.SvgImage = CType(resources.GetObject("btn_createdb.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_createdb.Location = New System.Drawing.Point(462, 101)
        Me.btn_createdb.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_createdb.Name = "btn_createdb"
        Me.btn_createdb.Size = New System.Drawing.Size(188, 38)
        Me.btn_createdb.TabIndex = 38
        Me.btn_createdb.Text = "Create Database"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseTextOptions = True
        Me.LabelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl3.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl3.Location = New System.Drawing.Point(26, 73)
        Me.LabelControl3.Margin = New System.Windows.Forms.Padding(4)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(175, 27)
        Me.LabelControl3.TabIndex = 36
        Me.LabelControl3.Text = "File Name"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseTextOptions = True
        Me.LabelControl6.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl6.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl6.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl6.Location = New System.Drawing.Point(26, 35)
        Me.LabelControl6.Margin = New System.Windows.Forms.Padding(4)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(175, 27)
        Me.LabelControl6.TabIndex = 37
        Me.LabelControl6.Text = "Database Name"
        '
        'txt_dbname
        '
        Me.txt_dbname.Location = New System.Drawing.Point(225, 28)
        Me.txt_dbname.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_dbname.Name = "txt_dbname"
        Me.txt_dbname.Properties.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_dbname.Properties.Appearance.Options.UseFont = True
        Me.txt_dbname.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_dbname.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_dbname.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_dbname.Size = New System.Drawing.Size(303, 22)
        Me.txt_dbname.TabIndex = 34
        '
        'pg_con
        '
        Me.pg_con.Controls.Add(Me.PanelControl1)
        Me.pg_con.DescriptionText = "Configure SQL Settings"
        Me.pg_con.Margin = New System.Windows.Forms.Padding(2)
        Me.pg_con.Name = "pg_con"
        Me.pg_con.Size = New System.Drawing.Size(658, 313)
        Me.pg_con.Text = "SQL Connection Settings"
        '
        'PanelControl1
        '
        Me.PanelControl1.AutoSize = True
        Me.PanelControl1.Controls.Add(Me.btn_save)
        Me.PanelControl1.Controls.Add(Me.LabelControl5)
        Me.PanelControl1.Controls.Add(Me.LabelControl4)
        Me.PanelControl1.Controls.Add(Me.LabelControl2)
        Me.PanelControl1.Controls.Add(Me.LabelControl1)
        Me.PanelControl1.Controls.Add(Me.btn_server)
        Me.PanelControl1.Controls.Add(Me.txt_pass)
        Me.PanelControl1.Controls.Add(Me.txt_user)
        Me.PanelControl1.Controls.Add(Me.cb_mode)
        Me.PanelControl1.Controls.Add(Me.cb_server)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Margin = New System.Windows.Forms.Padding(2)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(658, 313)
        Me.PanelControl1.TabIndex = 0
        '
        'btn_save
        '
        Me.btn_save.ImageOptions.SvgImage = CType(resources.GetObject("btn_save.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_save.Location = New System.Drawing.Point(432, 228)
        Me.btn_save.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(188, 32)
        Me.btn_save.TabIndex = 33
        Me.btn_save.Text = "Save Configuration Settings"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseTextOptions = True
        Me.LabelControl5.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl5.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl5.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl5.Location = New System.Drawing.Point(32, 180)
        Me.LabelControl5.Margin = New System.Windows.Forms.Padding(4)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(175, 27)
        Me.LabelControl5.TabIndex = 29
        Me.LabelControl5.Text = "Password"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseTextOptions = True
        Me.LabelControl4.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl4.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl4.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl4.Location = New System.Drawing.Point(32, 142)
        Me.LabelControl4.Margin = New System.Windows.Forms.Padding(4)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(175, 27)
        Me.LabelControl4.TabIndex = 30
        Me.LabelControl4.Text = "Username"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseTextOptions = True
        Me.LabelControl2.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl2.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl2.Location = New System.Drawing.Point(32, 89)
        Me.LabelControl2.Margin = New System.Windows.Forms.Padding(4)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(175, 27)
        Me.LabelControl2.TabIndex = 31
        Me.LabelControl2.Text = "Connection Type"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseTextOptions = True
        Me.LabelControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl1.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.LabelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl1.Location = New System.Drawing.Point(32, 36)
        Me.LabelControl1.Margin = New System.Windows.Forms.Padding(4)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(175, 27)
        Me.LabelControl1.TabIndex = 32
        Me.LabelControl1.Text = "Server Name"
        '
        'btn_server
        '
        Me.btn_server.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_server.Appearance.Options.UseFont = True
        Me.btn_server.Appearance.Options.UseTextOptions = True
        Me.btn_server.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.btn_server.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.btn_server.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btn_server.ImageOptions.SvgImage = CType(resources.GetObject("btn_server.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_server.Location = New System.Drawing.Point(540, 31)
        Me.btn_server.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_server.Name = "btn_server"
        Me.btn_server.Size = New System.Drawing.Size(40, 31)
        Me.btn_server.TabIndex = 24
        Me.btn_server.ToolTip = "Refresh"
        '
        'txt_pass
        '
        Me.txt_pass.Location = New System.Drawing.Point(232, 175)
        Me.txt_pass.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_pass.Name = "txt_pass"
        Me.txt_pass.Properties.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_pass.Properties.Appearance.Options.UseFont = True
        Me.txt_pass.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_pass.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_pass.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_pass.Properties.UseSystemPasswordChar = True
        Me.txt_pass.Size = New System.Drawing.Size(303, 22)
        Me.txt_pass.TabIndex = 23
        '
        'txt_user
        '
        Me.txt_user.Location = New System.Drawing.Point(232, 136)
        Me.txt_user.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_user.Name = "txt_user"
        Me.txt_user.Properties.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_user.Properties.Appearance.Options.UseFont = True
        Me.txt_user.Properties.Appearance.Options.UseTextOptions = True
        Me.txt_user.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txt_user.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.txt_user.Size = New System.Drawing.Size(303, 22)
        Me.txt_user.TabIndex = 22
        '
        'cb_mode
        '
        Me.cb_mode.Location = New System.Drawing.Point(232, 86)
        Me.cb_mode.Margin = New System.Windows.Forms.Padding(4)
        Me.cb_mode.Name = "cb_mode"
        Me.cb_mode.Properties.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_mode.Properties.Appearance.Options.UseFont = True
        Me.cb_mode.Properties.Appearance.Options.UseTextOptions = True
        Me.cb_mode.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_mode.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.cb_mode.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_mode.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cb_mode.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cb_mode.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_mode.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_mode.Size = New System.Drawing.Size(303, 22)
        Me.cb_mode.TabIndex = 21
        '
        'cb_server
        '
        Me.cb_server.Location = New System.Drawing.Point(232, 33)
        Me.cb_server.Margin = New System.Windows.Forms.Padding(4)
        Me.cb_server.Name = "cb_server"
        Me.cb_server.Properties.Appearance.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_server.Properties.Appearance.Options.UseFont = True
        Me.cb_server.Properties.Appearance.Options.UseTextOptions = True
        Me.cb_server.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_server.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.cb_server.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_server.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cb_server.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cb_server.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_server.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_server.Size = New System.Drawing.Size(300, 22)
        Me.cb_server.TabIndex = 20
        '
        'ToastNotificationsManager1
        '
        Me.ToastNotificationsManager1.ApplicationId = "a141eb8d-04b0-4fca-a578-055d3240238e"
        Me.ToastNotificationsManager1.Notifications.AddRange(New DevExpress.XtraBars.ToastNotifications.IToastNotificationProperties() {New DevExpress.XtraBars.ToastNotifications.ToastNotification("b17b6dfa-95b0-4dff-8f9e-03149cf68286", CType(resources.GetObject("ToastNotificationsManager1.Notifications"), System.Drawing.Image), "Warning", "Must enter username", "Must enter password", DevExpress.XtraBars.ToastNotifications.ToastNotificationSound.SMS, DevExpress.XtraBars.ToastNotifications.ToastNotificationDuration.[Default], DevExpress.XtraBars.ToastNotifications.ToastNotificationTemplate.ImageAndText04)})
        '
        'frm_createdb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(690, 458)
        Me.Controls.Add(Me.WizardControl1)
        Me.IconOptions.SvgImage = CType(resources.GetObject("frm_createdb.IconOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frm_createdb"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Create Database"
        CType(Me.WizardControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.WizardControl1.ResumeLayout(False)
        Me.pg_inst.ResumeLayout(False)
        CType(Me.CheckEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MemoEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pg_db.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.txt_password.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_username.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.txt_filename.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_dbname.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pg_con.ResumeLayout(False)
        Me.pg_con.PerformLayout()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.txt_pass.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_user.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_mode.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_server.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToastNotificationsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents WizardControl1 As DevExpress.XtraWizard.WizardControl
    Friend WithEvents WelcomeWizardPage1 As DevExpress.XtraWizard.WelcomeWizardPage
    Friend WithEvents pg_inst As DevExpress.XtraWizard.WizardPage
    Friend WithEvents CompletionWizardPage1 As DevExpress.XtraWizard.CompletionWizardPage
    Friend WithEvents MemoEdit1 As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents CheckEdit1 As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents pg_db As DevExpress.XtraWizard.WizardPage
    Friend WithEvents pg_con As DevExpress.XtraWizard.WizardPage
    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents btn_save As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_server As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txt_pass As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txt_user As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cb_mode As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents cb_server As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btn_createdb As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_filename As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txt_dbname As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btn_saveuser As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_password As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txt_username As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ToastNotificationsManager1 As DevExpress.XtraBars.ToastNotifications.ToastNotificationsManager
End Class
