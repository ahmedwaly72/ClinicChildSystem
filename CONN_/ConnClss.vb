
Imports System.IO
Imports System.Data
Imports Npgsql
Imports System.Management
Imports System.Net.NetworkInformation
Imports DevExpress.XtraEditors
Imports System.Runtime.ProfileOptimization
Imports System.Runtime

Public Class ConnClss

    Public Sub New()
        '=============================
        Dim mm As String = Application.StartupPath & "\"

        If System.IO.Directory.Exists(mm & "Myprofiles\") = False Then
            IO.Directory.CreateDirectory(mm & "Myprofiles")
        End If
        ' Defines where to store JIT profiles
        ProfileOptimization.SetProfileRoot(mm & "Myprofiles")
        ' Enables Multicore JIT with the specified profile
        ProfileOptimization.StartProfile("Startup.Profile")
    End Sub
    Public Sub UpdateNoParamFill(ByVal TB As DataTable, ByVal CmdStr As String)
        If TB.Rows.Count = 0 Then Exit Sub
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                Dim builder As New NpgsqlCommandBuilder(ADP)
                builder.ConflictOption = ConflictOption.OverwriteChanges
                ADP.Update(TB)
                TB.Clear()
                ADP.Fill(TB)
            End Using
        End Using
    End Sub
    Public Sub Update1ParamFillDate(ByVal TB As DataTable, ByVal CmdStr As String, ByVal Param1 As Date)
        If TB.Rows.Count = 0 Then Exit Sub
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                SELECTcmd.Parameters.AddWithValue("@Param1", Param1)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                Dim builder As New NpgsqlCommandBuilder(ADP)
                builder.ConflictOption = ConflictOption.OverwriteChanges
                ADP.Update(TB)
                TB.Clear()
                ADP.Fill(TB)
            End Using
        End Using
    End Sub

    Public Sub Update1ParamFill(ByVal TB As DataTable, ByVal CmdStr As String, ByVal Param1 As Integer)
        If TB.Rows.Count = 0 Then Exit Sub
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                SELECTcmd.Parameters.AddWithValue("@Param1", Param1)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                Dim builder As New NpgsqlCommandBuilder(ADP)
                builder.ConflictOption = ConflictOption.OverwriteChanges
                ADP.Update(TB)
                TB.Clear()
                ADP.Fill(TB)
            End Using
        End Using
    End Sub
 Public Sub Update1ParamNoFill(ByVal TB As DataTable, ByVal CmdStr As String, ByVal Param1 As Integer)
        If TB.Rows.Count = 0 Then Exit Sub
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                SELECTcmd.Parameters.AddWithValue("@Param1", Param1)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                Dim builder As New NpgsqlCommandBuilder(ADP)
                builder.ConflictOption = ConflictOption.OverwriteChanges
                ADP.Update(TB)
            End Using
        End Using
    End Sub
    Public Sub Update2Param(ByVal TB As DataTable, ByVal CmdStr As String, ByVal Param1 As Integer, ByVal Param2 As Integer)
        If TB.Rows.Count = 0 Then Exit Sub
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                SELECTcmd.Parameters.AddWithValue("@Param1", Param1)
                SELECTcmd.Parameters.AddWithValue("@Param2", Param2)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                Dim builder As New NpgsqlCommandBuilder(ADP)
                builder.ConflictOption = ConflictOption.OverwriteChanges
                ADP.Update(TB)
                TB.Clear()
                ADP.Fill(TB)
            End Using
        End Using
    End Sub
    Public Sub Fill1ParamDate(ByVal TB As DataTable, ByVal CmdStr As String, ByVal Param1 As Date)
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                SELECTcmd.Parameters.AddWithValue("@Param1", Param1)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                TB.Clear()
                ADP.Fill(TB)
            End Using
        End Using
    End Sub
    Public Sub Fill1ParamString(ByVal TB As DataTable, ByVal CmdStr As String, ByVal Param1 As String)
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                SELECTcmd.Parameters.AddWithValue("@Param1", Param1)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                TB.Clear()
                ADP.Fill(TB)
            End Using
        End Using
    End Sub
    Public Sub Fill1Param(ByVal TB As DataTable, ByVal CmdStr As String, ByVal Param1 As Integer)
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                SELECTcmd.Parameters.AddWithValue("@Param1", Param1)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                TB.Clear()
                ADP.Fill(TB)
            End Using
        End Using
    End Sub
    Public Sub Fill2Param(ByVal TB As DataTable, ByVal CmdStr As String, ByVal Param1 As Integer, ByVal Param2 As Integer)
        Using SQLCON As New NpgsqlConnection(ConStr)
            SQLCON.Open()
            Using SELECTcmd As New NpgsqlCommand(CmdStr, SQLCON)
                SELECTcmd.Parameters.AddWithValue("@Param1", Param1)
                SELECTcmd.Parameters.AddWithValue("@Param2", Param2)
                Dim ADP As New NpgsqlDataAdapter(SELECTcmd)
                TB.Clear()
                ADP.Fill(TB)
            End Using
        End Using
    End Sub
    Public Sub FillDataTable(ByRef dt As DataTable, ByVal query As String)
        Using conn As New NpgsqlConnection(ConStr)
            conn.Open()
            Using cmd As New NpgsqlCommand(query, conn)
                Using da As New NpgsqlDataAdapter(cmd)
                    dt.Clear()
                    da.Fill(dt)
                End Using
            End Using
        End Using
    End Sub
    Public Sub FillDataTable2(ByRef dt As DataTable, ByVal query As String)
        Using conn As New NpgsqlConnection(ConStr)
            conn.Open()
            Using cmd As New NpgsqlCommand(query, conn)
                Using da As New NpgsqlDataAdapter(cmd)
                    dt.Clear()
                    da.Fill(dt)
                End Using
            End Using
        End Using
    End Sub
    Public Sub Execute_Txt(ByVal TXT_ As String)
        ' لتنفيذ جمل الإدخال والتحديث والحذف
        Using SCON As New NpgsqlConnection(ConStr)
            SCON.Open()
            Using CMD As New NpgsqlCommand(TXT_, SCON)
                CMD.CommandType = CommandType.Text
                CMD.ExecuteNonQuery()
            End Using
        End Using
    End Sub
    Public Function Reader_Txt(ByVal TXT_ As String) As NpgsqlDataReader
        Dim SCON As New NpgsqlConnection(ConStr) : SCON.Open()
        Dim command As New NpgsqlCommand(TXT_, SCON)
        Return command.ExecuteReader(CommandBehavior.CloseConnection)
    End Function

    Public Function Select_Max(ByVal query As String) As Object
        Using SqlConn As New NpgsqlConnection(ConStr)
            SqlConn.Open()
            Using cmd As New NpgsqlCommand(query, SqlConn)
                Dim result As Object = cmd.ExecuteScalar()
                If result Is DBNull.Value Then
                    result = 0
                End If
                Return result
            End Using
        End Using
    End Function
    ' استخدام للتواريخ او الاسماء
    Public Function Select_Max2(ByVal query As String) As Object
        Using SqlConn As New NpgsqlConnection(ConStr)
            SqlConn.Open()
            Using cmd As New NpgsqlCommand(query, SqlConn)
                Dim result As Object = cmd.ExecuteScalar()
                Return result
            End Using
        End Using
    End Function
    Public Function Select_ByParam(ByVal query As String, Optional ByVal parameters As Dictionary(Of String, Object) = Nothing) As Object
        Using SqlConn As New NpgsqlConnection(ConStr)
            SqlConn.Open()
            Using cmd As New NpgsqlCommand(query, SqlConn)
                If parameters IsNot Nothing Then
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                End If
                Dim result As Object = cmd.ExecuteScalar()
                Return result
            End Using
        End Using
    End Function

    '===================خاص برقم الماك ادريس 2026 ===========
    Function GetMacAddress2024() As String
        Dim macAddr As String = String.Empty
        Dim nics As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()

        For Each nic As NetworkInterface In nics
            ' فقط واجهات الشبكة التي تكون نشطة
            If nic.OperationalStatus = OperationalStatus.Up Then
                macAddr = nic.GetPhysicalAddress().ToString()
                Exit For ' الخروج من الحلقة بعد الحصول على عنوان MAC
            End If
        Next

        Return macAddr
    End Function
    '===================خاص برقم الهارد ===========
    Private Function GetHardDiskSerial_DiskDrive() As String
        Dim serialNumber As String = String.Empty
        Try
            Dim searcher As New ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive")

            For Each obj As ManagementObject In searcher.Get()
                serialNumber = obj("SerialNumber").ToString().Trim()
                Exit For ' استخدم أول رقم تسلسلي موجود
            Next
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

        Return serialNumber
    End Function
    Private Function GetHardDiskSerial_PhysicalMedia() As String
        Dim serialNumber As String = String.Empty
        Try
            Dim searcher As New ManagementObjectSearcher("SELECT SerialNumber FROM Win32_PhysicalMedia")

            For Each obj As ManagementObject In searcher.Get()
                serialNumber = obj("SerialNumber").ToString().Trim()
                Exit For ' استخدم أول رقم تسلسلي موجود
            Next
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

        Return serialNumber
    End Function
    Private Shared Function GetMac() As String
        Dim macAddress As String = String.Empty
        Try
            Try
                If macAddress = "" Then
                    Dim tDiscs As Integer = Init("aaaa", "9DE1-5EBA-F3AA")
                    Dim sBuffer As String = Space(1024)
                    Dim iReturn As Integer = GetPhysicInfo(0, 0, sBuffer) ' make room in the buffer         '0 = serial number        
                    macAddress = Strings.Left(sBuffer, iReturn)
                End If
                Return macAddress
                '================================================
            Catch ex As Exception
                Dim tDiscs As Integer = Init("aaaa", "9DE1-5EBA-F3AA")
                Dim sBuffer As String = Space(1024)
                Dim iReturn As Integer = GetPhysicInfo(0, 0, sBuffer) ' make room in the buffer         '0 = serial number        
                macAddress = Strings.Left(sBuffer, iReturn)
                Return macAddress
            End Try

        Catch ex As Exception
            Dim adapters As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()
            Dim adapter As NetworkInterface

            For Each adapter In adapters
                Select Case adapter.NetworkInterfaceType
                    'Exclude Tunnels, Loopbacks and PPP
                    Case NetworkInterfaceType.Tunnel, NetworkInterfaceType.Loopback, NetworkInterfaceType.Ppp
                    Case Else
                        If Not adapter.GetPhysicalAddress.ToString = String.Empty And Not adapter.GetPhysicalAddress.ToString = "00000000000000E0" Then
                            'If adapter.Name.Contains("Ethernet") Then

                            'End If
                            macAddress = adapter.GetPhysicalAddress.ToString
                            Exit For ' Got a mac so exit for
                        End If

                End Select
            Next adapter
            Return macAddress
        End Try
    End Function

    Sub getBlueNo()
        Try
            Dim str As String = ""
            If GetSetting("FAMILYCLINIC", "SETTING", "G_BlueNo").ToString = "" Then
                str = GetMacAddress2024()
                If str = "" Then
                    str = GetHardDiskSerial_DiskDrive()
                End If
                If str = "" Then
                    str = GetHardDiskSerial_PhysicalMedia()
                End If
                If str = "" Then
                    str = GetMac()
                End If
                ''***********************************************************************************
                Dim nn As Integer
                Dim tot As Long
                Dim cnn As Long = CLng(1.5)
                For nn = 1 To str.Length
                    cnn = cnn + Asc(Microsoft.VisualBasic.GetChar(str, nn))
                    tot = tot + CLng((cnn) * 5135 * 123 + 135)
                Next

                str = Trim(CStr(tot))

                '=======  
                SaveSetting("FAMILYCLINIC", "SETTING", "G_BlueNo", str)
                str = ""
                '==========================
            End If
            '8888888888888888888888888888888888888888888888888888888888888888888
            If GetSetting("FAMILYCLINIC", "SETTING", "G_BlueNo").ToString = "" Then

                XtraMessageBox.Show("اعد تستيب البرنامج ")
                End
                Exit Sub
            End If
            '-----------------------------------
            str = GetSetting("FAMILYCLINIC", "SETTING", "G_BlueNo").ToString
            cnn = 0
            cnn = CLng(str)
            '8888888888888888888888888888888888888888888888888888888888888888
            Dim n As Integer
            ascCnn = 0

            'For n = 1 To str.Length
            '    ascCnn = ascCnn + Asc(Microsoft.VisualBasic.GetChar(str, n))
            '    ascCnn = ascCnn * 9
            'Next

            For n = 1 To str.Length
                ascCnn = ascCnn + 5 + Asc(Microsoft.VisualBasic.GetChar(str, n))
                ascCnn = ascCnn * 7
            Next
            '22222222222222222222222222222222222222222222222222222222222
            Dim dd As Integer
            Dim ff As Integer = 0
            Dim Licdt As New DataTable
            ConClss.FillDataTable(Licdt, "SELECT * FROM LicenseTab")
            Dim dr As DataRow
            For Each dr In Licdt.Rows
                If CLng(dr("blueno")) = cnn Then
                    ff = 1
                    LicCode = CLng(dr("lic_code").ToString)
                    stayDays = CInt(dr("StayPeriod").ToString)
                    Dim sp As String = GetSetting("FAMILYCLINIC", "SETTING", "stayperiod").ToString
                    If sp = "0" Or sp = "" Then
                        SaveSetting("FAMILYCLINIC", "SETTING", "stayperiod", stayDays)
                    End If
                    Exit For
                End If
            Next

            If ff <> 1 Then
                ConClss.Execute_Txt(String.Format("INSERT INTO  LicenseTab (blueno,lic_code,StayPeriod,random1)VALUES('{0}',0,0,0)", cnn))
                ConClss.FillDataTable(Licdt, "SELECT * FROM LicenseTab")
            End If
            '====================
            Dim serr As Integer
            Dim dat As DateTime
            Dim stayRgst As String
            stayRgst = GetSetting("FAMILYCLINIC", "SETTING", "stayperiod").ToString
            If stayRgst = "" Then stayRgst = "0"
            If Val(stayRgst) <> 999 Then
                If LicCode = ascCnn And stayDays > 0 Then
                    Dim dr2 As DataRow

                    For Each dr2 In Licdt.Rows
                        serr = CInt(dr2("ser"))
                        If CLng(dr2("blueno")) = cnn Then
                            Licdate = CDate(dr2("datee"))
                            dd = CInt(DateDiff(DateInterval.Day, Licdate, Today.Date))

                            If dd > 0 Then
                                dr2("datee") = Today.Date
                                If CLng(stayRgst) - dd > 0 Then
                                    stayRgst = CLng(stayRgst) - dd
                                Else
                                    stayRgst = 0
                                End If
                            End If

                            If dd < 0 Then
                                dr2("datee") = Today.Date
                                stayRgst = CInt(stayRgst) - 1
                            End If
                            stayDays = CInt(stayRgst)
                            dat = CDate(dr2("datee"))
                            ConClss.Execute_Txt("UPDATE LicenseTab SET  datee='" & dat & "',stayperiod= '" & stayDays & "' WHERE ser='" & serr & "'")
                            SaveSetting("FAMILYCLINIC", "SETTING", "stayperiod", stayDays)
                        End If

                    Next
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

End Class
