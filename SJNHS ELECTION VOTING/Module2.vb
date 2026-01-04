Imports System.Data.OleDb

Module Module2
    Public con As New OleDbConnection
    Public cmd As OleDbCommand
    Public dr As OleDbDataReader

    Public Sub OpenDB()
        con.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\source\repos\SJNHS ELECTION VOTING\SJNHS SCHOOL VOTING.accdb"
        con.Open()
        cmd = con.CreateCommand()
    End Sub

    Public Sub CloseDB()
        con.Close()
    End Sub

    ' For SELECT queries (returns data)
    Public Sub ExecSQL(s As String)
        cmd.CommandText = s
        dr = cmd.ExecuteReader()
    End Sub

    ' NEW: For INSERT, UPDATE, DELETE queries (returns number of rows affected)
    Public Function ExecuteNonQuerySQL(s As String) As Integer
        Try
            cmd.CommandText = s
            Return cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception("ExecuteNonQuery Error: " & ex.Message)
        End Try
    End Function

    ' NEW: For COUNT, MAX, etc. (returns single value)
    Public Function ExecuteScalarSQL(s As String) As Object
        Try
            cmd.CommandText = s
            Return cmd.ExecuteScalar()
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Sub CloseRS()
        If dr IsNot Nothing AndAlso Not dr.IsClosed Then
            dr.Close()
        End If
    End Sub

    Public Function CheckLogin(username As String, password As String) As Boolean
        Try
            OpenDB()

            Dim sql As String = "SELECT * FROM Security WHERE username = '" & username & "' AND password = '" & password & "'"
            cmd.CommandText = sql
            dr = cmd.ExecuteReader()

            If dr.Read() Then
                CloseRS()
                CloseDB()
                Return True
            Else
                CloseRS()
                CloseDB()
                Return False
            End If

        Catch ex As Exception
            CloseDB()
            Return False
        End Try
    End Function

End Module