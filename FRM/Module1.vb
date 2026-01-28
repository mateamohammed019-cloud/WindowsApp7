Imports System.Data.SqlClient
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid

Module Module1
    Private connectionString As String = "Data Source=DESKTOP-ECQ5FBN;Initial Catalog=test;Integrated Security=True;"
    Dim con As New SqlConnection(connectionString)
    Public Sub FillLookup(lookup As LookUpEdit, storedName As String,
                          Optional displayMember As String = "name",
                          Optional valueMember As String = "id")

        Try

            Dim cmd As New SqlCommand(storedName, con)
            cmd.CommandType = CommandType.StoredProcedure
                    Dim da As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    lookup.Properties.DataSource = dt
                    lookup.Properties.DisplayMember = displayMember
                    lookup.Properties.ValueMember = valueMember
                    lookup.Properties.PopulateColumns()

                    If dt.Columns.Contains(valueMember) Then
                        lookup.Properties.Columns(valueMember).Visible = False
                    End If

        Catch ex As Exception
            MessageBox.Show("Error filling lookup: " & ex.Message)
        End Try

    End Sub
    Public Sub FillGrid(grid As GridControl, storedName As String, ParamArray parameters() As SqlParameter)

        Try
            Dim cmd As New SqlCommand(storedName, con)
            cmd.CommandType = CommandType.StoredProcedure

            ' إضافة الباراميترات لو موجودة
            If parameters IsNot Nothing AndAlso parameters.Length > 0 Then
                cmd.Parameters.AddRange(parameters)
            End If

            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()

            da.Fill(dt)

            ' تعبئة الجريد كنترول
            grid.DataSource = dt

        Catch ex As Exception
            MsgBox("خطأ أثناء تعبئة الجدول:" & vbCrLf & ex.Message, MsgBoxStyle.Critical)
        End Try

    End Sub
    Public Sub ExecuteNonQuery(storedName As String, ParamArray parameters() As SqlParameter)
        Try
            Dim cmd As New SqlCommand(storedName, con)
            cmd.CommandType = CommandType.StoredProcedure
            ' إضافة الباراميترات لو موجودة
            If parameters IsNot Nothing AndAlso parameters.Length > 0 Then
                cmd.Parameters.AddRange(parameters)
            End If
            con.Open()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("خطأ أثناء تنفيذ الأمر:" & vbCrLf & ex.Message, MsgBoxStyle.Critical)
        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub
    Public Function Execute_query(StoredName As String, Optional prm() As SqlParameter = Nothing) As DataTable
        Dim dt As New DataTable()
        Try
            Dim cmd As New SqlCommand(StoredName, con)
            cmd.CommandType = CommandType.StoredProcedure
            If prm IsNot Nothing Then
                cmd.Parameters.AddRange(prm)
            End If
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)
        Catch ex As Exception
            MsgBox("خطا في تنفيذ الاستعلام: " & ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
        Return dt
    End Function
End Module
