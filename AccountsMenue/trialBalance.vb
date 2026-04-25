Imports DevExpress.XtraEditors
Imports DevExpress.XtraPrinting
Imports Npgsql
Imports DevExpress.XtraReports.UI
Imports System.Data

Public Class trialBalance

    Sub New()
        InitializeComponent()
    End Sub
    Dim IncomeNetTB As New DataTable
    Private Sub Form_keydown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub


    Private Sub Specialist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        MyBase.Cursor = Cursors.WaitCursor


        D1.DateTime = Now.Date
        D2.DateTime = Now.Date

        MyBase.Cursor = Cursors.Default
    End Sub

    Sub IncomeNetTBFill()
        Using SQLCON As New NpgsqlConnection(ConStr) : SQLCON.Open()

            Using cmd As New NpgsqlCommand("SELECT   acc_day2.dayno,  acc_account.parentguid AS ParentGuid2,  ACC_ACCOUNT_1.name AS ParentName,  acc_day2.accguid,  acc_account.name AS accname,  acc_account.end_account,  acc_day2.debit,  acc_day2.credit,  acc_day1.datee,  ACC_ACCOUNT_1.parentguid AS ParentGuid1,  COALESCE(acc_day1.note, '') || ' ' || COALESCE(acc_day2.note, '') AS Note, acc_day1.moveno, daytype.typenamear FROM acc_day2   INNER JOIN acc_day1 ON (acc_day2.dayno = acc_day1.dayno)   INNER JOIN acc_account ON (acc_day2.accguid = acc_account.guid)   LEFT OUTER JOIN acc_account ACC_ACCOUNT_1 ON (acc_account.parentguid = ACC_ACCOUNT_1.guid)   INNER JOIN daytype ON (acc_day1.daytypeid = daytype.daytypeid)   WHERE (acc_day1.datee >= @D1) AND (acc_day1.datee <= @D2)", SQLCON)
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

                End With
                Dim ADP As New NpgsqlDataAdapter(cmd)
                IncomeNetTB.Clear()
                '-------------------------

                ADP.Fill(IncomeNetTB)

            End Using
        End Using

        '-----------------------
        GridControl1.DataSource = IncomeNetTB
    End Sub

    Private Sub SimpleButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton3.Click
        Me.Close()

    End Sub



    Private Sub D2_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles D2.EditValueChanged, D1.EditValueChanged
        MyBase.Cursor = Cursors.WaitCursor
        IncomeNetTB.Clear()
        MyBase.Cursor = Cursors.Default
    End Sub



    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton2.Click
        MyBase.Cursor = Cursors.WaitCursor

        IncomeNetTBFill()

        If GridView1.RowCount = 0 Then
            XtraMessageBox.Show("لا يوجد ادخالات بعد", "", MessageBoxButtons.OK, MessageBoxIcon.Information)

        End If

        MyBase.Cursor = Cursors.Default
    End Sub

    Private Sub SimpleButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton4.Click
        If Not IncomeNetTB.Rows.Count > 0 Then
            XtraMessageBox.Show("يجب تحديد المدة والضغط على زر عرض", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        MyBase.Cursor = Cursors.WaitCursor
        Dim rr As New trialBalance2
        rr.DataSource = IncomeNetTB
        '=======================================
        rr.A1.Text = If(IsDBNull(DocDr("sername")), String.Empty, CStr(DocDr("sername")))
        rr.A2.Text = If(IsDBNull(DocDr("name")), String.Empty, CStr(DocDr("name")))
        rr.A3.Text = If(IsDBNull(DocDr("line1")), String.Empty, CStr(DocDr("line1")))
        ' rr.A4.Text = If(IsDBNull(DocDr("line2")), String.Empty, CStr(DocDr("line2")))

        rr.AD1.Text = If(IsDBNull(DocDr("adress1")), String.Empty, CStr(DocDr("adress1")))

        '============special filds
        'rr.ExportOptions.Pdf.NeverEmbeddedFonts = "PT Bold Mirror"
        rr.PaperKind = Printing.PaperKind.A4
        rr.d1.Text = D1.Text
        rr.d2.Text = D2.Text


        rr.ShowPrintMarginsWarning = False
        rr.ShowPreviewMarginLines = False
        If Not DocDr("parenc") Is DBNull.Value Then rr.Watermark.ImageTransparency = CInt(DocDr("parenc"))
        rr.Logoimg.Image = LoggoImg
        rr.Watermark.Image = BGImg
        rr.ShowPreviewDialog()


        MyBase.Cursor = Cursors.Default
    End Sub
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click

        If Not IncomeNetTB.Rows.Count > 0 Then
            XtraMessageBox.Show("يجب تحديد المدة والضغط على زر عرض", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        MyBase.Cursor = Cursors.WaitCursor
        Dim rr As New trialBalance1
        rr.DataSource = IncomeNetTB
        '=======================================
        rr.A1.Text = If(IsDBNull(DocDr("sername")), String.Empty, CStr(DocDr("sername")))
        rr.A2.Text = If(IsDBNull(DocDr("name")), String.Empty, CStr(DocDr("name")))
        rr.A3.Text = If(IsDBNull(DocDr("line1")), String.Empty, CStr(DocDr("line1")))
        'rr.A4.Text = If(IsDBNull(DocDr("line2")), String.Empty, CStr(DocDr("line2")))

        rr.AD1.Text = If(IsDBNull(DocDr("adress1")), String.Empty, CStr(DocDr("adress1")))

        '============special filds
        'rr.ExportOptions.Pdf.NeverEmbeddedFonts = "PT Bold Mirror"
        rr.PaperKind = Printing.PaperKind.A4
        rr.d1.Text = D1.Text
        rr.d2.Text = D2.Text


        rr.ShowPrintMarginsWarning = False
        rr.ShowPreviewMarginLines = False
        If Not DocDr("parenc") Is DBNull.Value Then rr.Watermark.ImageTransparency = CInt(DocDr("parenc"))
        rr.Logoimg.Image = LoggoImg
        rr.Watermark.Image = BGImg
        rr.ShowPreviewDialog()


        MyBase.Cursor = Cursors.Default
    End Sub

    Private Sub SimpleButton5_Click(sender As Object, e As EventArgs) Handles SimpleButton5.Click
        If Not IncomeNetTB.Rows.Count > 0 Then
            XtraMessageBox.Show("يجب تحديد المدة والضغط على زر عرض", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        MyBase.Cursor = Cursors.WaitCursor
        Dim rr As New trialBalance3
        rr.DataSource = IncomeNetTB
        '=======================================
        rr.A1.Text = If(IsDBNull(DocDr("sername")), String.Empty, CStr(DocDr("sername")))
        rr.A2.Text = If(IsDBNull(DocDr("name")), String.Empty, CStr(DocDr("name")))
        rr.A3.Text = If(IsDBNull(DocDr("line1")), String.Empty, CStr(DocDr("line1")))
        ' rr.A4.Text = If(IsDBNull(DocDr("line2")), String.Empty, CStr(DocDr("line2")))

        rr.AD1.Text = If(IsDBNull(DocDr("adress1")), String.Empty, CStr(DocDr("adress1")))

        '============special filds
        'rr.ExportOptions.Pdf.NeverEmbeddedFonts = "PT Bold Mirror"
        rr.PaperKind = Printing.PaperKind.A4
        rr.d1.Text = D1.Text
        rr.d2.Text = D2.Text


        rr.ShowPrintMarginsWarning = False
        rr.ShowPreviewMarginLines = False
        If Not DocDr("parenc") Is DBNull.Value Then rr.Watermark.ImageTransparency = CInt(DocDr("parenc"))
        rr.Logoimg.Image = LoggoImg
        rr.Watermark.Image = BGImg
        rr.ShowPreviewDialog()


        MyBase.Cursor = Cursors.Default
    End Sub

    Private Sub DayBtn_Click(sender As Object, e As EventArgs) Handles DayBtn.Click
        D1.DateTime = Now.Date.ToString("yyyy/MM/dd")
        D2.DateTime = Now.Date.ToString("yyyy/MM/dd")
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
        D1.DateTime = Convert.ToDateTime("01/01/" & y).ToString("yyyy/MM/dd")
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
End Class