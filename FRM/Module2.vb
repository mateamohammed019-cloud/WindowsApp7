Imports System.IO
Imports System.Drawing
Imports System.Drawing.Imaging

Module ImageHelper

    Public Function ImageToByteArray(img As Image) As Byte()
        If img Is Nothing Then Return Nothing

        Using ms As New MemoryStream()
            img.Save(ms, ImageFormat.Png)
            Return ms.ToArray()
        End Using
    End Function

    Public Function ByteArrayToImage(bytes As Byte()) As Image
        If bytes Is Nothing OrElse bytes.Length = 0 Then Return Nothing

        Using ms As New MemoryStream(bytes)
            Return Image.FromStream(ms)
        End Using
    End Function

End Module
