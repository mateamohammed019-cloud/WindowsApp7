Public Class grid_items
    Private Sub grid_items_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        load_data()
    End Sub
    Public Sub load_data()
        Try
            FillGrid(GridControl1, "[get_items]")
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub
End Class