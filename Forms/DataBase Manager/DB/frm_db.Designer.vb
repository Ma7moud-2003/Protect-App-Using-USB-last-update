<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_db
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_db))
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.PanelControl4 = New DevExpress.XtraEditors.PanelControl()
        Me.dgv = New DevExpress.XtraGrid.GridControl()
        Me.gv = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.PanelControl3 = New DevExpress.XtraEditors.PanelControl()
        Me.lbl_constring = New DevExpress.XtraEditors.MemoEdit()
        Me.PanelControl2 = New DevExpress.XtraEditors.PanelControl()
        Me.btn_cancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_newdb = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_del = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_edit = New DevExpress.XtraEditors.SimpleButton()
        Me.btn_choose = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl4.SuspendLayout()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl3.SuspendLayout()
        CType(Me.lbl_constring.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl2.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelControl1
        '
        Me.PanelControl1.AutoSize = True
        Me.PanelControl1.Controls.Add(Me.PanelControl4)
        Me.PanelControl1.Controls.Add(Me.PanelControl3)
        Me.PanelControl1.Controls.Add(Me.PanelControl2)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(697, 304)
        Me.PanelControl1.TabIndex = 0
        '
        'PanelControl4
        '
        Me.PanelControl4.Controls.Add(Me.dgv)
        Me.PanelControl4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl4.Location = New System.Drawing.Point(152, 3)
        Me.PanelControl4.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PanelControl4.Name = "PanelControl4"
        Me.PanelControl4.Size = New System.Drawing.Size(542, 230)
        Me.PanelControl4.TabIndex = 2
        '
        'dgv
        '
        Me.dgv.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgv.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dgv.Location = New System.Drawing.Point(3, 3)
        Me.dgv.MainView = Me.gv
        Me.dgv.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dgv.Name = "dgv"
        Me.dgv.Size = New System.Drawing.Size(536, 224)
        Me.dgv.TabIndex = 0
        Me.dgv.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv})
        '
        'gv
        '
        Me.gv.DetailHeight = 239
        Me.gv.GridControl = Me.dgv
        Me.gv.Name = "gv"
        Me.gv.OptionsBehavior.AlignGroupSummaryInGroupRow = DevExpress.Utils.DefaultBoolean.[False]
        Me.gv.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[False]
        Me.gv.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.[False]
        Me.gv.OptionsBehavior.Editable = False
        Me.gv.OptionsBehavior.ReadOnly = True
        Me.gv.OptionsEditForm.PopupEditFormWidth = 533
        '
        'PanelControl3
        '
        Me.PanelControl3.Controls.Add(Me.lbl_constring)
        Me.PanelControl3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelControl3.Location = New System.Drawing.Point(152, 233)
        Me.PanelControl3.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PanelControl3.Name = "PanelControl3"
        Me.PanelControl3.Size = New System.Drawing.Size(542, 68)
        Me.PanelControl3.TabIndex = 1
        Me.PanelControl3.Visible = False
        '
        'lbl_constring
        '
        Me.lbl_constring.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbl_constring.Location = New System.Drawing.Point(3, 3)
        Me.lbl_constring.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.lbl_constring.Name = "lbl_constring"
        Me.lbl_constring.Properties.Appearance.Font = New System.Drawing.Font("Sylfaen", 10.0!)
        Me.lbl_constring.Properties.Appearance.Options.UseFont = True
        Me.lbl_constring.Properties.ReadOnly = True
        Me.lbl_constring.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.lbl_constring.Size = New System.Drawing.Size(536, 62)
        Me.lbl_constring.TabIndex = 1
        '
        'PanelControl2
        '
        Me.PanelControl2.Controls.Add(Me.btn_cancel)
        Me.PanelControl2.Controls.Add(Me.btn_newdb)
        Me.PanelControl2.Controls.Add(Me.btn_del)
        Me.PanelControl2.Controls.Add(Me.btn_edit)
        Me.PanelControl2.Controls.Add(Me.btn_choose)
        Me.PanelControl2.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelControl2.Location = New System.Drawing.Point(3, 3)
        Me.PanelControl2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PanelControl2.Name = "PanelControl2"
        Me.PanelControl2.Size = New System.Drawing.Size(149, 298)
        Me.PanelControl2.TabIndex = 0
        '
        'btn_cancel
        '
        Me.btn_cancel.Dock = System.Windows.Forms.DockStyle.Top
        Me.btn_cancel.ImageOptions.SvgImage = CType(resources.GetObject("btn_cancel.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_cancel.Location = New System.Drawing.Point(3, 168)
        Me.btn_cancel.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_cancel.Name = "btn_cancel"
        Me.btn_cancel.Size = New System.Drawing.Size(143, 44)
        Me.btn_cancel.TabIndex = 5
        Me.btn_cancel.Text = "Cancel"
        '
        'btn_newdb
        '
        Me.btn_newdb.Dock = System.Windows.Forms.DockStyle.Top
        Me.btn_newdb.ImageOptions.SvgImage = CType(resources.GetObject("btn_newdb.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_newdb.Location = New System.Drawing.Point(3, 127)
        Me.btn_newdb.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_newdb.Name = "btn_newdb"
        Me.btn_newdb.Size = New System.Drawing.Size(143, 41)
        Me.btn_newdb.TabIndex = 4
        Me.btn_newdb.Text = "New"
        '
        'btn_del
        '
        Me.btn_del.Dock = System.Windows.Forms.DockStyle.Top
        Me.btn_del.ImageOptions.SvgImage = CType(resources.GetObject("btn_del.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_del.Location = New System.Drawing.Point(3, 84)
        Me.btn_del.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_del.Name = "btn_del"
        Me.btn_del.Size = New System.Drawing.Size(143, 43)
        Me.btn_del.TabIndex = 3
        Me.btn_del.Text = "Delete"
        Me.btn_del.Visible = False
        '
        'btn_edit
        '
        Me.btn_edit.Dock = System.Windows.Forms.DockStyle.Top
        Me.btn_edit.ImageOptions.SvgImage = CType(resources.GetObject("btn_edit.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_edit.Location = New System.Drawing.Point(3, 43)
        Me.btn_edit.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_edit.Name = "btn_edit"
        Me.btn_edit.Size = New System.Drawing.Size(143, 41)
        Me.btn_edit.TabIndex = 2
        Me.btn_edit.Text = "Edit"
        '
        'btn_choose
        '
        Me.btn_choose.Dock = System.Windows.Forms.DockStyle.Top
        Me.btn_choose.ImageOptions.SvgImage = CType(resources.GetObject("btn_choose.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btn_choose.Location = New System.Drawing.Point(3, 3)
        Me.btn_choose.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_choose.Name = "btn_choose"
        Me.btn_choose.Size = New System.Drawing.Size(143, 40)
        Me.btn_choose.TabIndex = 1
        Me.btn_choose.Text = "Choose"
        '
        'frm_db
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(697, 304)
        Me.Controls.Add(Me.PanelControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.IconOptions.SvgImage = CType(resources.GetObject("frm_db.IconOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MaximizeBox = False
        Me.Name = "frm_db"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Databases Files"
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl4.ResumeLayout(False)
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl3.ResumeLayout(False)
        CType(Me.lbl_constring.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl4 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl3 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl2 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents dgv As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbl_constring As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents btn_newdb As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_del As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_edit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_choose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_cancel As DevExpress.XtraEditors.SimpleButton
End Class
