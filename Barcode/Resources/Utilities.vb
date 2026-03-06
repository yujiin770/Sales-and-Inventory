Imports System.Data.SqlClient
Imports System.Drawing
Imports System.IO

Module Utilities
    Public Session As DataRow
    Public Function Login(ByVal username As String, ByVal password As String, ByVal user_type As Integer)
        Dim query = "SELECT * FROM users WHERE username=@username AND password=@password"

        connection.AddParam("@username", username)
        connection.AddParam("@password", password)

        Dim result = connection.Query(query)

        If result Then
            Dim user = connection.Data.Tables(0).Rows(0)

            MsgBox("Successfully Login, Welcome " & user("username"), MsgBoxStyle.OkOnly Or MsgBoxStyle.Information, "Login Success")


            SESSION = user

            Return True
        End If
        MsgBox("Failed to Login")
        Return False
    End Function

    Public Function InsertProduct(ByVal productid As String, ByVal productname As String, ByVal quantity As String, ByVal category As String, ByVal dateadded As DateTime, ByVal barcode As Byte()) As Boolean
        Try

            Dim query = "INSERT INTO productinfo2 (productid, productname, quantity, category, barcode, dateadded, lastupdated) VALUES(@productid, @productname, @quantity, @category, @barcode, @dateadded, @lastupdated)"

            Connection.AddParam("@productid", productid)
            Connection.AddParam("@productname", productname)
            Connection.AddParam("@quantity", quantity)
            Connection.AddParam("@category", category)
            Connection.AddParam("@dateadded", dateadded)
            Connection.AddParam("@lastupdated", dateadded)
            Connection.Parameters.Add(New SqlParameter("@barcode", barcode))

            If Connection.Insert(query) Then
                MsgBox("Added Successfully", MsgBoxStyle.Information, "Success")
                Return True
            End If
        Catch ex As Exception
            MsgBox("Error adding product: " & ex.Message)
        End Try
        Return False
    End Function

    Public Function UpdateProduct(ByVal id As String, ByVal productid As String, ByVal productname As String, ByVal quantity As String, ByVal category As String, ByVal barcode As Byte()) As Boolean
        Try

            Dim query = "UPDATE productinfo2 SET productid=@productid, productname=@productname, quantity=@quantity, category=@category, barcode=@barcode, lastupdated=GETDATE() WHERE id=@id"

            Connection.AddParam("@id", id)
            Connection.AddParam("@productid", productid)
            Connection.AddParam("@productname", productname)
            Connection.AddParam("@quantity", quantity)
            Connection.AddParam("@category", category)
            Connection.Parameters.Add(New SqlParameter("@barcode", barcode))

            If Connection.Update(query) Then
                MsgBox("Updated Successfully", MsgBoxStyle.Information, "Success")
                Return True
            End If
        Catch ex As Exception
            MsgBox("Error updating product: " & ex.Message)
        End Try
        Return False
    End Function

    Public Function InsertUser(ByVal id As String, ByVal username As String, ByVal password As String, ByVal role As String, ByVal qr_code As Byte()) As Boolean
        Try
            MsgBox("test")
            Dim query = "INSERT INTO users (username, password, role, qr_code) VALUES(@username, @password, @role, @qr_code)"

            Connection.AddParam("@id", id)
            Connection.AddParam("@username", username)
            Connection.AddParam("@password", password)
            Connection.AddParam("@role", role)
            Connection.Parameters.Add(New SqlParameter("@qr_code", qr_code))

            If Connection.Insert(query) Then
                MsgBox("Updated Successfully", MsgBoxStyle.Information, "Success")
                Return True
            End If
        Catch ex As Exception
            MsgBox("Error updating product: " & ex.Message)
        End Try
        Return False
    End Function

    Public Function DeleteProduct(ByVal id As String) As Boolean
        Try
            Dim query = "DELETE FROM productinfo2 WHERE id=@id"
            Connection.AddParam("@id", id)

            If Connection.Delete(query) Then
                MsgBox("Deleted Successfully", MsgBoxStyle.Information, "Success")
                Return True
            End If
        Catch ex As Exception
            MsgBox("Error deleting product: " & ex.Message)
        End Try
        Return False
    End Function
    Public Function DecreaseQuantityByAmount(ByVal id As String, ByVal amountToDecrease As Integer) As Boolean
        Try
            Dim query = "UPDATE productinfo2 SET quantity = quantity - @amount, lastupdated = GETDATE() WHERE id = @id AND quantity >= @amount"

            Connection.AddParam("@id", id)
            Connection.AddParam("@amount", amountToDecrease)

            If Connection.Update(query) Then
                Return True
            End If
        Catch ex As Exception
            MsgBox("Error updating quantity in database: " & ex.Message)
        End Try
        Return False
    End Function

    Public Sub SaveBarcode(ByVal barcodeImg As Image)
        If barcodeImg Is Nothing Then Return

        Using saveDialog As New SaveFileDialog()
            saveDialog.Filter = "BMP (*.bmp)|*.bmp|JPEG (*.jpeg)|*.jpeg|PNG (*.png)|*.png"
            If saveDialog.ShowDialog() = DialogResult.OK Then
                barcodeImg.Save(saveDialog.FileName)
            End If
        End Using
    End Sub

End Module