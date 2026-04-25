Option Strict Off
Imports DevExpress.XtraEditors
Imports DevExpress.Utils.Menu
Imports DevExpress.XtraGrid.Views.Grid
Imports System.Data
Imports Npgsql

Public Class DrugsListRosheta
    Dim DrugsListDetailsdt As New DataTable
    Dim bind As New BindingSource
    Private Sub EXIET_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXIET.Click
        Me.Close()
    End Sub

    Private Sub DrugsListRosheta_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        DrugsListHedFill()
    End Sub

    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub Specialist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If kindno = 1 Then
            AddBT.Enabled = allowAdd
            DelBt.Enabled = allowDel
            ' SaveBt.Enabled = allowSave
        End If
        '===========================
        RepositoryItemDrugs.DataSource = Drugstab
        Repositoryform.DataSource = Drugstab
        RepositoryItemDosage.DataSource = dosageDt

        DrugsListHedFill()

        ListHedbinding()
        '=================================

        bind.MoveLast()
        falseRoot()
        bt = 0
    End Sub
    Sub DrugsListHedFill()

        ConClss.FillDataTable(DrugsListHedDt, "SELECT * FROM drugslisthed ")
        bind.DataSource = DrugsListHedDt
        RepositoryItemLookUpEdit1.DataSource = bind
        RepositoryItemLookUpEdit2.DataSource = bind
    End Sub
    Sub ListHedbinding()
        Me.drugGroupText.DataBindings.Clear()
        Me.HedNoTextBox.DataBindings.Clear()

        Me.drugGroupText.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "druggroupname", True))
        Me.HedNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("text", bind, "hedno", True))
    End Sub
    Sub DrugsListDetailsdtFill()
        ConClss.Fill1Param(DrugsListDetailsdt, "SELECT * FROM drugslistdetalis  WHERE hedno = @Param1", Val(HedNoTextBox.Text))
        DrugsGridControl.DataSource = DrugsListDetailsdt
    End Sub
    Private Sub AddBT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBT.Click


        bt = 1
        If Not bind.Current Is Nothing Then If CType(bind.Current, DataRowView).IsNew Then Exit Sub

        MyBase.Cursor = Cursors.WaitCursor
        bind.AddNew()

        Dim obj As Object = ConClss.Select_Max("SELECT Max(hedno) FROM drugslisthed")
        If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
            HedNoTextBox.Text = (obj + 1).ToString
        Else
            HedNoTextBox.Text = "1"
        End If

        trueRoot()
        drugGroupText.Focus()
        MyBase.Cursor = Cursors.Default

    End Sub
    Sub falseRoot()
        BarLookupEdit.Enabled = True
        bar1.Enabled = True
        Bar2.Enabled = True
        bar3.Enabled = True
        bar4.Enabled = True
    End Sub
    Sub trueRoot()
        BarLookupEdit.Enabled = False
        bar1.Enabled = False
        Bar2.Enabled = False
        bar3.Enabled = False
        bar4.Enabled = False
    End Sub
    Private Sub SaveBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBt.Click
        '====================
        If kindno = 1 Then
            If allowSave = False And bt <> 1 Then XtraMessageBox.Show("ليس مسموح لك بالتعديل") : BackBt.PerformClick() : Exit Sub
        End If
        '====================


        If drugGroupText.Text = "" Then
            XtraMessageBox.Show(" يجب ادخال مسمى الوصفة ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        '=====================================================

        If DrugsGridControl.MainView.RowCount = 1 Then
            XtraMessageBox.Show(" يجب ادخال صفوف ادوية ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        '==========================================
        Dim dr As DataRow
        For Each dr In DrugsListDetailsdt.Rows
            If dr.RowState <> DataRowState.Deleted Then
                If dr("drugno") Is DBNull.Value Then
                    XtraMessageBox.Show(" احد الصفوف بدون دواء - يجب ادخال البند ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End If
            End If
        Next
        '=====================================================

        If bt = 1 Then
            Dim obj As Object = ConClss.Select_Max("SELECT Max(hedno) FROM drugslisthed")
            If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                HedNoTextBox.Text = (obj + 1).ToString
            Else
                HedNoTextBox.Text = "1"
            End If
            '=================================
            ConClss.Execute_Txt("INSERT INTO  drugslisthed (hedno,druggroupname)VALUES('" & Val(HedNoTextBox.Text) & "','" & drugGroupText.Text & "')")
        Else
            ConClss.Execute_Txt("UPDATE drugslisthed SET druggroupname= '" & drugGroupText.EditValue & "' WHERE hedno='" & Val(HedNoTextBox.Text) & "'")
        End If

        '=========================
        bind.EndEdit()
        ConClss.Update1ParamNoFill(DrugsListDetailsdt, "SELECT * FROM drugslistdetalis  WHERE hedno = @Param1", Val(HedNoTextBox.Text))
        DrugsListHedDt.AcceptChanges()
        DrugsListDetailsdtFill()

        If bt = 1 Then
            XtraMessageBox.Show("تمت عملية الاضافة بنجاح", "تاكيد", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            XtraMessageBox.Show("تمت عملية التعديل بنجاح", "تاكيد", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        bt = 0
        falseRoot()
    End Sub

    Private Sub DelBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelBt.Click
        bt = 0
        falseRoot()
        If bind.Count = 0 Then
            XtraMessageBox.Show(" لا يوجد بنود للحذف", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If CType(bind.Current, DataRowView).IsNew Then
            bind.RemoveCurrent()
            Exit Sub
        End If
        Dim dd As Integer
        dd = XtraMessageBox.Show("سوف يتم حذف هذا البند نهائيا", "حذف ملف ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If dd = 6 Then
            ConClss.Execute_Txt("delete from  drugslisthed where hedno='" & Val(HedNoTextBox.Text) & "'")
            ConClss.Execute_Txt("delete from  drugslistdetalis where hedno='" & Val(HedNoTextBox.Text) & "'")

            Dim foundRow As DataRow() = DrugsListHedDt.Select("hedno ='" & Val(HedNoTextBox.Text) & "' ")
            If foundRow.Length > 0 Then foundRow(0).Delete()

            '=========================
            bind.MoveLast()

        End If

        '======================
    End Sub


    Private Sub BackBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackBt.Click
        bind.CancelEdit()
        DrugsListDetailsdt.RejectChanges()
        falseRoot()
        bt = 0
    End Sub


    Private Sub GridView1_CellValueChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles DrugsGridView.CellValueChanged
        If e.Column.name = "coldrugNo" Then
            Dim un As Integer
            '===============
            If Not RepositoryItemDrugs.GetDataSourceValue("dosage", RepositoryItemDrugs.GetDataSourceRowIndex("drug_no", e.Value)) Is DBNull.Value Then
                un = RepositoryItemDrugs.GetDataSourceValue("dosage", RepositoryItemDrugs.GetDataSourceRowIndex("drug_no", e.Value))
                DrugsGridView.SetRowCellValue(e.RowHandle, colDosNo, un)
            End If
        End If
    End Sub

    Private Sub GridView1_InitNewRow(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.InitNewRowEventArgs) Handles DrugsGridView.InitNewRow
        If HedNoTextBox.Text = "" Then
            XtraMessageBox.Show("يجب الضغط على زر اضافة اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        '=========================
        'GridView1.SetRowCellValue(e.RowHandle, colserNo, Val(Max))
        DrugsGridView.SetRowCellValue(e.RowHandle, colHedNo, Val(HedNoTextBox.Text))

    End Sub
    Function max() As Object
        Dim maxValue As Object = 0
        maxValue = DrugsListDetailsdt.Compute("Max(ser)", "")
        If Not maxValue Is DBNull.Value Then
            maxValue = Val(maxValue) + 1
        Else
            maxValue = 0
        End If
        '--------------------------
        Dim obj As Object = ConClss.Select_Max("SELECT Max(ser) FROM drugslistdetalis")
        If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
            obj = (obj + 1).ToString
        Else
            obj = "1"
        End If
        '------------------------
        Dim maxx As Object = 0
        If maxValue > obj Then
            maxx = maxValue
        Else
            maxx = obj
        End If
        Return maxx
    End Function
    Private Sub BarLargeButtonItem7_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bar4.ItemClick
        bind.MoveLast()
        BarLookupEdit.EditValue = Nothing
    End Sub

    Private Sub BarLargeButtonItem5_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bar1.ItemClick
        bind.MoveFirst()
        BarLookupEdit.EditValue = Nothing
    End Sub
    Private Sub Bar2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles Bar2.ItemClick
        bind.MovePrevious()
        BarLookupEdit.EditValue = Nothing
    End Sub

    Private Sub BarLargeButtonItem6_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bar3.ItemClick
        bind.MoveNext()
        BarLookupEdit.EditValue = Nothing
    End Sub



    Private Sub GridControl1_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DrugsGridControl.KeyDown
        If e.KeyCode = Keys.Delete And Save_PanelControl.Visible = True Then
            DrugsGridView.DeleteRow(DrugsGridView.FocusedRowHandle)
        End If
    End Sub

    Private Sub gridView1_PopupMenuShowing(ByVal sender As Object, _
 ByVal e As PopupMenuShowingEventArgs) Handles DrugsGridView.PopupMenuShowing

        If DrugsGridView.OptionsBehavior.ReadOnly = False Then
            Dim view As GridView = CType(sender, GridView)
            If e.MenuType = DevExpress.XtraGrid.Views.Grid.GridMenuType.Row Then
                Dim rowHandle As Integer = e.HitInfo.RowHandle
                e.Menu.Items.Clear()
                Dim item As New DXMenuItem("&Delete current Row", AddressOf OnDeleteRowClick1, ImageCollection1.Images(0))
                'item.Tag = New RowInfo(view, rowHandle)
                e.Menu.Items.Add(item)
            End If
        End If
    End Sub
    Sub OnDeleteRowClick1(ByVal sender As Object, ByVal e As EventArgs)
        DrugsGridView.DeleteRow(DrugsGridView.FocusedRowHandle)
    End Sub
    Private Sub RepositoryItemButtonEdit1_Click(sender As Object, e As EventArgs) Handles RepositoryItemButtonEdit1.Click
        If HedNoTextBox.Text = "" Then
            XtraMessageBox.Show("يجب الضغط على زر اضافة اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        MyBase.Cursor = Cursors.WaitCursor
        AdBt = 55
        DrugsSearchFrm.FormBorderStyle = FormBorderStyle.FixedToolWindow
        DrugsSearchFrm.ShowDialog()
        'If AdBt = 99 Then
        DrugsGridView.DeleteSelectedRows()
        Dim dr As DataRow
        dr = DrugsListDetailsdt.NewRow
        With My.Forms.DrugsSearchFrm
            If dr IsNot Nothing Then
                'dr("ser") = Val(max)
                dr("hedno") = Val(HedNoTextBox.Text.Trim)
                dr("drugno") = .ListBoxControl1.SelectedValue
                dr("doseno") = .TextEdit10.EditValue


                DrugsListDetailsdt.Rows.Add(dr)

            End If
        End With
        'End If
        AdBt = 0
        Dim DrugBind As New BindingSource
        DrugBind.DataSource = Drugstab
        DrugBind.RemoveFilter()
        MyBase.Cursor = Cursors.Default
    End Sub
    Private Sub HedNoTextBox_EditValueChanged(sender As Object, e As EventArgs) Handles HedNoTextBox.EditValueChanged
        BarStaticItem2.Caption = (bind.Position + 1).ToString
        DrugsListDetailsdtFill()

    End Sub

    Private Sub BarLookupEdit_EditValueChanged(sender As Object, e As EventArgs) Handles BarLookupEdit.EditValueChanged
        On Error Resume Next
        bind.Position = bind.Find("hedno", BarLookupEdit.EditValue)
    End Sub
    '==============================اادخال دواء جديد من جريد الادوية وايضا الدوز===================================
    Private Sub RepositoryItemDrugs_ProcessNewValue(sender As Object, e As DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs) Handles RepositoryItemDrugs.ProcessNewValue

        If e.DisplayValue Is Nothing OrElse String.IsNullOrEmpty(e.DisplayValue.ToString()) Then
            e.Handled = True
            Return
        End If

        Dim DrugName As String = e.DisplayValue.ToString.Trim

        If DrugName = String.Empty Then
            XtraMessageBox.Show("يجب ادخال دواء وحذف اي مسافات فارغة")
            DrugsGridView.CancelUpdateCurrentRow()
            Exit Sub
        End If
        bt = 0
        bt = XtraMessageBox.Show("سوف يتم اضافة هذا الاسم كدواء جديد", "اضافة ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If bt <> 6 Then DrugsGridView.CancelUpdateCurrentRow() : Exit Sub
        '--------------------------------
        Dim userInput As String
        userInput = InputBox("يجب ادخال شكل الدواء لهذا الاسم الجديد" & vbCrLf & "Ex.: tab,Drops,cap,....", "drug form")
        '-----------------------
        If String.IsNullOrEmpty(userInput.Trim) Then
            XtraMessageBox.Show("يجب ادخال شكل الدواء")
            DrugsGridView.CancelUpdateCurrentRow()
            Exit Sub
        End If
        '------------------------------
        Dim drugid, drug_no As Int32
        drugid = MaxDrugId()
        drug_no = MaxDrugNo()
        Using connection As New NpgsqlConnection(ConStr)
            Using command As New NpgsqlCommand("INSERT INTO drugs_tab (drugid,drug_no,drugname,form) VALUES (@drugid,@drug_no,@drugname,@form)", connection)
                command.Parameters.AddWithValue("@drugid", drugid)
                command.Parameters.AddWithValue("@drug_no", drug_no)
                command.Parameters.AddWithValue("@drugname", DrugName)
                command.Parameters.AddWithValue("@form", userInput.Trim)
                connection.Open()
                command.ExecuteScalar()
            End Using
        End Using

        Dim dr As DataRow = Drugstab.NewRow
        dr("drugid") = drugid
        dr("drug_no") = drug_no
        dr("drugname") = DrugName
        dr("form") = userInput.Trim
        Drugstab.Rows.Add(dr)

        e.Handled = True
        DrugsGridView.SetRowCellValue(DrugsGridView.FocusedRowHandle, coldrugNo, drug_no)
        DrugsGridView.UpdateCurrentRow()
    End Sub
    Private Sub RepositoryItemDosage_ProcessNewValue(sender As Object, e As DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs) Handles RepositoryItemDosage.ProcessNewValue
        If e.DisplayValue Is Nothing OrElse String.IsNullOrEmpty(e.DisplayValue.ToString()) Then
            e.Handled = True
            Return
        End If
        Dim DoseName As String = e.DisplayValue.ToString.Trim

        If DoseName = String.Empty Then
            XtraMessageBox.Show("يجب ادخال الدوز وحذف اى مسافات فارغة")
            DrugsGridView.CancelUpdateCurrentRow()
            Exit Sub
        End If
        bt = 0
        bt = XtraMessageBox.Show("سوف يتم اضافة دوز او وصفة دواء جديدة", "اضافة ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If bt <> 6 Then DrugsGridView.CancelUpdateCurrentRow() : Exit Sub
        '------------------------------
        Dim DoseSer, doseno As Int32
        DoseSer = MaxDoseSer()
        doseno = Maxdoseno()
        Using connection As New NpgsqlConnection(ConStr)
            Using command As New NpgsqlCommand("INSERT INTO dosage (ser,doseno,dosename) VALUES (@ser,@doseno,@dosename)", connection)
                command.Parameters.AddWithValue("@ser", DoseSer)
                command.Parameters.AddWithValue("@doseno", doseno)
                command.Parameters.AddWithValue("@dosename", DoseName)

                connection.Open()
                command.ExecuteScalar()
            End Using
        End Using

        Dim dr As DataRow = dosageDt.NewRow
        dr("ser") = DoseSer
        dr("doseno") = doseno
        dr("dosename") = DoseName

        dosageDt.Rows.Add(dr)


        e.Handled = True
        DrugsGridView.SetRowCellValue(DrugsGridView.FocusedRowHandle, colDosNo, doseno)
        DrugsGridView.UpdateCurrentRow()

    End Sub
    Function MaxDoseSer() As Object
        Dim maxValue As Object = dosageDt.Compute("Max(ser)", "")
        If Not maxValue Is DBNull.Value Then
            maxValue = Val(maxValue) + 1
        Else
            maxValue = 1
        End If

        Dim dbMaxValue As Object = ConClss.Select_Max("SELECT Max(ser) FROM dosage")
        If Not dbMaxValue Is DBNull.Value Then
            dbMaxValue = Val(dbMaxValue) + 1
        Else
            dbMaxValue = 1
        End If
        Return Math.Max(maxValue, dbMaxValue)
    End Function
    Function Maxdoseno() As Object
        Dim maxValue As Object = dosageDt.Compute("Max(doseno)", "")
        If Not maxValue Is DBNull.Value Then
            maxValue = Val(maxValue) + 1
        Else
            maxValue = 1
        End If

        Dim dbMaxValue As Object = ConClss.Select_Max("SELECT Max(doseno) FROM dosage")
        If Not dbMaxValue Is DBNull.Value Then
            dbMaxValue = Val(dbMaxValue) + 1
        Else
            dbMaxValue = 1
        End If
        Return Math.Max(maxValue, dbMaxValue)
    End Function
    '===============================+++++++++++++
    Function MaxDrugNo() As Object
        Dim maxValue As Object = Drugstab.Compute("Max(drug_no)", "")
        If Not maxValue Is DBNull.Value Then
            maxValue = Val(maxValue) + 1
        Else
            maxValue = 1
        End If

        Dim dbMaxValue As Object = ConClss.Select_Max("SELECT Max(drug_no) FROM drugs_tab")
        If Not dbMaxValue Is DBNull.Value Then
            dbMaxValue = Val(dbMaxValue) + 1
        Else
            dbMaxValue = 1
        End If
        Return Math.Max(maxValue, dbMaxValue)
    End Function
    Function MaxDrugId() As Object
        Dim maxValue As Object = Drugstab.Compute("Max(drugid)", "")
        If Not maxValue Is DBNull.Value Then
            maxValue = Val(maxValue) + 1
        Else
            maxValue = 1
        End If

        Dim dbMaxValue As Object = ConClss.Select_Max("SELECT Max(drugid) FROM drugs_tab")
        If Not dbMaxValue Is DBNull.Value Then
            dbMaxValue = Val(dbMaxValue) + 1
        Else
            dbMaxValue = 1
        End If
        Return Math.Max(maxValue, dbMaxValue)
    End Function
End Class
