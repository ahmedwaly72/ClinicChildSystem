Option Strict Off
Imports DevExpress.XtraEditors
Imports System.IO
Imports Npgsql
Imports System.Data
Public Class DrugsAddFrm
    Dim bind As New BindingSource
    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Hide()
        End If
    End Sub
    Private Sub me_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        bind.RemoveFilter()
        Me.Dispose()
    End Sub
    Private Sub Specialist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If kindno = 1 Then
            AddBT.Enabled = allowAdd
            DelBt.Enabled = allowDel
            DelAll.Enabled = allowDel
            ' SaveBt.Enabled = allowSave
        End If

        '==========
        TextEdit10.Properties.DataSource = dosageDt
        bind.DataSource = Drugstab
        databinding()

        ListBoxControl1.DataSource = bind

        bind.RemoveFilter()
        PatCount.Text = bind.Count
        FillAllBt.Enabled = True
        SeekBt.Enabled = True
        Public_DrugsDB_Fill()
        bt = 0
    End Sub


    Sub databinding()



        Me.TextEdit15.DataBindings.Clear()
        Me.TextEdit12.DataBindings.Clear()
        Me.TextEdit6.DataBindings.Clear()
        Me.TextEdit8.DataBindings.Clear()
        Me.TextEdit2.DataBindings.Clear()
        Me.TextEdit1.DataBindings.Clear()

        Me.TextEdit10.DataBindings.Clear()
        Me.TextEdit7.DataBindings.Clear()
        Me.TextEdit13.DataBindings.Clear()
        Me.TextEdit14.DataBindings.Clear()
        Me.TextEdit11.DataBindings.Clear()
        Me.TextEdit9.DataBindings.Clear()
        Me.TextEdit5.DataBindings.Clear()




        Me.TextEdit15.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "drug_no", True))
        Me.TextEdit12.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "usedto", True))
        Me.TextEdit6.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "producer", True))
        Me.TextEdit8.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "drugPrice", True))
        Me.TextEdit2.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "form", True))
        Me.TextEdit1.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "drugname", True))

        Me.TextEdit10.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "dosage", True))
        Me.TextEdit7.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "warning", True))
        Me.TextEdit13.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "side_effects", True))
        Me.TextEdit14.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "mechanism", True))
        Me.TextEdit11.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "indication", True))
        Me.TextEdit9.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "dosage2", True))
        Me.TextEdit5.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", bind, "composition", True))


    End Sub
    Private Sub AddBT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBT.Click
        If GetLic = True Then
            XtraMessageBox.Show("هذه النسخة تجريبية - سوف يتم تفعيل كل وظائف البرنامج فى النسخة الاصلية" & Chr(10) & "                     '" & MyEmail1 & "'   " & "للتواصل على الايميل  " & Chr(10) & "                             '" & MyMobile1 & "' او على المحمول          ")
            Exit Sub
        End If


        bt = 1
        If Not bind.Current Is Nothing Then If CType(bind.Current, DataRowView).IsNew Then Exit Sub
        MyBase.Cursor = Cursors.WaitCursor
        bind.AddNew()
        ListBoxControl1.Enabled = False

        Dim obj As Object = ConClss.Select_Max("SELECT Max(drug_No) FROM drugs_tab")
        If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
            TextEdit15.Text = (CInt(obj) + 1).ToString
        Else
            TextEdit15.Text = CStr(1)
        End If
        TextEdit2.Text = "."
        TextEdit10.ItemIndex = 0

        FillAllBt.Enabled = False
        SeekBt.Enabled = False
        Label34.Visible = False
        MyBase.Cursor = Cursors.Default
    End Sub

    Private Sub SaveBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBt.Click
        '====================
        If kindno = 1 Then
            If allowSave = False And bt <> 1 Then XtraMessageBox.Show("ليس مسموح لك بالتعديل") : BackBt.PerformClick() : Exit Sub
        End If
        '====================
        If TextEdit1.Text = "" Then
            XtraMessageBox.Show("يجب ادخال اسم الدواء")
            bt = 0
            Exit Sub
        End If
        If TextEdit2.Text = "" Then
            XtraMessageBox.Show("يجب كتابة شكل الدواء - الفورم")
            bt = 0
            Exit Sub
        End If
        'If TextEdit10.Text = "" Then
        '    XtraMessageBox.Show("يجب اختيار الوصفة الطبية او دوز للدواء")
        '    bt = 0
        '    Exit Sub
        'End If

        Dim str As String
        If bt = 1 Then
            '-------------------------
            Dim obj As Object = ConClss.Select_Max("SELECT Max(drug_No) FROM drugs_tab")
            If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                TextEdit15.Text = (CInt(obj) + 1).ToString
            Else
                TextEdit15.Text = CStr(1)
            End If
            str = "INSERT INTO  drugs_tab (drug_no,usedto,producer,drugPrice,form,drugname,dosage,warning,side_effects,mechanism,indication,dosage2,composition)VALUES('" & Val(TextEdit15.Text) & "','" & TextEdit12.Text & "','" & TextEdit6.Text & "','" & Val(TextEdit8.Text) & "','" & TextEdit2.Text & "','" & TextEdit1.Text & "',@dosage,'" & TextEdit7.Text & "','" & TextEdit13.Text & "','" & TextEdit14.Text & "','" & TextEdit11.Text & "','" & TextEdit9.Text & "','" & TextEdit5.Text & "')"
            bind.EndEdit()
        Else
            str = "UPDATE drugs_tab SET usedto = '" & TextEdit12.Text & "',producer = '" & TextEdit6.Text & "',drugPrice = '" & Val(TextEdit8.Text) & "',form = '" & TextEdit2.Text & "',drugname = '" & TextEdit1.Text & "',dosage = @dosage,warning = '" & TextEdit7.Text & "',side_effects = '" & TextEdit13.Text & "',mechanism = '" & TextEdit14.Text & "',indication = '" & TextEdit11.Text & "',dosage2 = '" & TextEdit9.Text & "',composition = '" & TextEdit5.Text & "' WHERE drug_No='" & Val(TextEdit15.Text) & "'"
            bind.EndEdit()
        End If
        '======================================
        Using SQLCONN As New NpgsqlConnection(ConStr)
            SQLCONN.Open()
            Using CMD As New NpgsqlCommand(str, SQLCONN)
                With CMD.Parameters
                    If Not TextEdit10.Text = "" Then
                        .Add(New NpgsqlParameter("@dosage", TextEdit10.EditValue))
                    Else
                        .Add(New NpgsqlParameter("@dosage", DBNull.Value))
                    End If
                End With


                CMD.ExecuteNonQuery()


            End Using
        End Using
        saveRoot()
        Label34.Visible = True
    End Sub
    Sub saveRoot()
        MyBase.Cursor = Cursors.WaitCursor
        ListBoxControl1.Enabled = True
        bind.EndEdit()
        bt = 0
        FillAllBt.Enabled = True
        SeekBt.Enabled = True
        PatCount.Text = bind.Count
        MyBase.Cursor = Cursors.Default

    End Sub

    Private Sub DelBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelBt.Click
        If GetLic = True Then
            XtraMessageBox.Show("هذه النسخة تجريبية - سوف يتم تفعيل كل وظائف البرنامج فى النسخة الاصلية" & Chr(10) & "                     '" & MyEmail1 & "'   " & "للتواصل على الايميل  " & Chr(10) & "                             '" & MyMobile1 & "' او على المحمول          ")
            Exit Sub
        End If
        '==================
        bt = 0
        If bind.Count = 0 Then
            XtraMessageBox.Show(" لا يوجد بنود للحذف", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If CType(bind.Current, DataRowView).IsNew Then
            'ListBoxControl1.SelectionMode = SelectionMode.One
            bind.RemoveCurrent()
            saveRoot()
            Exit Sub
        End If

        '==================
        MyBase.Cursor = Cursors.WaitCursor
        '----------------------------
        '----------------------------
        Dim DR As NpgsqlDataReader
        DR = ConClss.Reader_Txt("SELECT drugno FROM patdrugstab WHERE drugno='" & CInt(ListBoxControl1.SelectedValue) & "'")
        If DR.HasRows = True Then
            DR.Close()
            XtraMessageBox.Show(" مستخدم في ادوية المرضى ولا يمكن حذفه", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        DR.Close()
        '=====================
        DR = ConClss.Reader_Txt("SELECT drugno FROM drugslistdetalis WHERE drugno='" & CInt(ListBoxControl1.SelectedValue) & "'")
        If DR.HasRows = True Then
            XtraMessageBox.Show(" مستخدم في الروشتات المجهزة مسبقا ولا يمكن حذفه", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            DR.Close()
            Exit Sub
        End If
        DR.Close()
        '=====================
        Dim dd As Integer
        dd = XtraMessageBox.Show("سوف يتم حذف هذا البند نهائيا", "حذف ملف ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If dd = 6 Then
            ConClss.Execute_Txt("delete from  drugs_tab where drug_No='" & Val(TextEdit15.Text) & "'")
            bind.RemoveCurrent()
            saveRoot()

        End If
        '======================
        Label34.Visible = False
        MyBase.Cursor = Cursors.Default
    End Sub


    Private Sub BackBt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackBt.Click
        bind.CancelEdit()
        ListBoxControl1.Enabled = True
        bt = 0
        FillAllBt.Enabled = True
        SeekBt.Enabled = True
        Label34.Visible = False
    End Sub

    Private Sub EXIET_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXIET.Click
        Me.Hide()
    End Sub



    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelAll.Click
        If GetLic = True Then
            XtraMessageBox.Show("هذه النسخة تجريبية - سوف يتم تفعيل كل وظائف البرنامج فى النسخة الاصلية" & Chr(10) & "                     '" & MyEmail1 & "'   " & "للتواصل على الايميل  " & Chr(10) & "                             '" & MyMobile1 & "' او على المحمول          ")
            Exit Sub
        End If

        If Drugstab.Rows.Count > 0 Then

            MyBase.Cursor = Cursors.WaitCursor
            Dim bb2 As Int32
            Dim bb As Int32
            bb = XtraMessageBox.Show("هل اانت متأكد من حذف جميع الادوية الغير مستخدمة", "حذف الادوية الغير مستخدمة ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            If bb = 6 Then
                bb2 = XtraMessageBox.Show(" !تحذير : سوف يتم حذف كل الادويه الغير مستخدمة ولا يمكن استرجاعها" & vbCrLf & "      سوف تستغرق عملية الحذف بعض الوقت ", "حذف كل الادويه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                If bb2 = 6 Then
                    MyBase.Cursor = Cursors.WaitCursor
                    Dim rowDel As Integer
                    Dim sql As String = "DELETE FROM drugs_tab WHERE NOT EXISTS (SELECT 1 FROM drugslistdetalis WHERE drugslistdetalis.drugno = drugs_tab.drug_no) AND NOT EXISTS (SELECT 1 FROM patdrugstab WHERE patdrugstab.drugno = drugs_tab.drug_no);"

                    Using SCON As New NpgsqlConnection(ConStr)
                        SCON.Open()
                        Using CMD As New NpgsqlCommand(sql, SCON)
                            CMD.CommandType = CommandType.Text
                            rowDel = CMD.ExecuteNonQuery()
                        End Using
                    End Using
                    '==================
                    'ConClss.Execute_Txt("delete from  drugs_tab ")
                    '=======================
                    If rowDel > 0 Then
                        Drugstab.Clear()
                        Public_DrugsDB_Fill()
                        PatCount.Text = bind.Count
                        repairCompact()
                        MyBase.Cursor = Cursors.Default
                        XtraMessageBox.Show("تم تنفيذ حذف الادوية الغير مستخدمة وعددها " & rowDel, "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        XtraMessageBox.Show("لا يوجد أدوية غير مستخدمة لحذفها ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                    MyBase.Cursor = Cursors.Default
                End If
            End If
        Else
            XtraMessageBox.Show("لا توجد ادوية للحذف لقد تم حذفها سابقا")
        End If
        Label34.Visible = False
        MyBase.Cursor = Cursors.Default
    End Sub


    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles SeekBt.Click
        If GetLic = True Then
            XtraMessageBox.Show("هذه النسخة تجريبية - سوف يتم تفعيل كل وظائف البرنامج فى النسخة الاصلية" & Chr(10) & "                     '" & MyEmail1 & "'   " & "للتواصل على الايميل  " & Chr(10) & "                             '" & MyMobile1 & "' او على المحمول          ")
            Exit Sub
        End If

        Dim dn As String
        dn = InputBox("ادخل الحروف الاولى من الدواء المراد البحث عنه")
        MyBase.Cursor = Cursors.WaitCursor
        If dn <> "" Then

            bind.Filter = "drugname like " & "'" & dn & "%'"
            PatCount.Text = CStr(bind.Count)
            If bind.Count = 0 Then
                XtraMessageBox.Show("لا يوجد دواء بهذا الاسم", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If

        MyBase.Cursor = Cursors.Default
    End Sub

    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles FillAllBt.Click
        MyBase.Cursor = Cursors.WaitCursor
        bind.RemoveFilter()
        PatCount.Text = CStr(bind.Count)
        MyBase.Cursor = Cursors.Default
    End Sub


    Private Sub ListBoxControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBoxControl1.SelectedIndexChanged
        Label34.Visible = False
    End Sub



    Private Sub SimpleButton11_Click(sender As Object, e As EventArgs) Handles SimpleButton11.Click
        MyBase.Cursor = Cursors.WaitCursor
        Drugstab.Clear()
        Public_DrugsDB_Fill()
        PatCount.Text = bind.Count
        MyBase.Cursor = Cursors.Default
    End Sub

End Class