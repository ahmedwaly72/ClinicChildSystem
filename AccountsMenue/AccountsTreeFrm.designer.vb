<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AccountsTreeFrm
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AccountsTreeFrm))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.BackBt = New DevExpress.XtraEditors.SimpleButton()
        Me.ParentAccTreeLookup = New DevExpress.XtraEditors.TreeListLookUpEdit()
        Me.TreeListLookUpEdit1TreeList = New DevExpress.XtraTreeList.TreeList()
        Me.TreeListColname = New DevExpress.XtraTreeList.Columns.TreeListColumn()
        Me.EndAccLookup = New DevExpress.XtraEditors.LookUpEdit()
        Me.EXIET = New DevExpress.XtraEditors.SimpleButton()
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton()
        Me.DelBt = New DevExpress.XtraEditors.SimpleButton()
        Me.SaveBt = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.AddBT = New DevExpress.XtraEditors.SimpleButton()
        Me.AccNameTxt = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.guid = New DevExpress.XtraEditors.TextEdit()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.TreeList1 = New DevExpress.XtraTreeList.TreeList()
        Me.TreeListColumn1 = New DevExpress.XtraTreeList.Columns.TreeListColumn()
        Me.FixedTxt = New DevExpress.XtraEditors.TextEdit()
        Me.treeListBand1 = New DevExpress.XtraTreeList.Columns.TreeListBand()
        Me.ImageCollection1 = New DevExpress.Utils.ImageCollection(Me.components)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.ParentAccTreeLookup.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TreeListLookUpEdit1TreeList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EndAccLookup.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccNameTxt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.guid.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.TreeList1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FixedTxt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        resources.ApplyResources(Me.GroupControl1, "GroupControl1")
        Me.GroupControl1.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl1.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl1.Controls.Add(Me.LabelControl4)
        Me.GroupControl1.Controls.Add(Me.BackBt)
        Me.GroupControl1.Controls.Add(Me.ParentAccTreeLookup)
        Me.GroupControl1.Controls.Add(Me.EndAccLookup)
        Me.GroupControl1.Controls.Add(Me.EXIET)
        Me.GroupControl1.Controls.Add(Me.SimpleButton2)
        Me.GroupControl1.Controls.Add(Me.DelBt)
        Me.GroupControl1.Controls.Add(Me.SaveBt)
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.AddBT)
        Me.GroupControl1.Controls.Add(Me.AccNameTxt)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Name = "GroupControl1"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.LabelControl4.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        resources.ApplyResources(Me.LabelControl4, "LabelControl4")
        Me.LabelControl4.Name = "LabelControl4"
        '
        'BackBt
        '
        Me.BackBt.Image = Global.EMRClinic.My.Resources.Resources.Reset_16x16
        resources.ApplyResources(Me.BackBt, "BackBt")
        Me.BackBt.Name = "BackBt"
        '
        'ParentAccTreeLookup
        '
        resources.ApplyResources(Me.ParentAccTreeLookup, "ParentAccTreeLookup")
        Me.ParentAccTreeLookup.Name = "ParentAccTreeLookup"
        Me.ParentAccTreeLookup.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(CType(resources.GetObject("ParentAccTreeLookup.Properties.Buttons"), DevExpress.XtraEditors.Controls.ButtonPredefines))})
        Me.ParentAccTreeLookup.Properties.DisplayMember = "name"
        Me.ParentAccTreeLookup.Properties.NullText = resources.GetString("ParentAccTreeLookup.Properties.NullText")
        Me.ParentAccTreeLookup.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.ParentAccTreeLookup.Properties.TreeList = Me.TreeListLookUpEdit1TreeList
        Me.ParentAccTreeLookup.Properties.ValueMember = "guid"
        '
        'TreeListLookUpEdit1TreeList
        '
        Me.TreeListLookUpEdit1TreeList.Columns.AddRange(New DevExpress.XtraTreeList.Columns.TreeListColumn() {Me.TreeListColname})
        Me.TreeListLookUpEdit1TreeList.KeyFieldName = "guid"
        resources.ApplyResources(Me.TreeListLookUpEdit1TreeList, "TreeListLookUpEdit1TreeList")
        Me.TreeListLookUpEdit1TreeList.Name = "TreeListLookUpEdit1TreeList"
        Me.TreeListLookUpEdit1TreeList.OptionsBehavior.EnableFiltering = True
        Me.TreeListLookUpEdit1TreeList.OptionsFind.AllowFindPanel = True
        Me.TreeListLookUpEdit1TreeList.OptionsFind.AlwaysVisible = True
        Me.TreeListLookUpEdit1TreeList.OptionsView.ShowIndentAsRowStyle = True
        Me.TreeListLookUpEdit1TreeList.ParentFieldName = "parentguid"
        '
        'TreeListColname
        '
        Me.TreeListColname.AppearanceHeader.Options.UseTextOptions = True
        Me.TreeListColname.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        resources.ApplyResources(Me.TreeListColname, "TreeListColname")
        Me.TreeListColname.FieldName = "name"
        Me.TreeListColname.Name = "TreeListColname"
        Me.TreeListColname.OptionsFilter.ShowEmptyDateFilter = True
        '
        'EndAccLookup
        '
        resources.ApplyResources(Me.EndAccLookup, "EndAccLookup")
        Me.EndAccLookup.Name = "EndAccLookup"
        Me.EndAccLookup.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(CType(resources.GetObject("EndAccLookup.Properties.Buttons"), DevExpress.XtraEditors.Controls.ButtonPredefines))})
        Me.EndAccLookup.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo(resources.GetString("EndAccLookup.Properties.Columns"), resources.GetString("EndAccLookup.Properties.Columns1"))})
        Me.EndAccLookup.Properties.NullText = resources.GetString("EndAccLookup.Properties.NullText")
        '
        'EXIET
        '
        Me.EXIET.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.EXIET.Image = Global.EMRClinic.My.Resources.Resources.exitt
        resources.ApplyResources(Me.EXIET, "EXIET")
        Me.EXIET.Name = "EXIET"
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Image = Global.EMRClinic.My.Resources.Resources.Convert_16x16
        resources.ApplyResources(Me.SimpleButton2, "SimpleButton2")
        Me.SimpleButton2.Name = "SimpleButton2"
        '
        'DelBt
        '
        Me.DelBt.Image = Global.EMRClinic.My.Resources.Resources.Delete_16x16
        resources.ApplyResources(Me.DelBt, "DelBt")
        Me.DelBt.Name = "DelBt"
        '
        'SaveBt
        '
        Me.SaveBt.Image = Global.EMRClinic.My.Resources.Resources.Save_16x16
        resources.ApplyResources(Me.SaveBt, "SaveBt")
        Me.SaveBt.Name = "SaveBt"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        resources.ApplyResources(Me.LabelControl3, "LabelControl3")
        Me.LabelControl3.Name = "LabelControl3"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        resources.ApplyResources(Me.LabelControl2, "LabelControl2")
        Me.LabelControl2.Name = "LabelControl2"
        '
        'AddBT
        '
        Me.AddBT.Image = Global.EMRClinic.My.Resources.Resources.Add_16x16
        resources.ApplyResources(Me.AddBT, "AddBT")
        Me.AddBT.Name = "AddBT"
        '
        'AccNameTxt
        '
        Me.AccNameTxt.EnterMoveNextControl = True
        resources.ApplyResources(Me.AccNameTxt, "AccNameTxt")
        Me.AccNameTxt.Name = "AccNameTxt"
        Me.AccNameTxt.Properties.MaxLength = 100
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        resources.ApplyResources(Me.LabelControl1, "LabelControl1")
        Me.LabelControl1.Name = "LabelControl1"
        '
        'guid
        '
        Me.guid.EnterMoveNextControl = True
        resources.ApplyResources(Me.guid, "guid")
        Me.guid.Name = "guid"
        Me.guid.Properties.MaxLength = 100
        '
        'GroupControl2
        '
        resources.ApplyResources(Me.GroupControl2, "GroupControl2")
        Me.GroupControl2.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl2.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl2.Controls.Add(Me.TreeList1)
        Me.GroupControl2.Controls.Add(Me.FixedTxt)
        Me.GroupControl2.Controls.Add(Me.guid)
        Me.GroupControl2.Name = "GroupControl2"
        '
        'TreeList1
        '
        resources.ApplyResources(Me.TreeList1, "TreeList1")
        Me.TreeList1.Columns.AddRange(New DevExpress.XtraTreeList.Columns.TreeListColumn() {Me.TreeListColumn1})
        Me.TreeList1.Cursor = System.Windows.Forms.Cursors.Default
        Me.TreeList1.KeyFieldName = "guid"
        Me.TreeList1.Name = "TreeList1"
        Me.TreeList1.OptionsBehavior.EnableFiltering = True
        Me.TreeList1.OptionsBehavior.ShowEditorOnMouseUp = True
        Me.TreeList1.OptionsDragAndDrop.DragNodesMode = DevExpress.XtraTreeList.DragNodesMode.[Single]
        Me.TreeList1.ParentFieldName = "parentguid"
        Me.TreeList1.PreviewFieldName = "name"
        '
        'TreeListColumn1
        '
        Me.TreeListColumn1.AppearanceHeader.Options.UseTextOptions = True
        Me.TreeListColumn1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        resources.ApplyResources(Me.TreeListColumn1, "TreeListColumn1")
        Me.TreeListColumn1.FieldName = "name"
        Me.TreeListColumn1.Name = "TreeListColumn1"
        Me.TreeListColumn1.OptionsColumn.AllowEdit = False
        Me.TreeListColumn1.OptionsColumn.ReadOnly = True
        Me.TreeListColumn1.OptionsFilter.FilterPopupMode = DevExpress.XtraTreeList.FilterPopupMode.List
        '
        'FixedTxt
        '
        Me.FixedTxt.EnterMoveNextControl = True
        resources.ApplyResources(Me.FixedTxt, "FixedTxt")
        Me.FixedTxt.Name = "FixedTxt"
        Me.FixedTxt.Properties.MaxLength = 100
        '
        'treeListBand1
        '
        resources.ApplyResources(Me.treeListBand1, "treeListBand1")
        '
        'ImageCollection1
        '
        resources.ApplyResources(Me.ImageCollection1, "ImageCollection1")
        Me.ImageCollection1.ImageStream = CType(resources.GetObject("ImageCollection1.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection1.Images.SetKeyName(0, "DeleteRed4.png")
        '
        'AccountsTreeFrm
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.EXIET
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.LookAndFeel.SkinName = "Caramel"
        Me.Name = "AccountsTreeFrm"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.ParentAccTreeLookup.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TreeListLookUpEdit1TreeList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EndAccLookup.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccNameTxt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.guid.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.TreeList1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FixedTxt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents AccNameTxt As DevExpress.XtraEditors.TextEdit
    Friend WithEvents SaveBt As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents EXIET As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents AddBT As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DelBt As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents EndAccLookup As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents guid As DevExpress.XtraEditors.TextEdit
    Friend WithEvents TreeList1 As DevExpress.XtraTreeList.TreeList
    Friend WithEvents treeListBand1 As DevExpress.XtraTreeList.Columns.TreeListBand
    Friend WithEvents TreeListColumn1 As DevExpress.XtraTreeList.Columns.TreeListColumn
    Friend WithEvents ImageCollection1 As DevExpress.Utils.ImageCollection
    Friend WithEvents ParentAccTreeLookup As DevExpress.XtraEditors.TreeListLookUpEdit
    Friend WithEvents TreeListLookUpEdit1TreeList As DevExpress.XtraTreeList.TreeList
    Friend WithEvents TreeListColname As DevExpress.XtraTreeList.Columns.TreeListColumn
    Friend WithEvents BackBt As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents FixedTxt As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl

End Class
