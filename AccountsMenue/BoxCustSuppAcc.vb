Imports DevExpress.XtraEditors
Imports DevExpress.XtraPrinting
Imports Npgsql
Imports DevExpress.XtraReports.UI
Imports System.Data
Imports DevExpress.XtraGrid.Views.Grid

Public Class BoxCustSuppAcc
    Dim GridTB As New DataTable
    Dim bind As New BindingSource
    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
    Private Sub Specialist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        MyBase.Cursor = Cursors.WaitCursor
        D1.DateTime = Now.Date
        D2.DateTime = Now.Date
        dd2.Text = D2.Text
        AccTBFill()
        bind.DataSource = AccTB
        TreeListLookUpEdit1.Properties.DataSource = bind
        MyBase.Cursor = Cursors.Default
    End Sub
    Sub AccTBFill()
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using cmd As New NpgsqlCommand("SELECT guid,name,parentguid FROM acc_account where parentguid=41 or parentguid=30 or parentguid=7 or guid=41 or guid=30 or guid=7 ", SQLCON)
                Dim ADP As New NpgsqlDataAdapter(cmd)
                AccTB.Clear()
                ADP.Fill(AccTB)
            End Using
        End Using
    End Sub
    Sub IncomeNetTBFill()

        Using SQLCON As New NpgsqlConnection(ConStr) : SQLCON.Open()

            Dim cmd1 As New NpgsqlCommand("SELECT   acc_day2.debit - acc_day2.credit AS summ,        acc_day1.datee         FROM         acc_day2   INNER JOIN acc_day1 ON (acc_day2.dayno = acc_day1.dayno)  WHERE (acc_day1.datee < @D1)  and  (acc_day2.accguid = @accguid) order by acc_day1.datee,acc_day1.dayno", SQLCON)
            With cmd1.Parameters
                If Not D1.DateTime = Nothing Then
                    .Add(New NpgsqlParameter("@D1", D1.DateTime.Date))
                Else
                    .Add(New NpgsqlParameter("@D1", DBNull.Value))
                End If
                If Not TreeListLookUpEdit1.Text = "" Then
                    .Add(New NpgsqlParameter("@accguid", TreeListLookUpEdit1.EditValue))
                Else
                    .Add(New NpgsqlParameter("@accguid", DBNull.Value))
                End If
            End With
            Dim ADP1 As New NpgsqlDataAdapter(cmd1)
            Dim dt As New DataTable
            ADP1.Fill(dt)
            Dim obj As Object = dt.Compute("SUM(summ)", "")
            If obj Is DBNull.Value Then
                obj = 0
            End If
            '============================================================


            Dim cmd As New NpgsqlCommand("SELECT acc_day2.dayno, acc_account.parentguid AS ParentGuid2, ACC_ACCOUNT_1.name AS ParentName, acc_day2.accguid, acc_account.name AS accname, acc_account.end_account, acc_day2.debit, acc_day2.credit, acc_day1.datee, ACC_ACCOUNT_1.parentguid AS ParentGuid1,acc_day2.note as note2, acc_day1.note as note1,acc_day1.moveno, daytype.typenamear FROM acc_day2 INNER JOIN acc_day1 ON acc_day2.dayno = acc_day1.dayno INNER JOIN acc_account ON acc_day2.accguid = acc_account.guid LEFT JOIN acc_account ACC_ACCOUNT_1 ON acc_account.parentguid = ACC_ACCOUNT_1.guid  INNER JOIN daytype ON (acc_day1.daytypeid=daytype.daytypeid)  WHERE (acc_day1.datee >= @D1) AND (acc_day1.datee <= @D2) and  (acc_day2.accguid = @accguid) order by acc_day1.datee,acc_day1.dayno", SQLCON)
            With cmd.Parameters
                If Not D1.DateTime = Nothing Then
                    .Add(New NpgsqlParameter("@D1", D1.DateTime.Date))
                Else
                    .Add(New NpgsqlParameter("@D1", DBNull.Value))
                End If
                If Not D2.DateTime = Nothing Then
                    .Add(New NpgsqlParameter("@D2", D2.DateTime.Date))
                Else
                    .Add(New NpgsqlParameter("@D2", DBNull.Value))
                End If
                If Not TreeListLookUpEdit1.Text = "" Then
                    .Add(New NpgsqlParameter("@accguid", TreeListLookUpEdit1.EditValue))
                Else
                    .Add(New NpgsqlParameter("@accguid", DBNull.Value))
                End If
            End With
            Dim ADP As New NpgsqlDataAdapter(cmd)
            GridTB.Clear()
            ADP.Fill(GridTB)


            '-----------------------


            If GridTB.Columns.Contains("accbal") = False Then
                GridTB.Columns.Add("accbal", GetType(String))
            End If

            If obj <> 0 Then
                Dim dr As DataRow = GridTB.NewRow
                dr("accbal") = obj
                dr("debit") = 0
                dr("credit") = 0
                dr("note1") = "الرصيد السابق"
                GridTB.Rows.Add(dr)
                GridTB.DefaultView.Sort = "datee ASC , dayno ASC"
                GridTB = GridTB.DefaultView.ToTable
            End If

            Dim BrBal As Double = obj
            Dim sss As Double
            Dim bal As String = ""
            Dim r As DataRow
            For Each r In GridTB.Rows

                If BrBal + r("debit") - r("credit") < 0 Then
                    bal = "(" + ((BrBal + r("debit") - r("credit")) * -1).ToString + ")"
                Else
                    bal = (BrBal + r("debit") - r("credit")).ToString
                End If
                sss = BrBal + r("debit") - r("credit")
                r("accbal") = bal
                BrBal = sss
            Next
            GridControl1.DataSource = GridTB
        End Using
    End Sub

    Private Sub SimpleButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton3.Click
        Me.Close()

    End Sub
    Private Sub gridView1_RowCellStyle(ByVal sender As Object, ByVal e As RowCellStyleEventArgs) Handles GridView1.RowCellStyle
        Dim view As GridView = TryCast(sender, GridView)

        If e.RowHandle = view.FocusedRowHandle Then
            e.Appearance.BackColor = Color.LightYellow 'White 'LightYellow
            e.Appearance.ForeColor = Color.DarkRed
            e.Appearance.Font = New Font(e.Appearance.Font, FontStyle.Bold)

        End If
    End Sub


    Private Sub D2_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles D2.EditValueChanged, D1.EditValueChanged, TreeListLookUpEdit1.EditValueChanged
        MyBase.Cursor = Cursors.WaitCursor
        GridControl1.DataSource = Nothing
        tottxt.Text = ""
        dd2.Text = D2.Text
        AllNetTxt.Text = ""
        DebitCreditLbl.Text = ""

        MyBase.Cursor = Cursors.Default
    End Sub



    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewBtn.Click
        If TreeListLookUpEdit1.Text = "" Then
            XtraMessageBox.Show("يجب اختيار الحساب المراد عرضه", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        MyBase.Cursor = Cursors.WaitCursor
        Dim dbt, crdt, IncNet As Double

        IncomeNetTBFill()
        If GridTB.Rows.Count > 0 Then
            AllNetTxt.Text = GridTB.Rows(GridTB.Rows.Count - 1)("accbal")
            If Not AllNetTxt.Text Is DBNull.Value Then
                If AllNetTxt.Text.StartsWith("(") Then
                    DebitCreditLbl.Text = "دائن"
                    DebitCreditLbl.ForeColor = Color.Red
                End If
                If Not AllNetTxt.Text.StartsWith("(") Then
                    DebitCreditLbl.Text = "مدين"
                    DebitCreditLbl.ForeColor = Color.DarkGreen
                End If
            End If
        End If

        dbt = GridView1.Columns("debit").SummaryText
        crdt = GridView1.Columns("credit").SummaryText
        IncNet = dbt - crdt

        If IncNet < 0 Then
            IncNet = IncNet * -1
            tottxt.Text = "(" & IncNet.ToString & ")"
            tottxt.ForeColor = Color.Red
        Else
            tottxt.Text = IncNet.ToString
            tottxt.ForeColor = Color.Green
        End If
        If GridView1.RowCount = 0 Then
            XtraMessageBox.Show("لا يوجد ادخالات بعد", "", MessageBoxButtons.OK, MessageBoxIcon.Information)

        End If

        MyBase.Cursor = Cursors.Default
    End Sub
   

    Private Sub BoxCustRptBrnt_Click(sender As Object, e As EventArgs) Handles BoxCustRptBrnt.Click

        If Not GridView1.RowCount > 1 Then
            XtraMessageBox.Show("يجب تحديد المدة والضغط على زر عرض", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        MyBase.Cursor = Cursors.WaitCursor
        Dim rr As New AccountProfRpt
        rr.DataSource = GridTB
        '=======================================
        '================خاص بالتقارير المصصمة================
        RptDesigner = rr
        Dim btn As DevExpress.XtraEditors.SimpleButton = CType(sender, DevExpress.XtraEditors.SimpleButton)
        btnrptname = btn.Name
        LoadDefaultRpt()
        If Not allPath = "" Then
            rr.LoadLayout(allPath)
        End If
        '===================================
        rr.A1.Text = If(IsDBNull(DocDr("sername")), String.Empty, CStr(DocDr("sername")))
        rr.A2.Text = If(IsDBNull(DocDr("name")), String.Empty, CStr(DocDr("name")))
        rr.A3.Text = If(IsDBNull(DocDr("line1")), String.Empty, CStr(DocDr("line1")))
        rr.A4.Text = If(IsDBNull(DocDr("line2")), String.Empty, CStr(DocDr("line2")))

        rr.AD1.Text = If(IsDBNull(DocDr("adress1")), String.Empty, CStr(DocDr("adress1")))

        '============special filds
        'rr.ExportOptions.Pdf.NeverEmbeddedFonts = "PT Bold Mirror"
        rr.PaperKind = Printing.PaperKind.A4
        rr.d1.Text = D1.Text
        rr.d2.Text = D2.Text

        rr.TotTxt.Text = tottxt.Text
        rr.TotTxt.ForeColor = tottxt.ForeColor

        rr.AllBatTxt.Text = "الرصيد الكلى حتى: " & dd2.Text & " = " & AllNetTxt.Text & "  " & DebitCreditLbl.Text

        rr.ShowPrintMarginsWarning = False
        rr.ShowPreviewMarginLines = False
        If Not DocDr("parenc") Is DBNull.Value Then rr.Watermark.ImageTransparency = CInt(DocDr("parenc"))
        rr.Logoimg.Image = LoggoImg
        rr.Watermark.Image = BGImg
        rr.ShowPreviewDialog()


        MyBase.Cursor = Cursors.Default
    End Sub
    Private Sub DayBtn_Click(sender As Object, e As EventArgs) Handles DayBtn.Click
        D1.DateTime = CDate(Now.Date.ToString("yyyy/MM/dd"))
        D2.DateTime = CDate(Now.Date.ToString("yyyy/MM/dd"))
    End Sub

    Private Sub MonthBtn_Click(sender As Object, e As EventArgs) Handles MonthBtn.Click
        Dim m As Integer = Month(Now.Date)
        Dim y As Integer = Year(Now.Date)
        'Dim st As String = ("1/" & m & "/" & y).ToString("dd/MM/yyyy")
        D1.DateTime = CDate(Convert.ToDateTime((m & "/" & "1/" & y)).ToString("yyyy/MM/dd"))
        D2.DateTime = Now.Date
    End Sub

    Private Sub YearBtn_Click(sender As Object, e As EventArgs) Handles YearBtn.Click
        'Dim m As Integer = Month(Now.Date)
        Dim y As Integer = Year(Now.Date)
        D1.DateTime = CDate(Convert.ToDateTime("01/01/" & y).ToString("yyyy/MM/dd"))
        D2.DateTime = Now.Date
    End Sub

    Private Sub FirstBtn_Click(sender As Object, e As EventArgs) Handles FirstBtn.Click
        Try
            Dim cc As Object = ConClss.Select_Max("SELECT count(dayno) FROM acc_day1")
        If Not cc Is DBNull.Value Then
            Dim obj As Object = ConClss.Select_Max("SELECT min(datee) FROM acc_day1")
            If Not obj Is DBNull.Value Then
                D1.DateTime = CDate(Convert.ToDateTime(obj).ToString("yyyy/MM/dd"))
                D2.DateTime = Now.Date
            End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    '===========================خاص بالتقارير وتصميمها=================
    Private Sub ToolStripMenuItem6_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem6.Click
        MyBase.Cursor = Cursors.WaitCursor
        Dim ss As New ReportDesigner
        ss.ShowDialog()
        MyBase.Cursor = Cursors.Default
    End Sub
    Private Sub ToolStripMenuItem7_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem7.Click
        MyBase.Cursor = Cursors.WaitCursor
        Positionn = 999
        RptFilesDisplayFrm.ShowDialog()
        MyBase.Cursor = Cursors.Default
    End Sub

    Private Sub ContextMenuReport_Opening1(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ContextMenuReport.Opening
        Dim menu As ContextMenuStrip = CType(sender, ContextMenuStrip)
        Dim sourceControl As System.Windows.Forms.Control = menu.SourceControl
        BtnRptMenue = sourceControl.Name
        '--------------------------------------------
        Dim foundRow As DataRow() = RptFilesTB.Select("btnrptname = '" & BtnRptMenue & "' and defaultrpt =  '" & Convert.ToBoolean("True") & "'")
        If (foundRow.Length = 0 And RptDesigner Is Nothing) Or BtnRptMenue <> btnrptname Then
            e.Cancel = True
            XtraMessageBox.Show("يجب النقر كليك شمال اولا ثم قفل التقرير ثم كليك يمين")
            Exit Sub
        Else
            e.Cancel = False
        End If
    End Sub
End Class
