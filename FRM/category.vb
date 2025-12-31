Imports System.Data.SqlClient

Public Class category
    Inherits master
    Private Sub category_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Protected Overrides Sub save()
        Dim prm(2) As SqlParameter
        prm(0) = New SqlParameter("@CATEGORY_NAME", SqlDbType.NVarChar, -1) With {.Value = CATEGORY_NAME.EditValue}

        prm(1) = New SqlParameter("@PICTURE", SqlDbType.VarBinary, -1) With {.Value = If(pic.Image IsNot Nothing, ImageToByteArray(pic.Image), DBNull.Value)}
        prm(2) = New SqlParameter("@DESCRIBE", SqlDbType.NVarChar, -1) With {.Value = DESCRIBE.EditValue}
        ExecuteNonQuery("[INSERT_IN_CATEGORY]", prm)

        MyBase.save()
    End Sub
    Protected Overrides Sub update()
        ' Add your update logic here
        MessageBox.Show("2تم تعديل الفئة بنجاح")
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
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
End Class