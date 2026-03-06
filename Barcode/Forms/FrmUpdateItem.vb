Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Public Class FrmUpdateItem
    Dim barcode_generator As New MessagingToolkit.Barcode.BarcodeEncoder
    Public QR_Generator As New MessagingToolkit.QRCode.Codec.QRCodeEncoder
    Public arrImage() As Byte
    Public isBarcode As Boolean = True ' if true then Barcode, otherwise QR code
    Private Sub BtnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnUpdate.Click
        Try
            arrImage = Nothing
            If PicBarcode.BackgroundImage IsNot Nothing Then
                Using mstream As New System.IO.MemoryStream()
                    PicBarcode.BackgroundImage.Save(mstream, System.Drawing.Imaging.ImageFormat.Jpeg)
                    arrImage = mstream.ToArray()
                End Using
            End If
            Dim selectedCategory As String = cmbCategory.Text

            If Utilities.UpdateProduct(txtId.Text, txtProdID.Text, txtName.Text, txtQuantity.Text, selectedCategory, arrImage) And isBarcode Then
                Utilities.SaveBarcode(PicBarcode.BackgroundImage)
                Form1.Clear()
                Form1.viewdata()
                Me.Hide()
                FrmDashboard.LoadDashboardData()
                MsgBox("barcode")
            ElseIf Utilities.InsertUser(txtId.Text, txtProdID.Text, txtName.Text, selectedCategory, arrImage) And Not isBarcode Then
                Utilities.SaveBarcode(PicBarcode.BackgroundImage)
                Form1.Clear()
                FrmUser.viewdata()
                Me.Hide()
                FrmDashboard.LoadDashboardData()
                MsgBox("QR code")
            End If
        Catch ex As Exception
            MsgBox("Error updating product: " & ex.Message)
        End Try
    End Sub

    Private Sub GenerateBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GenerateBtn.Click
        If isBarcode Then
            ' Barcode
            barcode_generator.LabelFont = New Font("Arial", 9, FontStyle.Regular)
            barcode_generator.IncludeLabel = True
            barcode_generator.CustomLabel = txtProdID.Text
            PicBarcode.BackgroundImage = New Bitmap(barcode_generator.Encode(MessagingToolkit.Barcode.BarcodeFormat.Code128, txtProdID.Text))
        Else
            ' QR code
            If cmbCategory.SelectedItem Is Nothing OrElse txtProdID.Text.Trim() = "" OrElse txtName.Text.Trim() = "" Then
                PicBarcode.BackgroundImage = Nothing
            Else
                ' Correct order: username,password,role
                Dim qrContent As String = txtProdID.Text.Trim() & "," &
                                          txtName.Text.Trim() & "," &
                                          cmbCategory.SelectedItem.ToString().Trim()

                ' Generate QR code
                Dim qrBmp As Bitmap = QR_Generator.Encode(qrContent)

                ' Optional: add white border
                Dim borderSize As Integer = 10
                Dim borderedBmp As New Bitmap(qrBmp.Width + borderSize * 2, qrBmp.Height + borderSize * 2)
                Using g As Graphics = Graphics.FromImage(borderedBmp)
                    g.Clear(Color.White) ' white border
                    g.DrawImage(qrBmp, New Rectangle(borderSize, borderSize, qrBmp.Width, qrBmp.Height))
                End Using

                PicBarcode.BackgroundImage = borderedBmp
            End If
        End If
    End Sub



    Sub PopulateCategories()
        cmbCategory.Items.Clear()

        cmbCategory.Items.Add("Canned Goods")
        cmbCategory.Items.Add("Beverages")
        cmbCategory.Items.Add("Snacks & Chips")
        cmbCategory.Items.Add("Dairy & Eggs")
        cmbCategory.Items.Add("Bakery & Bread")
        cmbCategory.Items.Add("Pasta & Grains")
        cmbCategory.Items.Add("Condiments & Spices")
        cmbCategory.Items.Add("Cleaning Supplies")
        cmbCategory.Items.Add("Personal Hygiene")
        cmbCategory.Items.Add("Frozen Foods")
        cmbCategory.Items.Add("Fresh Produce")
        cmbCategory.Items.Add("Meat & Poultry")
        cmbCategory.Items.Add("Household Items")
        cmbCategory.Items.Add("Pet Supplies")
    End Sub


    ' Dictionary to store original values
    Private originalValues As New Dictionary(Of Control, Object)

    Private Sub FrmUpdateItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PopulateCategories()
        ' Code for rounded form corners
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New GraphicsPath()
        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
        Me.Region = New Region(path)


        ' Store original values of controls
        StoreOriginal(Me)
    End Sub

    Private Class ControlOriginal
        Public Property Text As String
        Public Property Checked As Boolean
        Public Property SelectedIndex As Integer
        Public Property Top As Integer
        Public Property Left As Integer
        Public Property Width As Integer
        Public Property Height As Integer
        Public Property Visible As Integer
    End Class

    Private Sub StoreOriginal(ByVal container As Control)
        For Each ctrl As Control In container.Controls
            Dim orig As New ControlOriginal With {
                .Visible = ctrl.Visible,
                .Top = ctrl.Top,
                .Left = ctrl.Left,
                .Width = ctrl.Width,
            .Height = ctrl.Height
            }

            ' Store control-specific properties
            If TypeOf ctrl Is TextBox Then
                orig.Text = CType(ctrl, TextBox).Text
            ElseIf TypeOf ctrl Is ComboBox Then
                orig.SelectedIndex = CType(ctrl, ComboBox).SelectedIndex
            ElseIf TypeOf ctrl Is CheckBox Then
                orig.Checked = CType(ctrl, CheckBox).Checked
            ElseIf TypeOf ctrl Is Label Then
                orig.Text = CType(ctrl, Label).Text
            End If

            originalValues(ctrl) = orig

            ' Recursive call for nested controls (Panels, GroupBoxes, etc.)
            If ctrl.HasChildren Then
                StoreOriginal(ctrl)
            End If
        Next
    End Sub

    Public Sub ResetToOriginal()
        For Each kvp In originalValues
            Dim ctrl As Control = kvp.Key
            Dim orig As ControlOriginal = kvp.Value

            ' Restore size and position
            ctrl.Visible = orig.Visible
            ctrl.Top = orig.Top
            ctrl.Left = orig.Left
            ctrl.Width = orig.Width
            ctrl.Height = orig.Height

            ' Restore control-specific properties
            If TypeOf ctrl Is TextBox Then
                CType(ctrl, TextBox).Text = orig.Text
            ElseIf TypeOf ctrl Is ComboBox Then
                CType(ctrl, ComboBox).SelectedIndex = orig.SelectedIndex
            ElseIf TypeOf ctrl Is CheckBox Then
                CType(ctrl, CheckBox).Checked = orig.Checked
            ElseIf TypeOf ctrl Is Label Then
                CType(ctrl, Label).Text = orig.Text
            End If
        Next
    End Sub

    Private Sub GunaButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton2.Click
        txtId.Text = ""
        txtName.Text = ""
        txtProdID.Text = ""
        txtQuantity.Text = ""
        Me.Hide()

    End Sub



    Private Sub FrmUpdateItem_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New Drawing2D.GraphicsPath()

        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
    End Sub

    Private Sub labelC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles labelC.Click

    End Sub
End Class