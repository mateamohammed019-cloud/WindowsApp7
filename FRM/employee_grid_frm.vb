Imports DevExpress.XtraGrid.Views.Grid

Public Class employee_grid_frm
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
    End Sub

    Private Sub employee_grid_frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        load_data()
    End Sub
    Public Sub load_data()
        Try
            FillGrid(GridControl1, "get_employees")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridView1_PrintInitialize(
    sender As Object,
    e As DevExpress.XtraGrid.Views.Base.PrintInitializeEventArgs
)

        Dim ps = TryCast(e.PrintingSystem, DevExpress.XtraPrinting.PrintingSystemBase)

        If ps IsNot Nothing AndAlso ps.Document IsNot Nothing Then
            ps.Document.RightToLeftLayout = True
        End If

    End Sub
End Class