Imports System.Data.SqlClient

Public Class itemsFRM
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles add_pic.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "اختر صورة"
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            dlg.Multiselect = False

            If dlg.ShowDialog() = DialogResult.OK Then
                pic.Image = Image.FromFile(dlg.FileName)
            End If
        End Using
        pic.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom

    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles add_item.ItemClick
        add_data()
    End Sub
    Public Sub add_data()
        Dim prm(4) As SqlParameter

        prm(0) = New SqlParameter("@name", name.Text)
        prm(1) = New SqlParameter("@barcode", barcode.Text)
        prm(2) = New SqlParameter("@pic",
            If(pic.Image IsNot Nothing,
               ImageToByteArray(pic.Image),
               DBNull.Value))
        prm(3) = New SqlParameter("@price_sale", Convert.ToDecimal(SpinEdit1.EditValue))
        prm(4) = New SqlParameter("@price_pur", Convert.ToDecimal(SpinEdit2.EditValue))

        ExecuteNonQuery("insert_in_itemTB", prm)
    End Sub

    Private Sub BarButtonItem1_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        grid_items.ShowDialog()
    End Sub
End Class