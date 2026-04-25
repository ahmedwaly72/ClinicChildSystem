Option Strict Off
Imports DevExpress.XtraEditors
Imports System.IO
Imports DevExpress.XtraGrid.Views.Grid
Imports Npgsql
Imports System.Data

Public Class DrugsSearchFrm
    Dim dn As String
    Dim bbt As Integer
    Dim bind As New BindingSource
    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub


    Private Sub Specialist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If AdBt = 55 Then
            Label34.Visible = True
        End If
        '===========================
        TextEdit10.Properties.DataSource = dosageDt
        bind.DataSource = Drugstab
        '=========================
        databinding()
        ListBoxControl1.DataSource = bind

        bind.RemoveFilter()
        PatCount.Text = bind.Count
    End Sub
    Sub databinding()
       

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

    Private Sub EXIET_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXIET.Click
        bind.RemoveFilter()
        Me.Close()
    End Sub



    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles SimpleButton4.Click
        MyBase.Cursor = Cursors.WaitCursor
        bind.RemoveFilter()
        PatCount.Text = CStr(bind.Count)



        Label33.Text = "جميع الادوية"
        TextSearch.Text = ""
       
        MyBase.Cursor = Cursors.Default
    End Sub
  

    Private Sub SimpleButton5_Click(sender As Object, e As EventArgs) Handles SimpleButton5.Click
        'If GetLic = True Then
        '    XtraMessageBox.Show("هذه النسخة تجريبية - سوف يتم تفعيل كل وظائف البرنامج فى النسخة الاصلية" & Chr(10) & "                     '" & MyEmail1 & "'   " & "للتواصل على الايميل  " & Chr(10) & "                             '" & MyMobile1 & "' او على المحمول          ")
        '    Exit Sub
        'End If
       
        If TextSearch.Text <> "" Then
            dn = TextSearch.Text
            If RadioStartWith.Checked = True Then
                '===============
                If RadioButton4.Checked = True Then
                    bind.Filter = "drugname like " & "'" & dn & "%'"
                    PatCount.Text = CStr(bind.Count)

                    If bind.Count = 0 Then
                        Label33.Text = "لا يوجد دواء بهذا الاسم"
                    Else
                        Label33.Text = "اسماء الادوية التى تبدأ بـ" & " " & "(" & dn & ")"
                    End If
                End If
                '========================
                If RadioButton3.Checked = True Then
                    bind.Filter = "composition like " & "'" & dn & "%'"
                    PatCount.Text = CStr(bind.Count)
                    If bind.Count = 0 Then
                        Label33.Text = "لا يوجد تركيب بهذا الاسم"
                    Else
                        Label33.Text = "تركيبات الادوية التى تبدأ بـ" & " " & "(" & dn & ")"
                    End If
                End If
                '=====================
                If RadioButton5.Checked = True Then
                    bind.Filter = "usedto like " & "'" & dn & "%'"
                    PatCount.Text = CStr(bind.Count)
                    If bind.Count = 0 Then
                        Label33.Text = "لا يوجد استخدام بهذا الاسم"
                    Else
                        Label33.Text = "استخدامات الادوية التى تبدأ بـ" & " " & "(" & dn & ")"
                    End If

                End If
            End If


            If RadioContainOn.Checked = True Then
                '===============
                If RadioButton4.Checked = True Then
                    bind.Filter = "drugname like " & "'%" & dn & "%'"
                    PatCount.Text = CStr(bind.Count)
                    If bind.Count = 0 Then
                        Label33.Text = "لا يوجد دواء يحتوى على هذا الاسم"
                    Else
                        Label33.Text = "اسماء الادوية التى تحتوى على" & " " & "(" & dn & ")"
                    End If

                End If
                '========================
                If RadioButton3.Checked = True Then
                    bind.Filter = "composition like " & "'%" & dn & "%'"
                    PatCount.Text = CStr(bind.Count)
                    If bind.Count = 0 Then
                        Label33.Text = "لا يوجد تركيب يحتوى على هذا الاسم"
                    Else
                        Label33.Text = "تركيبات الادوية التى تحتوى على" & " " & "(" & dn & ")"
                    End If

                End If
                '=====================
                If RadioButton5.Checked = True Then
                    bind.Filter = "usedto like " & "'%" & dn & "%'"
                    PatCount.Text = CStr(bind.Count)
                    If bind.Count = 0 Then
                        XtraMessageBox.Show("لا يوجد استخدام بهذا الاسم", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Label33.Text = "لا يوجد استخدام بهذا الاسم"
                    Else
                        Label33.Text = "استخدامات الادوية التى تحتوى على" & " " & "(" & dn & ")"
                    End If

                End If

            End If

        Else
            MessageBox.Show("يجب ادخال نص للبحث")
        End If
    End Sub
    Private Sub ListBoxControl1_MouseDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ListBoxControl1.MouseDoubleClick
        If AdBt = 55 Then
            Me.Close()
        End If
    End Sub

 
End Class