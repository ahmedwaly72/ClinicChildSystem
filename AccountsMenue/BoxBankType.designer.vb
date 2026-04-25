<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BoxBankType
    Inherits DevExpress.XtraEditors.XtraForm

    'form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows form Designer
    'It can be modified using the Windows form Designer.  

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(BoxBankType))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.ListBoxControl1 = New DevExpress.XtraEditors.ListBoxControl()
        Me.GuidText = New DevExpress.XtraEditors.TextEdit()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.TextEdit1 = New DevExpress.XtraEditors.TextEdit()
        Me.Save_PanelControl = New DevExpress.XtraEditors.PanelControl()
        Me.SaveBt = New DevExpress.XtraEditors.SimpleButton()
        Me.BackBt = New DevExpress.XtraEditors.SimpleButton()
        Me.ADD_PanelControl = New DevExpress.XtraEditors.PanelControl()
        Me.EXIET = New DevExpress.XtraEditors.SimpleButton()
        Me.AddBT = New DevExpress.XtraEditors.SimpleButton()
        Me.DelBt = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.ListBoxControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GuidText.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Save_PanelControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Save_PanelControl.SuspendLayout()
        CType(Me.ADD_PanelControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ADD_PanelControl.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl1.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl1.Controls.Add(Me.ListBoxControl1)
        Me.GroupControl1.Controls.Add(Me.GuidText)
        Me.GroupControl1.Controls.Add(Me.GroupControl2)
        Me.GroupControl1.Controls.Add(Me.Save_PanelControl)
        Me.GroupControl1.Controls.Add(Me.ADD_PanelControl)
        Me.GroupControl1.Location = New System.Drawing.Point(7, 7)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.GroupControl1.Size = New System.Drawing.Size(686, 363)
        Me.GroupControl1.TabIndex = 1
        Me.GroupControl1.Text = "تسجيل انواع الصناديق او البنوك بالشركة"
        '
        'ListBoxControl1
        '
        Me.ListBoxControl1.Appearance.Options.UseBackColor = True
        Me.ListBoxControl1.Appearance.Options.UseBorderColor = True
        Me.ListBoxControl1.Appearance.Options.UseFont = True
        Me.ListBoxControl1.Appearance.Options.UseForeColor = True
        Me.ListBoxControl1.Appearance.Options.UseTextOptions = True
        Me.ListBoxControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.ListBoxControl1.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.ListBoxControl1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ListBoxControl1.Cursor = System.Windows.Forms.Cursors.Default
        Me.ListBoxControl1.DisplayMember = "name"
        Me.ListBoxControl1.Location = New System.Drawing.Point(20, 36)
        Me.ListBoxControl1.Name = "ListBoxControl1"
        Me.ListBoxControl1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ListBoxControl1.Size = New System.Drawing.Size(252, 318)
        Me.ListBoxControl1.SortOrder = System.Windows.Forms.SortOrder.Ascending
        Me.ListBoxControl1.TabIndex = 12
        Me.ListBoxControl1.ValueMember = "guid"
        '
        'GuidText
        '
        Me.GuidText.EditValue = ""
        Me.GuidText.Location = New System.Drawing.Point(89, 142)
        Me.GuidText.Name = "GuidText"
        Me.GuidText.Size = New System.Drawing.Size(53, 20)
        Me.GuidText.TabIndex = 13
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl2.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl2.Controls.Add(Me.LabelControl2)
        Me.GroupControl2.Controls.Add(Me.TextEdit1)
        Me.GroupControl2.Location = New System.Drawing.Point(300, 145)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(371, 118)
        Me.GroupControl2.TabIndex = 9
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(259, 40)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(106, 13)
        Me.LabelControl2.TabIndex = 9
        Me.LabelControl2.Text = "اسم الصندوق او البنك:"
        '
        'TextEdit1
        '
        Me.TextEdit1.Location = New System.Drawing.Point(39, 59)
        Me.TextEdit1.Name = "TextEdit1"
        Me.TextEdit1.Properties.MaxLength = 200
        Me.TextEdit1.Size = New System.Drawing.Size(326, 20)
        Me.TextEdit1.TabIndex = 7
        '
        'Save_PanelControl
        '
        Me.Save_PanelControl.Controls.Add(Me.SaveBt)
        Me.Save_PanelControl.Controls.Add(Me.BackBt)
        Me.Save_PanelControl.Location = New System.Drawing.Point(416, 89)
        Me.Save_PanelControl.Name = "Save_PanelControl"
        Me.Save_PanelControl.Size = New System.Drawing.Size(139, 31)
        Me.Save_PanelControl.TabIndex = 6
        '
        'SaveBt
        '
        Me.SaveBt.Image = Global.EMRClinic.My.Resources.Resources.Save_16x16
        Me.SaveBt.Location = New System.Drawing.Point(74, 4)
        Me.SaveBt.Name = "SaveBt"
        Me.SaveBt.Size = New System.Drawing.Size(60, 22)
        Me.SaveBt.TabIndex = 5
        Me.SaveBt.Text = "حفظ"
        '
        'BackBt
        '
        Me.BackBt.Image = Global.EMRClinic.My.Resources.Resources.Reset_16x16
        Me.BackBt.Location = New System.Drawing.Point(8, 4)
        Me.BackBt.Name = "BackBt"
        Me.BackBt.Size = New System.Drawing.Size(60, 22)
        Me.BackBt.TabIndex = 6
        Me.BackBt.Text = "تراجع"
        '
        'ADD_PanelControl
        '
        Me.ADD_PanelControl.Controls.Add(Me.EXIET)
        Me.ADD_PanelControl.Controls.Add(Me.AddBT)
        Me.ADD_PanelControl.Controls.Add(Me.DelBt)
        Me.ADD_PanelControl.Location = New System.Drawing.Point(375, 53)
        Me.ADD_PanelControl.Name = "ADD_PanelControl"
        Me.ADD_PanelControl.Size = New System.Drawing.Size(209, 31)
        Me.ADD_PanelControl.TabIndex = 5
        '
        'EXIET
        '
        Me.EXIET.Image = Global.EMRClinic.My.Resources.Resources.exitt
        Me.EXIET.Location = New System.Drawing.Point(5, 4)
        Me.EXIET.Name = "EXIET"
        Me.EXIET.Size = New System.Drawing.Size(60, 22)
        Me.EXIET.TabIndex = 5
        Me.EXIET.Text = "خروج"
        '
        'AddBT
        '
        Me.AddBT.Image = Global.EMRClinic.My.Resources.Resources.Add_16x16
        Me.AddBT.Location = New System.Drawing.Point(138, 5)
        Me.AddBT.Name = "AddBT"
        Me.AddBT.Size = New System.Drawing.Size(60, 22)
        Me.AddBT.TabIndex = 2
        Me.AddBT.Text = "اضافة"
        '
        'DelBt
        '
        Me.DelBt.Image = Global.EMRClinic.My.Resources.Resources.Delete_16x16
        Me.DelBt.Location = New System.Drawing.Point(72, 5)
        Me.DelBt.Name = "DelBt"
        Me.DelBt.Size = New System.Drawing.Size(60, 22)
        Me.DelBt.TabIndex = 4
        Me.DelBt.Text = "حذف"
        '
        'BoxBankType
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(705, 373)
        Me.Controls.Add(Me.GroupControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.LookAndFeel.SkinName = "Caramel"
        Me.Name = "BoxBankType"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "تسجيل انواع الصناديق او البنوك بالشركة"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.ListBoxControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GuidText.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Save_PanelControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Save_PanelControl.ResumeLayout(False)
        CType(Me.ADD_PanelControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ADD_PanelControl.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Save_PanelControl As DevExpress.XtraEditors.PanelControl
    Friend WithEvents SaveBt As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BackBt As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ADD_PanelControl As DevExpress.XtraEditors.PanelControl
    Friend WithEvents EXIET As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents AddBT As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DelBt As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents TextEdit1 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ListBoxControl1 As DevExpress.XtraEditors.ListBoxControl
    Friend WithEvents GuidText As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
End Class
