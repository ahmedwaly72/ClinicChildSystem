Imports DevExpress.XtraEditors
Imports Npgsql

Imports System.Data

'Imports System.Threading
Public Class BoxBankType
    Dim bt As Integer = 0
    Dim bind As New BindingSource
    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
    Private Sub Specialist_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        fillotherform()
        Me.Dispose()
    End Sub
    Sub fillotherform()
        'My.Forms.St_inFrm.BoxTypeDbFill()
        'My.Forms.St_inUnDoFrm.BoxTypeDbFill()
        'My.Forms.StImporterPaid.BoxTypeDbFill()
    End Sub
    Private Sub Specialist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If kindno = 1 Then
            AddBT.Enabled = allowAdd
            DelBt.Enabled = allowDel
            ' SaveBt.Enabled = allowSave
        End If
        bt = 0
        BoxTypeDbFill()
    End Sub
    Sub BoxTypeDbFill()
        bind.DataSource = BoxTypeDb
        ListBoxControl1.DataSource = bind

        GuidText.DataBindings.Clear()
        TextEdit1.DataBindings.Clear()


        GuidText.DataBindings.Add(New Binding("Text", bind, "guid"))
        TextEdit1.DataBindings.Add(New Binding("Text", bind, "name"))

    End Sub
    Private Sub AddBT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBT.Click
        bt = 1
        If Not bind.Current Is Nothing Then If CType(bind.Current, DataRowView).IsNew Then Exit Sub
        bind.AddNew()
        ListBoxControl1.Enabled = False
    End Sub

    Private Sub SaveBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBt.Click
        '====================
        If kindno = 1 Then
            If allowSave = False And bt <> 1 Then XtraMessageBox.Show("ليس مسموح لك بالتعديل") : BackBt.PerformClick() : Exit Sub
        End If
        '====================
        If bind.Count = 0 Then
            XtraMessageBox.Show("يجب الضغط على زر اضافة اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            BackBt.PerformClick()
            Exit Sub
        End If
        If TextEdit1.Text.Trim = "" Then
            XtraMessageBox.Show("يجب ادخال اسم بند الاصول")
            Exit Sub
        End If

        '=========================
        MyBase.Cursor = Cursors.WaitCursor
        If bt = 1 Then
            Dim obj As Object = ConClss.Select_Max("SELECT Max(guid) FROM acc_account")
            If Not obj Is DBNull.Value Then
                GuidText.Text = (CInt(obj) + 1).ToString
            Else
                GuidText.Text = CStr(1)
            End If

            '--------------------
            ConClss.Execute_Txt("INSERT INTO  acc_account (guid,name,parentguid,end_account,fixed)VALUES('" & Val(GuidText.Text) & "' , '" & TextEdit1.Text & "',7,1,1)")
            bind.EndEdit()
        Else
            ConClss.Execute_Txt("UPDATE acc_account SET name = '" & TextEdit1.Text & "' WHERE guid='" & Val(GuidText.Text) & "'")
            bind.EndEdit()
        End If
        '-------------------------
        ListBoxControl1.Enabled = True
        Dim pos As Integer = bind.Position
        Public_BoxItemsTBFill()
        bind.Position = pos
        MyBase.Cursor = Cursors.Default

        bt = 0

    End Sub


    Private Sub DelBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelBt.Click
        If bind.Count = 0 Then
            XtraMessageBox.Show(" لا يوجد بنود للحذف", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If CType(bind.Current, DataRowView).IsNew Then
            bind.RemoveCurrent()
            ListBoxControl1.Enabled = True
            Exit Sub
        End If

        '==================
        If Val(GuidText.Text) = 33 Or Val(GuidText.Text) = 35 Or Val(GuidText.Text) = 36 Then
            XtraMessageBox.Show(" هذه حسابات لا يمكن حذفها", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim DR As NpgsqlDataReader
        'DR = ConClss.Reader_Txt("SELECT itemno FROM assets_detail WHERE itemno='" & CInt(ListBoxControl1.SelectedValue) & "'")
        'If DR.HasRows = True Then
        '    DR.Close()
        '    XtraMessageBox.Show(" مستخدم في تسجيل قيد الاصول ولا يمكن حذفه", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If
        'DR.Close()
        '=====================
        DR = ConClss.Reader_Txt("SELECT * FROM acc_day2 WHERE accguid='" & GuidText.Text & "'")
        If DR.HasRows = True Then
            DR.Close()
            XtraMessageBox.Show("هذا الحساب له قيود فى حسابات اليومية يمنع حذفه", "ممنوع", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Exit Sub
        End If
        DR.Close()
        '=====================
        MyBase.Cursor = Cursors.WaitCursor
        Dim dd As Integer
        dd = XtraMessageBox.Show("سوف يتم حذف هذا البند نهائيا", "حذف ملف ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If dd = 6 Then
            'DataLink1.RemoveCurrent()
            ConClss.Execute_Txt("delete from  acc_account where guid='" & Val(GuidText.Text) & "'")
            Dim foundRow As DataRow() = BoxTypeDb.Select("guid ='" & Val(GuidText.Text) & "' ")
            If foundRow.Length > 0 Then foundRow(0).Delete()
            BoxTypeDb.AcceptChanges()
        End If
        bt = 0
        MyBase.Cursor = Cursors.Default
    End Sub


    Private Sub BackBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackBt.Click
        bind.CancelEdit()
        BoxTypeDbFill()
        ListBoxControl1.Enabled = True
        bt = 0
    End Sub

    Private Sub EXIET_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXIET.Click
        Me.Close()
    End Sub
End Class