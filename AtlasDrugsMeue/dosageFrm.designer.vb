<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dosageFrm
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
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dosageFrm))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.Save_PanelControl = New DevExpress.XtraEditors.PanelControl()
        Me.SaveBt = New DevExpress.XtraEditors.SimpleButton()
        Me.ADD_PanelControl = New DevExpress.XtraEditors.PanelControl()
        Me.EXIET = New DevExpress.XtraEditors.SimpleButton()
        Me.AddBT = New DevExpress.XtraEditors.SimpleButton()
        Me.DelBt = New DevExpress.XtraEditors.SimpleButton()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextEdit2 = New DevExpress.XtraEditors.TextEdit()
        Me.TextEdit1 = New DevExpress.XtraEditors.MemoEdit()
        Me.ListBoxControl1 = New DevExpress.XtraEditors.ListBoxControl()
        Me.SimpleButton5 = New DevExpress.XtraEditors.SimpleButton()
        Me.TextSearch = New DevExpress.XtraEditors.TextEdit()
        Me.RadioContainOn = New System.Windows.Forms.RadioButton()
        Me.RadioStartWith = New System.Windows.Forms.RadioButton()
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton()
        Me.PatCount = New System.Windows.Forms.Label()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.Save_PanelControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Save_PanelControl.SuspendLayout()
        CType(Me.ADD_PanelControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ADD_PanelControl.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.TextEdit2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ListBoxControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextSearch.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl1.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl1.Controls.Add(Me.PatCount)
        Me.GroupControl1.Controls.Add(Me.SimpleButton2)
        Me.GroupControl1.Controls.Add(Me.SimpleButton5)
        Me.GroupControl1.Controls.Add(Me.TextSearch)
        Me.GroupControl1.Controls.Add(Me.RadioContainOn)
        Me.GroupControl1.Controls.Add(Me.RadioStartWith)
        Me.GroupControl1.Controls.Add(Me.Save_PanelControl)
        Me.GroupControl1.Controls.Add(Me.ADD_PanelControl)
        Me.GroupControl1.Controls.Add(Me.PictureBox1)
        Me.GroupControl1.Controls.Add(Me.GroupControl2)
        Me.GroupControl1.Controls.Add(Me.ListBoxControl1)
        Me.GroupControl1.Location = New System.Drawing.Point(5, 4)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.GroupControl1.Size = New System.Drawing.Size(725, 469)
        Me.GroupControl1.TabIndex = 1
        Me.GroupControl1.Text = " dosage وصفات الادوية "
        '
        'Save_PanelControl
        '
        Me.Save_PanelControl.Controls.Add(Me.SaveBt)
        Me.Save_PanelControl.Location = New System.Drawing.Point(472, 94)
        Me.Save_PanelControl.Name = "Save_PanelControl"
        Me.Save_PanelControl.Size = New System.Drawing.Size(139, 31)
        Me.Save_PanelControl.TabIndex = 6
        '
        'SaveBt
        '
        Me.SaveBt.Image = Global.EMRClinic.My.Resources.Resources.Save_16x16
        Me.SaveBt.Location = New System.Drawing.Point(5, 4)
        Me.SaveBt.Name = "SaveBt"
        Me.SaveBt.Size = New System.Drawing.Size(129, 22)
        Me.SaveBt.TabIndex = 5
        Me.SaveBt.Text = "حفظ"
        '
        'ADD_PanelControl
        '
        Me.ADD_PanelControl.Controls.Add(Me.EXIET)
        Me.ADD_PanelControl.Controls.Add(Me.AddBT)
        Me.ADD_PanelControl.Controls.Add(Me.DelBt)
        Me.ADD_PanelControl.Location = New System.Drawing.Point(436, 58)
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
        Me.AddBT.Location = New System.Drawing.Point(141, 4)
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
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(619, 373)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(86, 86)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 156
        Me.PictureBox1.TabStop = False
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl2.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl2.Controls.Add(Me.Label2)
        Me.GroupControl2.Controls.Add(Me.TextEdit2)
        Me.GroupControl2.Controls.Add(Me.TextEdit1)
        Me.GroupControl2.Location = New System.Drawing.Point(339, 159)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(366, 129)
        Me.GroupControl2.TabIndex = 9
        Me.GroupControl2.Text = " وصفة الادوية"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label2.Location = New System.Drawing.Point(296, 31)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Label2.Size = New System.Drawing.Size(50, 15)
        Me.Label2.TabIndex = 282
        Me.Label2.Text = "رقم االـدوز"
        '
        'TextEdit2
        '
        Me.TextEdit2.EnterMoveNextControl = True
        Me.TextEdit2.Location = New System.Drawing.Point(165, 29)
        Me.TextEdit2.Name = "TextEdit2"
        Me.TextEdit2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextEdit2.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.TextEdit2.Properties.Appearance.Options.UseFont = True
        Me.TextEdit2.Properties.Appearance.Options.UseForeColor = True
        Me.TextEdit2.Properties.Appearance.Options.UseTextOptions = True
        Me.TextEdit2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.TextEdit2.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom
        Me.TextEdit2.Properties.MaxLength = 200
        Me.TextEdit2.Properties.ReadOnly = True
        Me.TextEdit2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TextEdit2.Size = New System.Drawing.Size(97, 20)
        Me.TextEdit2.TabIndex = 281
        '
        'TextEdit1
        '
        Me.TextEdit1.Location = New System.Drawing.Point(5, 63)
        Me.TextEdit1.Name = "TextEdit1"
        Me.TextEdit1.Properties.MaxLength = 200
        Me.TextEdit1.Size = New System.Drawing.Size(349, 51)
        Me.TextEdit1.TabIndex = 7
        '
        'ListBoxControl1
        '
        Me.ListBoxControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBoxControl1.Appearance.Options.UseBackColor = True
        Me.ListBoxControl1.Appearance.Options.UseBorderColor = True
        Me.ListBoxControl1.Appearance.Options.UseFont = True
        Me.ListBoxControl1.Appearance.Options.UseForeColor = True
        Me.ListBoxControl1.Appearance.Options.UseTextOptions = True
        Me.ListBoxControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.ListBoxControl1.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.ListBoxControl1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ListBoxControl1.Cursor = System.Windows.Forms.Cursors.Default
        Me.ListBoxControl1.DisplayMember = "dosename"
        Me.ListBoxControl1.Location = New System.Drawing.Point(5, 58)
        Me.ListBoxControl1.Name = "ListBoxControl1"
        Me.ListBoxControl1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ListBoxControl1.Size = New System.Drawing.Size(318, 404)
        Me.ListBoxControl1.SortOrder = System.Windows.Forms.SortOrder.Ascending
        Me.ListBoxControl1.TabIndex = 8
        Me.ListBoxControl1.ValueMember = "doseno"
        '
        'SimpleButton5
        '
        Me.SimpleButton5.Image = CType(resources.GetObject("SimpleButton5.Image"), System.Drawing.Image)
        Me.SimpleButton5.Location = New System.Drawing.Point(58, 27)
        Me.SimpleButton5.Name = "SimpleButton5"
        Me.SimpleButton5.Size = New System.Drawing.Size(29, 21)
        Me.SimpleButton5.TabIndex = 160
        Me.SimpleButton5.ToolTip = "بحث"
        '
        'TextSearch
        '
        Me.TextSearch.EnterMoveNextControl = True
        Me.TextSearch.Location = New System.Drawing.Point(93, 28)
        Me.TextSearch.Name = "TextSearch"
        Me.TextSearch.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextSearch.Properties.Appearance.ForeColor = System.Drawing.Color.Green
        Me.TextSearch.Properties.Appearance.Options.UseFont = True
        Me.TextSearch.Properties.Appearance.Options.UseForeColor = True
        Me.TextSearch.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom
        Me.TextSearch.Properties.MaxLength = 200
        Me.TextSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.TextSearch.Size = New System.Drawing.Size(140, 20)
        Me.TextSearch.TabIndex = 159
        '
        'RadioContainOn
        '
        Me.RadioContainOn.AutoSize = True
        Me.RadioContainOn.Location = New System.Drawing.Point(239, 37)
        Me.RadioContainOn.Name = "RadioContainOn"
        Me.RadioContainOn.Size = New System.Drawing.Size(79, 17)
        Me.RadioContainOn.TabIndex = 158
        Me.RadioContainOn.Text = "يحتوي على"
        Me.RadioContainOn.UseVisualStyleBackColor = True
        '
        'RadioStartWith
        '
        Me.RadioStartWith.AutoSize = True
        Me.RadioStartWith.Checked = True
        Me.RadioStartWith.Location = New System.Drawing.Point(268, 20)
        Me.RadioStartWith.Name = "RadioStartWith"
        Me.RadioStartWith.Size = New System.Drawing.Size(50, 17)
        Me.RadioStartWith.TabIndex = 157
        Me.RadioStartWith.TabStop = True
        Me.RadioStartWith.Text = "يبدأ بـ"
        Me.RadioStartWith.UseVisualStyleBackColor = True
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Image = CType(resources.GetObject("SimpleButton2.Image"), System.Drawing.Image)
        Me.SimpleButton2.Location = New System.Drawing.Point(7, 27)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(45, 21)
        Me.SimpleButton2.TabIndex = 161
        Me.SimpleButton2.TabStop = False
        Me.SimpleButton2.Text = "الكل"
        '
        'PatCount
        '
        Me.PatCount.BackColor = System.Drawing.Color.Transparent
        Me.PatCount.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.PatCount.Location = New System.Drawing.Point(329, 443)
        Me.PatCount.Name = "PatCount"
        Me.PatCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.PatCount.Size = New System.Drawing.Size(124, 16)
        Me.PatCount.TabIndex = 278
        Me.PatCount.Text = ".."
        Me.PatCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'dosageFrm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(733, 475)
        Me.Controls.Add(Me.GroupControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.LookAndFeel.SkinName = "Caramel"
        Me.Name = "dosageFrm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " dosage وصفات الادوية "
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.Save_PanelControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Save_PanelControl.ResumeLayout(False)
        CType(Me.ADD_PanelControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ADD_PanelControl.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.TextEdit2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ListBoxControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextSearch.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents ListBoxControl1 As DevExpress.XtraEditors.ListBoxControl
    Friend WithEvents Save_PanelControl As DevExpress.XtraEditors.PanelControl
    Friend WithEvents SaveBt As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ADD_PanelControl As DevExpress.XtraEditors.PanelControl
    Friend WithEvents EXIET As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents AddBT As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DelBt As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl


    Friend WithEvents TextEdit1 As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TextEdit2 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents SimpleButton5 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TextSearch As DevExpress.XtraEditors.TextEdit
    Friend WithEvents RadioContainOn As System.Windows.Forms.RadioButton
    Friend WithEvents RadioStartWith As System.Windows.Forms.RadioButton
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PatCount As System.Windows.Forms.Label

End Class
