<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConnStrFrm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ConnStrFrm))
        Me.GroupControl5 = New DevExpress.XtraEditors.GroupControl()
        Me.PictureEdit1 = New DevExpress.XtraEditors.PictureEdit()
        Me.ConnectBtn = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.UserPassTxt = New DevExpress.XtraEditors.TextEdit()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.UserNameTxt = New DevExpress.XtraEditors.TextEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DbNameTxt = New DevExpress.XtraEditors.TextEdit()
        Me.ServerNameTxt = New DevExpress.XtraEditors.TextEdit()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl5.SuspendLayout()
        CType(Me.PictureEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.UserPassTxt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserNameTxt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DbNameTxt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ServerNameTxt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl5
        '
        Me.GroupControl5.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl5.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.GroupControl5.CaptionImage = CType(resources.GetObject("GroupControl5.CaptionImage"), System.Drawing.Image)
        Me.GroupControl5.Controls.Add(Me.PictureEdit1)
        Me.GroupControl5.Controls.Add(Me.ConnectBtn)
        Me.GroupControl5.Controls.Add(Me.GroupBox1)
        Me.GroupControl5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl5.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl5.Name = "GroupControl5"
        Me.GroupControl5.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.GroupControl5.Size = New System.Drawing.Size(587, 284)
        Me.GroupControl5.TabIndex = 13
        '
        'PictureEdit1
        '
        Me.PictureEdit1.Cursor = System.Windows.Forms.Cursors.Default
        Me.PictureEdit1.EditValue = CType(resources.GetObject("PictureEdit1.EditValue"), Object)
        Me.PictureEdit1.Location = New System.Drawing.Point(5, 68)
        Me.PictureEdit1.Name = "PictureEdit1"
        Me.PictureEdit1.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.PictureEdit1.Properties.Appearance.Options.UseBackColor = True
        Me.PictureEdit1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PictureEdit1.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.PictureEdit1.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom
        Me.PictureEdit1.Properties.ZoomAccelerationFactor = 1.0R
        Me.PictureEdit1.Size = New System.Drawing.Size(198, 204)
        Me.PictureEdit1.TabIndex = 314
        '
        'ConnectBtn
        '
        Me.ConnectBtn.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ConnectBtn.Appearance.Options.UseFont = True
        Me.ConnectBtn.Appearance.Options.UseTextOptions = True
        Me.ConnectBtn.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.ConnectBtn.Image = CType(resources.GetObject("ConnectBtn.Image"), System.Drawing.Image)
        Me.ConnectBtn.Location = New System.Drawing.Point(209, 225)
        Me.ConnectBtn.Name = "ConnectBtn"
        Me.ConnectBtn.Size = New System.Drawing.Size(366, 47)
        Me.ConnectBtn.TabIndex = 313
        Me.ConnectBtn.Text = "الاتصال بقاعدة البيانات"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.UserPassTxt)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.UserNameTxt)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.DbNameTxt)
        Me.GroupBox1.Controls.Add(Me.ServerNameTxt)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.Black
        Me.GroupBox1.Location = New System.Drawing.Point(209, 60)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.GroupBox1.Size = New System.Drawing.Size(366, 159)
        Me.GroupBox1.TabIndex = 311
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "بيانات السيرفر وقاعدة البيانات:"
        '
        'UserPassTxt
        '
        Me.UserPassTxt.Location = New System.Drawing.Point(27, 125)
        Me.UserPassTxt.Name = "UserPassTxt"
        Me.UserPassTxt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UserPassTxt.Properties.Appearance.Options.UseFont = True
        Me.UserPassTxt.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.UserPassTxt.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.UserPassTxt.Size = New System.Drawing.Size(223, 20)
        Me.UserPassTxt.TabIndex = 317
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Simplified Arabic", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label4.Location = New System.Drawing.Point(264, 122)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 26)
        Me.Label4.TabIndex = 316
        Me.Label4.Text = "كلمة المرور:"
        '
        'UserNameTxt
        '
        Me.UserNameTxt.Location = New System.Drawing.Point(27, 95)
        Me.UserNameTxt.Name = "UserNameTxt"
        Me.UserNameTxt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UserNameTxt.Properties.Appearance.Options.UseFont = True
        Me.UserNameTxt.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.UserNameTxt.Size = New System.Drawing.Size(223, 20)
        Me.UserNameTxt.TabIndex = 315
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Simplified Arabic", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label3.Location = New System.Drawing.Point(255, 92)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 26)
        Me.Label3.TabIndex = 314
        Me.Label3.Text = "اسم المستخدم:"
        '
        'DbNameTxt
        '
        Me.DbNameTxt.Location = New System.Drawing.Point(27, 63)
        Me.DbNameTxt.Name = "DbNameTxt"
        Me.DbNameTxt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DbNameTxt.Properties.Appearance.Options.UseFont = True
        Me.DbNameTxt.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.DbNameTxt.Size = New System.Drawing.Size(223, 20)
        Me.DbNameTxt.TabIndex = 313
        '
        'ServerNameTxt
        '
        Me.ServerNameTxt.Location = New System.Drawing.Point(27, 31)
        Me.ServerNameTxt.Name = "ServerNameTxt"
        Me.ServerNameTxt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ServerNameTxt.Properties.Appearance.Options.UseFont = True
        Me.ServerNameTxt.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ServerNameTxt.Size = New System.Drawing.Size(223, 20)
        Me.ServerNameTxt.TabIndex = 312
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Simplified Arabic", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label2.Location = New System.Drawing.Point(264, 28)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 26)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "اسم السيرفر:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Simplified Arabic", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label1.Location = New System.Drawing.Point(252, 60)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 26)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "قاعدة البيانات:"
        '
        'ConnStrFrm
        '
        Me.AcceptButton = Me.ConnectBtn
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(587, 284)
        Me.Controls.Add(Me.GroupControl5)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.LookAndFeel.SkinName = "Caramel"
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ConnStrFrm"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "الاتصال بقاعدة البيانات واعدادات السيرفر"
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl5.ResumeLayout(False)
        CType(Me.PictureEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.UserPassTxt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserNameTxt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DbNameTxt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ServerNameTxt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl5 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ServerNameTxt As DevExpress.XtraEditors.TextEdit
    Friend WithEvents DbNameTxt As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ConnectBtn As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents UserPassTxt As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents UserNameTxt As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PictureEdit1 As DevExpress.XtraEditors.PictureEdit
End Class
