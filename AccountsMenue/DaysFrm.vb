Imports DevExpress.XtraEditors
Imports Npgsql
Imports System.Data
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Utils.Menu

Imports DevExpress.XtraPrinting
Imports DevExpress.XtraReports.UI

Public Class DaysFrm
    Dim Day1dt, Day2dt, DayTypedt, IncomeNetTB As New DataTable
    Dim bind As New BindingSource
    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
    Private Sub EXIET_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exitbt.Click
        Me.Close()
    End Sub

    Private Sub AccountsTreeFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        MyBase.Cursor = Cursors.WaitCursor
        If kindno = 1 Then
            AddBT.Enabled = allowAdd
            DelBt.Enabled = allowDel
           ' SaveBt.Enabled = allowSave
        End If
        AccFill()
        DayTypeFill()
        PatientsFill()
        ACC_DAY1Fill()

        bind.MoveFirst()
        bind.Sort = "dayno DESC"
        bt = 0
        fillDay2()
        MyBase.Cursor = Cursors.Default
    End Sub
    Sub cttrlsEnable()
        BarEditItem2.Edit.ReadOnly = False
        bar4.Enabled = True
        bar3.Enabled = True
        bar1.Enabled = True
        Bar2.Enabled = True
    End Sub
    Sub cttrlsFalse()
        BarEditItem2.Edit.ReadOnly = True
        bar4.Enabled = False
        bar3.Enabled = False
        bar1.Enabled = False
        Bar2.Enabled = False
    End Sub
    Sub PatientsFill()
        PatientLookUp.Properties.DataSource = patientsTB
    End Sub
    Sub DayTypeFill()
        ConClss.FillDataTable(DayTypedt, "SELECT * FROM DayType")
        DayTypeLookUp.Properties.DataSource = DayTypedt
    End Sub
    Sub ACC_DAY1Fill()
        ConClss.FillDataTable(Day1dt, "SELECT * FROM acc_day1 order by dayno DESC")
        bind.DataSource = Day1dt
        RepositoryItemLookUpEdit1.DataSource = bind

        DayNoTxt.DataBindings.Clear()
        DayDate.DataBindings.Clear()
        DayRem.DataBindings.Clear()
        DayTypeLookUp.DataBindings.Clear()
        PatientLookUp.DataBindings.Clear()

        PatientLookUp.DataBindings.Add(New Binding("EditValue", bind, "patno"))
        DayTypeLookUp.DataBindings.Add(New Binding("EditValue", bind, "daytypeid"))
        DayNoTxt.DataBindings.Add(New Binding("Text", bind, "dayno"))
        DayDate.DataBindings.Add(New Binding("EditValue", bind, "datee"))
        DayRem.DataBindings.Add(New Binding("Text", bind, "note"))

    End Sub

    Sub AccFill()
        Dim dt As New DataTable
        ConClss.FillDataTable(dt, "SELECT name,guid FROM acc_account")
        TreeListLookUpEdit1.DisplayMember = "name"
        TreeListLookUpEdit1.ValueMember = "guid"
        TreeListLookUpEdit1.DataSource = dt
        RepositoryAccount.DisplayMember = "name"
        RepositoryAccount.ValueMember = "guid"
        RepositoryAccount.DataSource = dt
    End Sub

    Private Sub DelBt_Click(sender As Object, e As EventArgs) Handles DelBt.Click
        If bt = 1 Then
            bind.CancelEdit()
            bind.MoveFirst()
            cttrlsEnable()
            bt = 0
            Exit Sub
        End If
        '==========================================
        'If DayTypeLookUp.EditValue > 1 Then
        '    XtraMessageBox.Show("لا يمكن حذف هذا القيد من هنا،للحذف انظر نوع السند" & vbCrLf & "واذهب الى النافذة التى انشأت هذا السند", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If
        '.....
        '==========================================
        MyBase.Cursor = Cursors.WaitCursor
        Dim dd As Integer
        dd = XtraMessageBox.Show("سوف يتم حذف هذا القيد نهائيا", "حذف  ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If dd = 6 Then
            ConClss.Execute_Txt("delete from  acc_day1 where dayno='" & Val(DayNoTxt.Text) & "'")
            ConClss.Execute_Txt("delete from  acc_day2 where dayno='" & Val(DayNoTxt.Text) & "'")
        End If
        '==========================================
        Positionn = bind.Position
        Day1dt.Clear()
        ACC_DAY1Fill()
        bind.Position = Positionn
        MyBase.Cursor = Cursors.Default
    End Sub

    Sub fillDay2()
        ConClss.Fill1Param(Day2dt, "SELECT * FROM acc_day2  WHERE dayno = @Param1", Val(DayNoTxt.Text))
        GvCtrl.DataSource = Day2dt
    End Sub

    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles AddBT.Click
        If Not bind.Current Is Nothing Then If CType(bind.Current, DataRowView).IsNew Then Exit Sub

        MyBase.Cursor = Cursors.WaitCursor
        bt = 1
        cttrlsFalse()
        bind.AddNew()
        Dim obj As Object = ConClss.Select_Max("SELECT Max(dayno) FROM acc_day1")
        If Not obj Is DBNull.Value Then
            DayNoTxt.Text = (CInt(obj) + 1).ToString
        Else
            DayNoTxt.Text = "1"
        End If
        DayTypeLookUp.EditValue = CLng(1)
        DayDate.DateTime = Now.Date
        DayNoTxt.Properties.ReadOnly = False
        MyBase.Cursor = Cursors.Default
    End Sub
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles Savebt.Click
        '====================
        If kindno = 1 Then
            If allowSave = False And bt <> 1 Then XtraMessageBox.Show("ليس مسموح لك بالتعديل") : Exit Sub
        End If
        '====================
        If DayTypeLookUp.EditValue > 1 Then
            XtraMessageBox.Show("لا يمكن تعديل هذا القيد من هنا،انظر نوع السند" & vbCrLf & "واذهب الى النافذة التى انشأت هذا السند", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            bind.CancelEdit()
            Day2dt.RejectChanges()
            Exit Sub
        End If
        If colDEBIT.SummaryItem.SummaryValue <> colCREDIT.SummaryItem.SummaryValue Then
            XtraMessageBox.Show("السند او القيد غير متزن", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        '=====================================================
        If Day2dt.Rows.Count = 0 Then
            XtraMessageBox.Show("لا يوجد قيود يومية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        '=====================================================
        For i As Integer = 0 To Day2dt.Rows.Count - 1
            If Day2dt.Rows(i).RowState <> DataRowState.Deleted Then
                If Day2dt.Rows(i)("accguid") Is DBNull.Value Then
                    XtraMessageBox.Show(" احد الصفوف بدون اسم الحساب ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End If
                If Day2dt.Rows(i)("debit") = 0 And Day2dt.Rows(i)("credit") = 0 Then
                    XtraMessageBox.Show(" احد الصفوف لا يوجد قيمة فى المدين او الدائن", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End If

            End If
        Next i
        '================================================
        MyBase.Cursor = Cursors.WaitCursor
        Dim SqlStr As String
        If bt = 1 Then
            SqlStr = "INSERT INTO acc_day1 (dayno, datee, Note, daytypeid, patno) VALUES (@DayNo, @DayDate, @Note, @DayType, @Patient)"
        Else
            SqlStr = "UPDATE acc_day1 SET datee=@DayDate, Note=@Note, daytypeid=@DayType, patno=@Patient WHERE dayno=@DayNo"
        End If
        Using SQLCON As New NpgsqlConnection(ConStr) : SQLCON.Open()
            Using CMD2 As New NpgsqlCommand(SqlStr, SQLCON)
                With CMD2.Parameters
                    .Add(New NpgsqlParameter("@DayNo", Val(DayNoTxt.Text)))
                    .Add(New NpgsqlParameter("@DayDate", If(DayDate.Text <> "", DayDate.DateTime, DBNull.Value)))
                    .Add(New NpgsqlParameter("@Note", DayRem.Text))
                    .Add(New NpgsqlParameter("@DayType", If(Not DayTypeLookUp.EditValue Is DBNull.Value, DayTypeLookUp.EditValue, DBNull.Value)))
                    .Add(New NpgsqlParameter("@Patient", If(Not PatientLookUp.EditValue Is DBNull.Value, PatientLookUp.EditValue, DBNull.Value)))
                End With
                CMD2.ExecuteNonQuery()
            End Using
        End Using
        ConClss.Update1ParamFill(Day2dt, "SELECT * FROM acc_day2 where dayno =@Param1", Val(DayNoTxt.Text))
        '---------------------
        bind.EndEdit()
        If bt = 1 Then
            bind.MoveFirst()
            XtraMessageBox.Show("تمت عملية الاضافة بنجاح", "تاكيد", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            XtraMessageBox.Show("تمت عملية التعديل بنجاح", "تاكيد", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        bt = 0
        cttrlsEnable()
        DayNoTxt.Properties.ReadOnly = True
        MyBase.Cursor = Cursors.Default
    End Sub
    Private Sub GridView1_InitNewRow(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.InitNewRowEventArgs) Handles GridView1.InitNewRow
        GridView1.SetRowCellValue(e.RowHandle, DayNoCol, Val(DayNoTxt.Text))
        GridView1.SetRowCellValue(e.RowHandle, colDEBIT, 0)
        GridView1.SetRowCellValue(e.RowHandle, colCREDIT, 0)
    End Sub
    Private Sub GvCtrl_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles GvCtrl.KeyDown
        If e.KeyCode = Keys.Delete And GridView1.OptionsBehavior.ReadOnly = False Then
            If DayTypeLookUp.EditValue > 1 Then
                XtraMessageBox.Show("لا يمكن تعديل هذا القيد من هنا،انظر نوع السند" & vbCrLf & "واذهب الى النافذة التى انشأت هذا السند", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                bind.CancelEdit()
                Day2dt.RejectChanges()
                Exit Sub
            End If
        End If

        GridView1.DeleteRow(GridView1.FocusedRowHandle)
    End Sub

    Private Sub gridView1_PopupMenuShowing(ByVal sender As Object, _
ByVal e As PopupMenuShowingEventArgs) Handles GridView1.PopupMenuShowing

        If GridView1.OptionsBehavior.ReadOnly = False Then
            Dim view As GridView = CType(sender, GridView)
            If e.MenuType = DevExpress.XtraGrid.Views.Grid.GridMenuType.Row Then
                Dim rowHandle As Integer = e.HitInfo.RowHandle
                e.Menu.Items.Clear()
                Dim item As New DXMenuItem("&Delete current Row" & "   Del", AddressOf OnDeleteRowClick1, ImageCollection1.Images(0))
                'item.Tag = New RowInfo(view, rowHandle)
                e.Menu.Items.Add(item)
            End If
        End If
    End Sub
    Sub OnDeleteRowClick1(ByVal sender As Object, ByVal e As EventArgs)
        If DayTypeLookUp.EditValue > 1 Then
            XtraMessageBox.Show("لا يمكن تعديل هذا القيد من هنا،انظر نوع السند" & vbCrLf & "واذهب الى النافذة التى انشأت هذا السند", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            bind.CancelEdit()
            Day2dt.RejectChanges()
            Exit Sub
        End If

        GridView1.DeleteRow(GridView1.FocusedRowHandle)
    End Sub


    Private Sub DayNoTxt_EditValueChanged(sender As Object, e As EventArgs) Handles DayNoTxt.EditValueChanged
        AdBt = 1
        BarEditItem2.EditValue = Val(DayNoTxt.Text)
        fillDay2()
        AdBt = 0
    End Sub

    Private Sub BarEditItem2_EditValueChanged(sender As Object, e As EventArgs) Handles BarEditItem2.EditValueChanged
        MyBase.Cursor = Cursors.WaitCursor
        Try
            If Not AdBt = 1 Then
                Dim ndx As Int32
                Dim rows = Day1dt.Select("dayno = '" & CInt(BarEditItem2.EditValue) & "'")
                If rows.Length > 0 Then
                    ndx = Day1dt.Rows.IndexOf(rows(0))
                    bind.Position = ndx
                End If
            End If
        Catch ex As Exception

        End Try
        AdBt = 0
        MyBase.Cursor = Cursors.Default
    End Sub

    Private Sub bar4_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bar4.ItemClick

        bind.MoveFirst()
    End Sub

    Private Sub bar3_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bar3.ItemClick
        bind.MovePrevious()
    End Sub

    Private Sub Bar2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles Bar2.ItemClick
        bind.MoveNext()
    End Sub

    Private Sub bar1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bar1.ItemClick
        bind.MoveLast()
    End Sub

    Private Sub BarLargeButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarLargeButtonItem1.ItemClick
        IncomeNetTBFill()
        If Not Day2dt.DefaultView.Count > 0 Then
            XtraMessageBox.Show("يجب عرض سند القيد او النقر على زر حفظ قبل الطباعة", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        MyBase.Cursor = Cursors.WaitCursor
        Dim rr As New DayPrint
        rr.DataSource = IncomeNetTB
        '=======================================

        rr.A1.Text = If(IsDBNull(DocDr("sername")), String.Empty, CStr(DocDr("sername")))
        rr.A2.Text = If(IsDBNull(DocDr("name")), String.Empty, CStr(DocDr("name")))
        rr.A3.Text = If(IsDBNull(DocDr("line1")), String.Empty, CStr(DocDr("line1")))


        rr.AD1.Text = If(IsDBNull(DocDr("adress1")), String.Empty, CStr(DocDr("adress1")))
        '============special filds
        'rr.ExportOptions.Pdf.NeverEmbeddedFonts = "PT Bold Mirror"
        rr.PaperKind = Printing.PaperKind.A4
        'rr.d1.Text = D1.Text
        'rr.d2.Text = D2.Text


        rr.ShowPrintMarginsWarning = False
        rr.ShowPreviewMarginLines = False
        If Not DocDr("parenc") Is DBNull.Value Then rr.Watermark.ImageTransparency = CInt(DocDr("parenc"))
        rr.Logoimg.Image = LoggoImg
        rr.Watermark.Image = BGImg
        rr.ShowPreviewDialog()


        MyBase.Cursor = Cursors.Default
    End Sub
    Sub IncomeNetTBFill()
        ConClss.Update1ParamFill(IncomeNetTB, "SELECT acc_day2.dayno, acc_account.parentguid AS ParentGuid2, ACC_ACCOUNT_1.name AS ParentName, acc_day2.accguid, acc_account.name AS accname, acc_account.end_account, acc_day2.debit, acc_day2.credit, acc_day1.datee, acc_day1.Note, ACC_ACCOUNT_1.parentguid AS ParentGuid1, acc_day2.note AS NOTE2 FROM acc_day2 INNER JOIN acc_day1 ON acc_day2.dayno = acc_day1.dayno INNER JOIN acc_account ON acc_day2.accguid = acc_account.guid LEFT JOIN acc_account ACC_ACCOUNT_1 ON acc_account.parentguid = ACC_ACCOUNT_1.guid where acc_day2.dayno =@Param1", Val(DayNoTxt.Text))
        'IncomeNetTBLink.DataSource = IncomeNetTB
    End Sub

   
    Private Sub DayNoTxt_Validated(sender As Object, e As EventArgs) Handles DayNoTxt.Validated
        Dim obj As Object = ConClss.Select_Max("SELECT dayno FROM acc_day1 where dayno = '" & Val(DayNoTxt.Text) & "'")
        If Not obj Is DBNull.Value Then
            XtraMessageBox.Show("هذا الرقم متواجد قبل ذلك", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            If bt = 1 Then
                bind.CancelEdit()
                bind.MoveFirst()
                cttrlsEnable()
                bt = 0
                DayNoTxt.Properties.ReadOnly = True
                Exit Sub
            End If
        End If
    End Sub
    Private Sub GridView1_RowCellClick(sender As Object, e As RowCellClickEventArgs) Handles GridView1.RowCellClick
        If DayNoTxt.Text = "" Then
            XtraMessageBox.Show(" يجب النقر على زر اضافة اولا")
            Exit Sub
        End If
    End Sub
End Class