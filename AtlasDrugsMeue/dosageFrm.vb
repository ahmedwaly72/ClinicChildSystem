Imports DevExpress.XtraEditors
Imports System.Data
Imports Npgsql

Public Class dosageFrm
    Dim bind As New BindingSource
    Private Sub dosageFrm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        bind.RemoveFilter()
    End Sub
    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            bind.RemoveFilter()
            Me.Close()
        End If
    End Sub
    Private Sub Specialist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        MyBase.Cursor = Cursors.WaitCursor
        If kindno = 1 Then
            AddBT.Enabled = allowAdd
            DelBt.Enabled = allowDel
        End If

        bt = 0
        bind.DataSource = dosageDt
        PatCount.Text = CStr(bind.Count)
        ListBoxControl1.DataSource = bind
        doseFill()
        MyBase.Cursor = Cursors.Default
    End Sub
    Sub doseFill()



        TextEdit1.DataBindings.Clear()
        TextEdit2.DataBindings.Clear()


        TextEdit1.DataBindings.Add(New Binding("Text", bind, "dosename"))
        TextEdit2.DataBindings.Add(New Binding("Text", bind, "doseno"))
    End Sub
    Private Sub AddBT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBT.Click
        MyBase.Cursor = Cursors.WaitCursor
        bind.RemoveFilter()
        bt = 1
        If Not bind.Current Is Nothing Then If CType(bind.Current, DataRowView).IsNew Then Exit Sub
        bind.AddNew()
        ListBoxControl1.Enabled = False

        Dim obj As Object = ConClss.Select_Max("SELECT Max(DoseNo) FROM dosage")
        If Not obj Is DBNull.Value Then
            TextEdit2.Text = (CInt(obj) + 1).ToString
        Else
            TextEdit2.Text = CStr(1)
        End If
        MyBase.Cursor = Cursors.Default
    End Sub

    Private Sub SaveBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBt.Click
        If bind.Count = 0 Then
            XtraMessageBox.Show("يجب الضغط على زر اضافة اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If TextEdit1.Text = "" Then
            XtraMessageBox.Show("يجب ادخال نص")
            Exit Sub
        End If

        MyBase.Cursor = Cursors.WaitCursor
        '=================================
        If bt = 1 Then
            Dim obj As Object = ConClss.Select_Max("SELECT Max(DoseNo) FROM dosage")
            If Not obj Is DBNull.Value Then
                TextEdit2.Text = (CInt(obj) + 1).ToString
            Else
                TextEdit2.Text = CStr(1)
            End If
            '--------------------
            ConClss.Execute_Txt("INSERT INTO  dosage (DoseNo,dosename)VALUES('" & TextEdit2.Text & "','" & TextEdit1.Text & "')")
            bind.EndEdit()
        Else
            ConClss.Execute_Txt("UPDATE dosage SET dosename = '" & TextEdit1.Text & "' WHERE DoseNo='" & Val(TextEdit2.Text) & "'")
            bind.EndEdit()
        End If
        '======================================
        ListBoxControl1.Enabled = True
        bt = 0
        MyBase.Cursor = Cursors.Default

    End Sub


    Private Sub DelBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelBt.Click
        '======================================
        bt = 0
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

        Dim DR As NpgsqlDataReader
        DR = ConClss.Reader_Txt("SELECT dosno FROM PatDrugsTab WHERE dosno='" & CInt(ListBoxControl1.SelectedValue) & "'")
        If DR.HasRows = True Then
            DR.Close()
            XtraMessageBox.Show(" مستخدم في توصيف الادوية للمرضى ولا يمكن حذفه", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        DR.Close()

        'DR = ConClss.Reader_Txt("SELECT dosage FROM drugs_tab WHERE dosage='" & CInt(ListBoxControl1.SelectedValue) & "'")
        'If DR.HasRows = True Then
        '    XtraMessageBox.Show(" مستخدم في الادوية ولا يمكن حذفه", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If
        '==========================
        MyBase.Cursor = Cursors.WaitCursor
        Dim dd As Integer
        dd = XtraMessageBox.Show("سوف يتم حذف هذا البند نهائيا", "حذف ملف ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If dd = 6 Then
            'bind.RemoveCurrent()
            ConClss.Execute_Txt("delete from  dosage where DoseNo='" & Val(TextEdit2.Text) & "'")
            Dim foundRow As DataRow() = dosageDt.Select("DoseNo ='" & Val(TextEdit2.Text) & "' ")
            If foundRow.Length > 0 Then foundRow(0).Delete()
        End If
        MyBase.Cursor = Cursors.Default

    End Sub

    Private Sub EXIET_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXIET.Click
        bind.RemoveFilter()
        Me.Close()
    End Sub

    Private Sub SimpleButton5_Click(sender As Object, e As EventArgs) Handles SimpleButton5.Click
        Dim dn As String
        dn = TextSearch.Text.Trim
        If TextSearch.Text.Length > 0 Then
            If RadioStartWith.Checked = True Then
                bind.Filter = "dosename like " & "'" & dn & "%'"
                If bind.Count = 0 Then
                    XtraMessageBox.Show("لا يوجد وصفة بهذا الاسم", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If

            If RadioContainOn.Checked = True Then
                bind.Filter = "dosename like " & "'%" & dn & "%'"
                If bind.Count = 0 Then
                    XtraMessageBox.Show("لا يوجد وصفة تحتوى على هذا الاسم", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If

        Else
            XtraMessageBox.Show("ادخل الاسم للبحث")
        End If
        PatCount.Text = CStr(bind.Count)
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        bind.RemoveFilter()
        PatCount.Text = CStr(bind.Count)
        TextSearch.Text = ""
    End Sub
End Class