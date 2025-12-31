Public Class master
    Inherits DevExpress.XtraEditors.XtraForm

    Private Sub master_Load(sender As Object, e As EventArgs) Handles MyBase.Load



    End Sub



    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles brn_save.ItemClick
        save()
    End Sub
    Protected Overridable Sub save()

        MessageBox.Show("تم الحفظ بنجاح")
    End Sub
    Protected Overridable Sub update()
        MessageBox.Show("تم التعديل بنجاح")

    End Sub
    Protected Overridable Sub delete()
        MessageBox.Show("تم الحذف بنجاح")
    End Sub
    Protected Overridable Sub print()
        MessageBox.Show("تم الطباعة بنجاح")
    End Sub

    Private Sub btn_print_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btn_print.ItemClick
        print()
    End Sub



    Private Sub btn_edit_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btn_edit.ItemClick
        update()
    End Sub

    Private Sub btn_delete_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btn_delete.ItemClick
        delete()
    End Sub
End Class