Imports DevExpress.XtraEditors
Imports Npgsql
Imports System.Data
Imports DevExpress.XtraTreeList
Imports DevExpress.Utils.Menu
Public Class AccountsTreeFrm
    Dim bt As Integer = 0
    Dim accTB As New DataTable
    Dim bind As New BindingSource
    Sub New()
        InitializeComponent()
        ParentAccFill()
        EndAccFill()
    End Sub
    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub


    Private Sub EXIET_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXIET.Click
        Me.Close()
    End Sub

    Private Sub AccountsTreeFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If kindno = 1 Then
            AddBT.Enabled = allowAdd
            DelBt.Enabled = allowDel
            ' SaveBt.Enabled = allowSave
        End If
        TreeList1.ExpandAll()
        bt = 0
    End Sub
    Sub ParentAccFill()

        ConClss.FillDataTable(accTB, "SELECT * FROM acc_account")
        ParentAccTreeLookup.Properties.DataSource = accTB
        bind.DataSource = accTB
        TreeList1.DataSource = bind
        '==================
        AccNameTxt.DataBindings.Clear()
        ParentAccTreeLookup.DataBindings.Clear()
        EndAccLookup.DataBindings.Clear()
        guid.DataBindings.Clear()
        FixedTxt.DataBindings.Clear()

        guid.DataBindings.Add(New Binding("Text", bind, "guid"))
        AccNameTxt.DataBindings.Add(New Binding("Text", bind, "name"))
        ParentAccTreeLookup.DataBindings.Add(New Binding("EditValue", bind, "parentguid"))
        EndAccLookup.DataBindings.Add(New Binding("EditValue", bind, "end_account"))
        FixedTxt.DataBindings.Add(New Binding("Text", bind, "fixed"))
    End Sub

    Sub EndAccFill()
        Dim dt As New DataTable
        dt.Clear()
        ConClss.FillDataTable(accTB, "SELECT * FROM acc_account")
        ConClss.FillDataTable(dt, "SELECT * FROM Acc_TB_END")

        EndAccLookup.Properties.DisplayMember = "name"
        EndAccLookup.Properties.ValueMember = "id"
        EndAccLookup.Properties.DataSource = dt
    End Sub

    Private Sub AddBT_Click(sender As Object, e As EventArgs) Handles AddBT.Click
        Try
            nodeClear()
            ParentAccTreeLookup.Properties.ReadOnly = False
            EndAccLookup.Properties.ReadOnly = False
            bt = 1
        Catch ex As Exception
            MessageBox.Show(ex.ToString)
        End Try
    End Sub
    Sub nodeClear()
        AccNameTxt.Text = ""
        guid.Text = ""
        ParentAccTreeLookup.EditValue = Nothing
        EndAccLookup.EditValue = Nothing
    End Sub
    Private Sub SaveBt_Click(sender As Object, e As EventArgs) Handles SaveBt.Click
        '====================
        If kindno = 1 Then
            If allowSave = False And bt <> 1 Then XtraMessageBox.Show("ليس مسموح لك بالتعديل") : Exit Sub
        End If
        '====================
        'Try
        If bt = 0 Then
            If FixedTxt.Text = "1" Then
                XtraMessageBox.Show("لا يمكن التعديل على هذا الحساب - من الحسابات الثابتة" & vbCrLf & " او تم اضافة هذا الحساب من داخل نوافذ البرنامج" & vbCrLf & "يمكن التعديل فقط على الحسابات المضافة هنا", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
                '-------------------
                accTB.RejectChanges()
                bind.CancelEdit()
                bt = 0
                '-----------------------
                Exit Sub
            End If
        End If
        If AccNameTxt.Text = Nothing Then
            XtraMessageBox.Show("يجب ادخال اسم الحساب", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        '------------------------------------------------------------
        If ParentAccTreeLookup.Text = Nothing Then
            XtraMessageBox.Show("يجب ادخال الحساب الرئيسي", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        '------------------------------------------------------------
        If EndAccLookup.Text = Nothing Then
            XtraMessageBox.Show("يجب ادخال الحساب الختامي", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        '------------------------------------------------------------
        Dim pg As Integer = ParentAccTreeLookup.EditValue
        If bt = 1 Then
            Dim DR As NpgsqlDataReader
            DR = ConClss.Reader_Txt("SELECT * FROM acc_account WHERE name='" & AccNameTxt.Text & "'")
            If DR.HasRows = True Then
                DR.Close()
                XtraMessageBox.Show("الاسم موجود من قبل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            DR.Close()
            '------------------------------------------------------------
            Dim obj As Object = ConClss.Select_Max("SELECT Max(guid) FROM acc_account")
            If Not obj Is DBNull.Value Then
                guid.Text = (CInt(obj) + 1).ToString
            Else
                guid.Text = "1"
            End If
            '==============
            '-----------------------------------------------------------------

            ConClss.Execute_Txt("INSERT INTO  acc_account (guid,name,parentguid,end_account)VALUES('" & guid.Text & "' , '" & AccNameTxt.Text & "','" & pg & "'," & Convert.ToInt32(EndAccLookup.EditValue) & ")")
            XtraMessageBox.Show("تمت عملية الاضافة بنجاح", "تاكيد", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Else
            ConClss.Execute_Txt("UPDATE acc_account SET name = '" & AccNameTxt.Text & "',parentguid='" & pg & "',end_account= " & EndAccLookup.EditValue & " WHERE guid='" & guid.Text & "'")
            XtraMessageBox.Show("تمت عملية التعديل بنجاح", "تاكيد", MessageBoxButtons.OK, MessageBoxIcon.Information)

        End If
        'Dim nodd As DevExpress.XtraTreeList.Nodes.TreeListNode
        'nodd = TreeList1.Nodes.TreeList.FocusedNode
        ParentAccFill()
        TreeList1.ExpandAll()
        'TreeList1.SetFocusedNode(nodd)
        bt = 0
        'Catch ex As Exception
        '    MessageBox.Show(ex.ToString)
        'End Try
    End Sub
    Private Sub DelBt_Click(sender As Object, e As EventArgs) Handles DelBt.Click
        If guid.Text = "" Then
            XtraMessageBox.Show("اختر الحساب المراد حذفه اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Stop)

            Exit Sub
        End If
        Dim DR As NpgsqlDataReader
        DR = ConClss.Reader_Txt("SELECT * FROM acc_account WHERE guid='" & guid.Text & "'")
        Dim id, pid, fx As Integer
        If DR.HasRows = True Then
            While DR.Read
                id = DR("guid")
                pid = DR!parentguid
                fx = DR!fixed
            End While
        End If
        DR.Close()
        '==========================================
        If fx = 1 Then
            XtraMessageBox.Show("هذا من الحسابات الثابته يمنع حذفه", "ممنوع", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Exit Sub
        End If
        '==========================================
        DR = ConClss.Reader_Txt("SELECT * FROM acc_account WHERE parentguid='" & guid.Text & "'")
        If DR.HasRows = True Then
            XtraMessageBox.Show("هذا الحساب له حسابات فرعية يمنع حذفه", "ممنوع", MessageBoxButtons.OK, MessageBoxIcon.Stop)

            Exit Sub
        End If
        DR.Close()
        '==========================================
        DR = ConClss.Reader_Txt("SELECT * FROM acc_day2 WHERE accguid='" & guid.Text & "'")
        If DR.HasRows = True Then
            XtraMessageBox.Show("هذا الحساب له قيود فى حسابات اليومية يمنع حذفه", "ممنوع", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Exit Sub
        End If
        DR.Close()
        '==========================================

        '=====================
        Dim dd As Integer
        dd = XtraMessageBox.Show("سوف يتم حذف هذا الحساب نهائيا", "حذف  ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If dd = 6 Then
            ConClss.Execute_Txt("delete from  acc_account where guid='" & Val(guid.Text) & "'")
            nodeClear()
            ParentAccFill()
        End If
        '==========================================
        DR.Close()
        bt = 0
    End Sub
    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        ParentAccFill()
        TreeList1.ExpandToLevel(0)
        bt = 0
    End Sub

    Private Sub TreeList1_PopupMenuShowing(ByVal sender As Object, _
ByVal e As PopupMenuShowingEventArgs) Handles TreeList1.PopupMenuShowing

        If TreeList1.OptionsBehavior.ReadOnly = False Then
            Dim view As TreeList = CType(sender, TreeList)

            e.Menu.Items.Clear()
            Dim item As New DXMenuItem("&Delete current Row" & "   Del", AddressOf OnDeleteRowvaccineClick1, ImageCollection1.Images(0))
            'item.Tag = New RowInfo(view, rowHandle)
            e.Menu.Items.Add(item)
        End If
    End Sub
    Sub OnDeleteRowvaccineClick1(ByVal sender As Object, ByVal e As EventArgs)
        DelBt.PerformClick()
    End Sub

    Private Sub BackBt_Click(sender As Object, e As EventArgs) Handles BackBt.Click
        accTB.RejectChanges()
        bind.CancelEdit()
        bt = 0
    End Sub
End Class