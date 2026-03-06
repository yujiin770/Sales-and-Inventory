Imports System.Drawing.Drawing2D
Public Class FrmViewBarcode
    ' This special constructor runs when we create the form.
    ' It REQUIRES a barcode image to be passed in.
    Public Sub New(ByVal barcodeImage As Image, ByVal productID As String, ByVal productName As String, ByVal quantity As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' --- Populate the controls with the data that was passed in ---

        ' Set the barcode image
        PicBarcodeDisplay.Image = barcodeImage

        ' Set the text for our new labels (make sure your labels are named this in the designer)
        lblProductId.Text = productID
        lblProductName.Text = productName
        lblQuantity.Text = quantity

    End Sub

    Private Sub FrmViewBarcode_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
    End Sub

    Private Sub GunaButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton2.Click
        Me.Hide()
        Form1.enabledtrue()
    End Sub

    Private Sub FrmViewBarcode_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New Drawing2D.GraphicsPath()

        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
    End Sub
End Class