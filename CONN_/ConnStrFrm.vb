Imports DevExpress.XtraEditors
Imports Npgsql
Imports System.IO
Imports System.Diagnostics
Imports System.Windows.Forms

Public Class ConnStrFrm
    ' عند إغلاق النموذج
    Private Sub ConnStrFrm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        End
    End Sub

    ' عند تحميل النموذج
    Private Sub ConnStrFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeFields()
    End Sub

    ' تهيئة الحقول بقيم افتراضية
    Private Sub InitializeFields()
        ServerNameTxt.Text = "127.0.0.1"
        DbNameTxt.Text = "ClinicDb"
        UserNameTxt.Text = "postgres"
        UserPassTxt.Text = "123"
    End Sub

    ' عند النقر على زر الاستعادة
    Private Sub ConnectBtn_Click(sender As Object, e As EventArgs) Handles ConnectBtn.Click
        If Not ValidateInputs() Then Exit Sub

        Me.Hide()

        Dim connectionString As String = BuildConnectionString()
        If String.IsNullOrEmpty(connectionString) Then
            XtraMessageBox.Show("لم يتم إدخال بيانات السيرفر - أعد المحاولة مرة اخرى")
            End
        End If

        SaveConnectionString(connectionString)
        XtraMessageBox.Show("تم الدخول الى قاعدة البيانات بنجاح" & vbCrLf & "هذه الرسالة عند فتح البرنامج لاول مرة فقط" & vbCrLf & "يرجى اعادة فتح البرنامج مرة اخرى", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End
    End Sub

    ' التحقق من صحة الإدخالات
    Private Function ValidateInputs() As Boolean
        If String.IsNullOrWhiteSpace(ServerNameTxt.Text) Then
            XtraMessageBox.Show("يجب ادخال اسم السيرفر")
            Return False
        End If
        If String.IsNullOrWhiteSpace(DbNameTxt.Text) Then
            XtraMessageBox.Show("يجب ادخال اسم قاعدة البيانات")
            Return False
        End If
        If String.IsNullOrWhiteSpace(UserNameTxt.Text) Then
            XtraMessageBox.Show("يجب ادخال اسم المستخدم على السيرفر")
            Return False
        End If
        If String.IsNullOrWhiteSpace(UserPassTxt.Text) Then
            XtraMessageBox.Show("يجب ادخال كلمة المرور")
            Return False
        End If
        Return True
    End Function

    ' بناء سلسلة الاتصال
    Private Function BuildConnectionString() As String
        Dim ServerName As String = ServerNameTxt.Text
        Dim ServerDbName As String = DbNameTxt.Text
        Dim ServerUserName As String = UserNameTxt.Text
        Dim ServerUserPass As String = UserPassTxt.Text
        'ConStr = "Server=" & ServerName & ";Port=5432;Database=" & ServerDbName & ";User Id=" & ServerUserName & ";Password=" & ServerUserPass & ",KeepAlive = 30,Tcp Keepalive = True,Connection Idle Lifetime=200,MaxPoolSize=200,Timeout=30;CommandTimeout=30"

        'Return String.Format("Server={0};Port=5432;Database={1};User Id={2};Password={3};Pooling=true;MinPoolSize=1;MaxPoolSize=100;Timeout=30;CommandTimeout=30", ServerName, ServerDbName, ServerUserName, ServerUserPass)

        Return String.Format("Server={0};Port=5432;Database={1};User Id={2};Password={3};Pooling=true", ServerName, ServerDbName, ServerUserName, ServerUserPass)
    End Function

    ' حفظ سلسلة الاتصال في الإعدادات
    Private Sub SaveConnectionString(connectionString As String)
        SaveSetting("FAMILYCLINIC", "SETTING", "ConnStrPostChildCL", connectionString)
    End Sub

End Class

