Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Public Class Form1

    Dim barcode_generator As New MessagingToolkit.Barcode.BarcodeEncoder
    Dim arrImage() As Byte



    Sub viewdata()
        Dim sql As String = "SELECT * FROM productinfo2"

        Using con1 As New SqlConnection(connString)
            Dim Adapter As New SqlDataAdapter(sql, con1)
            Dim data As New DataTable("productinfo2")
            Adapter.Fill(data)
            dgvInfo.DataSource = data

            ' === DEBUG: Show data in a MessageBox ===
            Dim debugText As New System.Text.StringBuilder()

            For Each row As DataRow In data.Rows
                For Each col As DataColumn In data.Columns
                    debugText.Append(col.ColumnName & ": " & row(col).ToString() & " | ")
                Next
                debugText.AppendLine()
            Next

            'MessageBox.Show(debugText.ToString(), "Debug Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Using
    End Sub


    Private Sub Form1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Click
        viewdata()

        txtSearch.Text = Nothing
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ApplyGridTheme()
        FrmUpdateItem.Show()
        FrmUpdateItem.Hide()

        viewdata()
        PopulateCategories()
        PopulateCategories2()
        SetupDataGridViewButtons()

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

    Sub PopulateCategories()
        cmbCategory.Items.Clear()


        ' -- Categories for a Mini-Grocery --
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

    Sub PopulateCategories2()
        CmboFilterCategories.Items.Clear()

        ' *** Add the "ALL" option as the first item ***
        CmboFilterCategories.Items.Add("ALL")

        ' -- Categories for a Mini-Grocery --
        CmboFilterCategories.Items.Add("Canned Goods")
        CmboFilterCategories.Items.Add("Beverages")
        CmboFilterCategories.Items.Add("Snacks & Chips")
        CmboFilterCategories.Items.Add("Dairy & Eggs")
        CmboFilterCategories.Items.Add("Bakery & Bread")
        CmboFilterCategories.Items.Add("Pasta & Grains")
        CmboFilterCategories.Items.Add("Condiments & Spices")
        CmboFilterCategories.Items.Add("Cleaning Supplies")
        CmboFilterCategories.Items.Add("Personal Hygiene")
        CmboFilterCategories.Items.Add("Frozen Foods")
        CmboFilterCategories.Items.Add("Fresh Produce")
        CmboFilterCategories.Items.Add("Meat & Poultry")
        CmboFilterCategories.Items.Add("Household Items")
        CmboFilterCategories.Items.Add("Pet Supplies")
    End Sub


    Sub clickondgvFrmUpdate()
        If dgvInfo.CurrentRow Is Nothing Then Return

        Dim i As Integer = dgvInfo.CurrentRow.Index

        ' Accessing columns by name is safer than by index
        FrmUpdateItem.txtId.Text = Convert.ToString(dgvInfo.Item("id", i).Value)
        FrmUpdateItem.txtProdID.Text = Convert.ToString(dgvInfo.Item("productid", i).Value)
        FrmUpdateItem.txtName.Text = Convert.ToString(dgvInfo.Item("productname", i).Value)
        FrmUpdateItem.txtQuantity.Text = Convert.ToString(dgvInfo.Item("quantity", i).Value)
        arrImage = TryCast(dgvInfo.Item("barcode", i).Value, Byte())
        FrmUpdateItem.lblLastUpdated.Text = Convert.ToString(dgvInfo.Item("lastupdated", i).Value)
        FrmUpdateItem.cmbCategory.Text = Convert.ToString(dgvInfo.Item("category", i).Value)

        If arrImage IsNot Nothing AndAlso arrImage.Length > 0 Then
            Using mstream As New System.IO.MemoryStream(arrImage)
                FrmUpdateItem.PicBarcode.BackgroundImage = Image.FromStream(mstream)
            End Using
        Else
            FrmUpdateItem.PicBarcode.BackgroundImage = Nothing
        End If
    End Sub
   
  
    Sub Clear()
        txtID.Clear()
        txtProdID.Clear()
        txtName.Clear()
        txtQuantity.Clear()

        cmbCategory.SelectedIndex = -1
        cmbCategory.Text = ""

        lblDateAdded.Text = ""
        lblLastUpdated.Text = ""

        picBarcode.Image = Nothing
        picBarcode.BackgroundImage = Nothing
        picBarcode.BackColor = Color.Empty
        picBarcode.Invalidate()
    End Sub


    Private Sub dgvInfo_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

        clickondgvFrmUpdate()
    End Sub
    Private Sub dgvInfo_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        ' Make sure the click is on a real row and not the header.
        If e.RowIndex < 0 Then Return

        ' --- Handle "View Barcode" button click ---
        If dgvInfo.Columns(e.ColumnIndex).Name = "ViewBarcodeBtn" Then
            ' Get the barcode data (byte array) from the clicked row.
            Dim barcodeBytes = TryCast(dgvInfo.Rows(e.RowIndex).Cells("barcode").Value, Byte())

            ' *** NEW: Get the text data from the clicked row's cells. ***
            ' These cells are accessible even if the columns are hidden.
            Dim prodID As String = dgvInfo.Rows(e.RowIndex).Cells("productid").Value.ToString()
            Dim prodName As String = dgvInfo.Rows(e.RowIndex).Cells("productname").Value.ToString()
            Dim currentQty As String = "Current Stock: " & dgvInfo.Rows(e.RowIndex).Cells("quantity").Value.ToString()

            If barcodeBytes IsNot Nothing AndAlso barcodeBytes.Length > 0 Then
                ' Convert the byte array to an Image
                Using ms As New System.IO.MemoryStream(barcodeBytes)
                    Dim barcodeImage As Image = Image.FromStream(ms)

                    ' *** MODIFIED: Create the viewer form, passing the image AND the new text data. ***
                    Using barcodeForm As New FrmViewBarcode(barcodeImage, prodID, prodName, currentQty)
                        barcodeForm.ShowDialog()
                    End Using
                End Using
            Else
                ' Even if there's no barcode, we can still show the details.
                ' Create the form by passing 'Nothing' for the image.
                Using barcodeForm As New FrmViewBarcode(Nothing, prodID, prodName, currentQty)
                    barcodeForm.ShowDialog()
                End Using
            End If
        End If

        ' --- Handle "Sell" button click ---
        If dgvInfo.Columns(e.ColumnIndex).Name = "SellBtn" Then
            ' (This part of the code remains unchanged)
            Dim productID As String = dgvInfo.Rows(e.RowIndex).Cells("id").Value.ToString()
            Dim currentQuantity As Integer = CInt(dgvInfo.Rows(e.RowIndex).Cells("quantity").Value)
            If currentQuantity > 0 Then
                PerformSale(productID, currentQuantity)
            Else
                MsgBox("This product is already out of stock.", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Private Sub AddBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBtn.Click
        Try
            arrImage = Nothing
            If PicBarcode.BackgroundImage IsNot Nothing Then
                Using mstream As New System.IO.MemoryStream()
                    PicBarcode.BackgroundImage.Save(mstream, System.Drawing.Imaging.ImageFormat.Jpeg)
                    arrImage = mstream.ToArray()
                End Using
            End If

            Dim currentDateTime As DateTime = DateTime.Now
            Dim selectedCategory As String = cmbCategory.Text

            ' Step 1: Insert the product into the database. This is already working.
            If Utilities.InsertProduct(txtProdID.Text, txtName.Text, txtQuantity.Text, selectedCategory, currentDateTime, arrImage) Then
                Utilities.SaveBarcode(PicBarcode.BackgroundImage)
                Guna2Panel2.Visible = False
                enabledtrue()

                ' --- THIS IS THE FIX ---
                ' Find the currently OPEN instance of FrmDashboard and tell IT to refresh.
                ' The old line "FrmDashboard.LoadDashboardData()" was talking to an invisible form.
                For Each frm As Form In Application.OpenForms
                    If TypeOf frm Is FrmDashboard Then
                        DirectCast(frm, FrmDashboard).LoadDashboardData()
                        Exit For ' Stop looking once we've found and updated the form.
                    End If
                Next
                ' --- END OF FIX ---

                viewdata() ' This correctly refreshes the grid on your main form (Form1).
                Clear()
            End If
        Catch ex As Exception
            MsgBox("Error adding product: " & ex.Message)
        End Try
    End Sub

    Private Sub BtmUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtmUpdate.Click
        PopulateCategories()
        FrmUpdateItem.BtnUpdate.Text = "Update"
        FrmUpdateItem.ResetToOriginal()
        FrmUpdateItem.Show()
        clickondgvFrmUpdate()

    End Sub
    Private Sub DeleteBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteBtn.Click
        ' --- 1. VALIDATION: Check if a row is selected in the DataGridView ---
        If dgvInfo.CurrentRow Is Nothing Then
            MsgBox("Please select a product from the list to delete.", MsgBoxStyle.Exclamation, "No Product Selected")
            Return ' Exit the subroutine because nothing is selected
        End If

        ' --- 2. PREPARATION: Get the ID and Name for the confirmation message ---
        ' Get the data directly from the selected row's cells.
        Dim productIDToDelete As String = dgvInfo.CurrentRow.Cells("id").Value.ToString()
        Dim productName As String = dgvInfo.CurrentRow.Cells("productname").Value.ToString()

        ' --- 3. VALIDATION: Ask the user for confirmation ---
        Dim confirmationMessage As String = "Are you sure you want to permanently delete this product?" & vbCrLf & vbCrLf & "Product: " & productName
        Dim result As DialogResult = MessageBox.Show(confirmationMessage, "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        ' --- 4. EXECUTION: Process the deletion ONLY if the user clicked "Yes" ---
        If result = DialogResult.Yes Then
            Try
                If Utilities.DeleteProduct(productIDToDelete) Then
                    ' The message box is now inside the Utilities.DeleteProduct function,
                    ' so we don't need another one here.

                    ' Refresh the grid to show the updated data list.
                    ' Using ApplyAndRunFilters() is better than viewdata() because it respects
                    ' any active search or category filters.
                    ApplyAndRunFilters()

                Else
                    MsgBox("The product could not be deleted.", MsgBoxStyle.Question, "Deletion Failed")
                End If
            Catch ex As Exception
                MsgBox("An error occurred during deletion: " & ex.Message, MsgBoxStyle.Question, "Error")
            End Try
        End If
        ' If the user clicks "No", the code simply ends, and nothing happens.
    End Sub

 


    Private Sub GenerateBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GenerateBtn.Click
        barcode_generator.LabelFont = New Font("Arial", 9, FontStyle.Regular)
        barcode_generator.IncludeLabel = True
        barcode_generator.CustomLabel = txtProdID.Text
        PicBarcode.BackgroundImage = New Bitmap(barcode_generator.Encode(MessagingToolkit.Barcode.BarcodeFormat.Code128, txtProdID.Text))
    End Sub
    Private Sub GunaButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton1.Click
        Clear()

    End Sub

  

    Private Sub Form1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New Drawing2D.GraphicsPath()

        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
    End Sub

    Private Sub GunaButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton2.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to Logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            LoginForm.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub txtProdID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtProdID.TextChanged

    End Sub


    
    Private Sub btnSellMultiple_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSellMultiple.Click
     ' --- 1. Initial Validation ---

        ' Check if a product is selected.
        If String.IsNullOrWhiteSpace(txtId.Text) Then
            MsgBox("Please select a product from the list first.", MsgBoxStyle.Exclamation, "No Product Selected")
            Return
        End If

        Dim currentQuantity As Integer
        If Not Integer.TryParse(txtQuantity.Text, currentQuantity) OrElse currentQuantity <= 0 Then
            MsgBox("The selected product is already out of stock.", MsgBoxStyle.Information, "Out of Stock")
            Return
        End If

        ' --- 2. Get Quantity from User ---

        Dim userInput As String = InputBox("Enter the quantity you want to sell/remove:", "Sell Quantity", "1")

        ' Check if the user clicked "Cancel" or left it empty.
        If String.IsNullOrWhiteSpace(userInput) Then
            Return ' Do nothing.
        End If

        ' --- 3. Validate User's Input ---

        Dim quantityToSell As Integer
        ' Check if the input is a valid positive number.
        If Not Integer.TryParse(userInput, quantityToSell) OrElse quantityToSell <= 0 Then
            MsgBox("Invalid input. Please enter a valid quantity greater than zero.", MsgBoxStyle.Exclamation, "Invalid Quantity")
            Return
        End If

        ' Most important check: Does the user want to sell more than is in stock?
        If quantityToSell > currentQuantity Then
            ' *** THIS IS THE CORRECTED LINE FOR OLDER VISUAL STUDIO VERSIONS ***
            MsgBox("Cannot sell " & quantityToSell & " items. Only " & currentQuantity & " are in stock.", MsgBoxStyle.Exclamation, "Not Enough Stock")
            Return
        End If

        ' --- 4. Call the Database and Update UI ---

        ' If all checks pass, call the flexible function.
        If Utilities.DecreaseQuantityByAmount(txtId.Text, quantityToSell) Then

            ' Success! Update the UI immediately for a responsive feel.
            Dim newQuantity As Integer = currentQuantity - quantityToSell
            txtQuantity.Text = newQuantity.ToString()
            FrmDashboard.LoadDashboardData()
            ' Refresh the main grid to reflect the change.
            viewdata()
        Else
            ' This can happen if another user sold the item in the meantime.
            MsgBox("Failed to sell the item. The stock may have changed. Please refresh and try again.", MsgBoxStyle.Exclamation, "Update Failed")
        End If
    End Sub
    Sub ApplyAndRunFilters()
        Dim searchText As String = txtSearch.Text.Trim()
        Dim categoryFilter As String = ""

        If CmboFilterCategories.SelectedIndex > -1 Then
            categoryFilter = CmboFilterCategories.SelectedItem.ToString()
        End If

        If categoryFilter = "ALL" Then
            categoryFilter = ""
        End If

        Dim sql As String = "SELECT id, productid, productname, quantity, category, barcode, dateadded, lastupdated FROM productinfo2"
        Dim conditions As New List(Of String)()

        Using con1 As New SqlConnection(connString)
            Using cmd As New SqlCommand()
                cmd.Connection = con1

                ' Search filter
                If Not String.IsNullOrWhiteSpace(searchText) Then
                    conditions.Add("(productname LIKE @searchName OR productid LIKE @searchID)")
                    cmd.Parameters.AddWithValue("@searchName", "%" & searchText & "%")
                    cmd.Parameters.AddWithValue("@searchID", searchText & "%")
                End If

                ' Category filter
                If Not String.IsNullOrWhiteSpace(categoryFilter) Then
                    conditions.Add("category = @category")
                    cmd.Parameters.AddWithValue("@category", categoryFilter)
                End If

                ' Final WHERE clause
                If conditions.Count > 0 Then
                    sql &= " WHERE " & String.Join(" AND ", conditions)
                End If

                cmd.CommandText = sql

                ' Create the DataTable to hold the results
                Dim data As New DataTable("productinfo2")

                Using Adapter As New SqlDataAdapter(cmd)
                    ' Fill the DataTable with data from the database
                    Adapter.Fill(data)
                End Using

                ' --- *** NEW VALIDATION LOGIC STARTS HERE *** ---

                ' Set the data source for the grid
                dgvInfo.DataSource = data

                ' After filling the grid, check if the DataTable is empty.
                If data.Rows.Count = 0 AndAlso (Not String.IsNullOrWhiteSpace(searchText) OrElse (CmboFilterCategories.SelectedIndex > 0 And CmboFilterCategories.Text <> "ALL")) Then
                    ' Show the message only if an active filter resulted in zero records.
                    ' We check for search text OR a selected category that is not "ALL".
                    MsgBox("Record not found.", MsgBoxStyle.Information, "No Results")
                    txtSearch.Clear()

                End If

            End Using
        End Using
    End Sub
    Private Sub PerformSale(ByVal productID As String, ByVal currentQuantity As Integer)
        ' This function can be called from anywhere.

        ' --- 1. Get Quantity from User ---
        Dim userInput As String = InputBox("Enter the quantity you want to sell/remove:", "Sell Quantity", "1")
        If String.IsNullOrWhiteSpace(userInput) Then Return

        ' --- 2. Validate User's Input ---
        Dim quantityToSell As Integer
        If Not Integer.TryParse(userInput, quantityToSell) OrElse quantityToSell <= 0 Then
            MsgBox("Invalid input. Please enter a valid quantity greater than zero.", MsgBoxStyle.Exclamation, "Invalid Quantity")
            Return
        End If

        If quantityToSell > currentQuantity Then
            MsgBox("Cannot sell " & quantityToSell & " items. Only " & currentQuantity & " are in stock.", MsgBoxStyle.Exclamation, "Not Enough Stock")
            Return
        End If

        ' --- 3. Call the Database and Update UI ---
        If Utilities.DecreaseQuantityByAmount(productID, quantityToSell) Then
            MsgBox("Sale successful.", MsgBoxStyle.Information)
            ApplyAndRunFilters() ' Refresh the grid with current filters
        Else
            MsgBox("Failed to sell the item. The stock may have changed. Please refresh and try again.", MsgBoxStyle.Exclamation, "Update Failed")
        End If
    End Sub
    Private Sub SetupDataGridViewButtons()
        ' --- Column for "View Barcode" ---
        Dim viewBarcodeColumn As New DataGridViewButtonColumn()
        viewBarcodeColumn.Name = "ViewBarcodeBtn"
        viewBarcodeColumn.HeaderText = "Barcode"
        viewBarcodeColumn.Text = "View"
        viewBarcodeColumn.UseColumnTextForButtonValue = True

        ' Style the "View" button
        viewBarcodeColumn.DefaultCellStyle.ForeColor = Color.White
        viewBarcodeColumn.DefaultCellStyle.BackColor = Color.FromArgb(25, 135, 84) ' A nice "success" green
        viewBarcodeColumn.FlatStyle = FlatStyle.Flat
        viewBarcodeColumn.DefaultCellStyle.SelectionBackColor = Color.FromArgb(25, 135, 84)

        ' --- Column for "Sell / Remove" ---
        Dim sellColumn As New DataGridViewButtonColumn()
        sellColumn.Name = "SellBtn"
        sellColumn.HeaderText = "Action"
        sellColumn.Text = "Remove Qty"
        sellColumn.UseColumnTextForButtonValue = True

        ' Style the "Sell" button
        sellColumn.DefaultCellStyle.ForeColor = Color.White
        sellColumn.DefaultCellStyle.BackColor = Color.FromArgb(220, 53, 69) ' A nice "danger" red
        sellColumn.FlatStyle = FlatStyle.Flat
        sellColumn.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 53, 69)

        ' --- Add columns to the grid ---
        ' Check if columns already exist to prevent adding them multiple times
        If Not dgvInfo.Columns.Contains("ViewBarcodeBtn") Then
            dgvInfo.Columns.Add(viewBarcodeColumn)
        End If

        If Not dgvInfo.Columns.Contains("SellBtn") Then
            dgvInfo.Columns.Add(sellColumn)
        End If
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        ApplyAndRunFilters()
    End Sub

    Private Sub dgvInfo_DataBindingComplete(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs)
        ' Check if the columns exist before trying to hide them, to prevent errors.
        If dgvInfo.Columns.Contains("id") Then
            dgvInfo.Columns("id").Visible = False
        End If


        If dgvInfo.Columns.Contains("barcode") Then
            dgvInfo.Columns("barcode").Visible = False
        End If
    End Sub

    Sub EnabledFalse()
        txtSearch.Enabled = False


        btnSellMultiple.Enabled = False
        DeleteBtn.Enabled = False
        dgvInfo.Enabled = False
        BtmUpdate.Enabled = False
        GunaButton3.Enabled = False
        CmboFilterCategories.Enabled = False
    End Sub

    Sub enabledtrue()
        txtSearch.Enabled = True

        GunaButton3.Enabled = True
        btnSellMultiple.Enabled = True
        DeleteBtn.Enabled = True
        dgvInfo.Enabled = True
        BtmUpdate.Enabled = True
        CmboFilterCategories.Enabled = True
    End Sub

    Private Sub GunaButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        barcode_generator.LabelFont = New Font("Arial", 9, FontStyle.Regular)
        barcode_generator.IncludeLabel = True
        barcode_generator.CustomLabel = txtProdID.Text
        PicBarcode.BackgroundImage = New Bitmap(barcode_generator.Encode(MessagingToolkit.Barcode.BarcodeFormat.Code128, txtProdID.Text))
    End Sub

    Private Sub CmboFilterCategories_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmboFilterCategories.SelectedIndexChanged
        ApplyAndRunFilters()
    End Sub

    Private Sub GunaButton3_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton3.Click
        Guna2Panel2.Visible = True
        EnabledFalse()
        cmbCategory.Enabled = True
    End Sub

    Private Sub GunaButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton4.Click
        Guna2Panel2.Visible = False
        enabledtrue()
        txtId.Text = ""
        txtName.Text = ""
        txtProdID.Text = ""
        txtQuantity.Text = ""
    End Sub

    Private Sub Guna2Panel2_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Guna2Panel2.Paint

    End Sub

    Private Sub GunaButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        FrmDashboard.LoadDashboardData()
        FrmDashboard.Show()
        Me.Hide()

    End Sub

    Private Sub dgvInfo_BindingContextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvInfo.BindingContextChanged

    End Sub

    Private Sub dgvInfo_CellContentClick_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvInfo.CellContentClick
        ' Make sure the click is on a real row and not the header.
        If e.RowIndex < 0 Then Return

        ' --- Handle "View Barcode" button click ---
        If dgvInfo.Columns(e.ColumnIndex).Name = "ViewBarcodeBtn" Then
            ' Get the barcode data (byte array) from the clicked row.
            Dim barcodeBytes = TryCast(dgvInfo.Rows(e.RowIndex).Cells("barcode").Value, Byte())

            ' Get the text data from the clicked row's cells.
            ' These cells are accessible even if the columns are hidden.
            Dim prodID As String = dgvInfo.Rows(e.RowIndex).Cells("productid").Value.ToString()
            Dim prodName As String = dgvInfo.Rows(e.RowIndex).Cells("productname").Value.ToString()
            Dim currentQty As String = "Current Stock: " & dgvInfo.Rows(e.RowIndex).Cells("quantity").Value.ToString()

            If barcodeBytes IsNot Nothing AndAlso barcodeBytes.Length > 0 Then
                ' Convert the byte array to an Image
                Using ms As New System.IO.MemoryStream(barcodeBytes)
                    Dim barcodeImage As Image = Image.FromStream(ms)

                    ' Create the viewer form, passing the image AND the new text data.
                    Using barcodeForm As New FrmViewBarcode(barcodeImage, prodID, prodName, currentQty)
                        barcodeForm.ShowDialog()
                    End Using
                End Using
            Else
                ' Even if there's no barcode, we can still show the details.
                ' Create the form by passing 'Nothing' for the image.
                Using barcodeForm As New FrmViewBarcode(Nothing, prodID, prodName, currentQty)
                    barcodeForm.ShowDialog()
                End Using
            End If
        End If

        ' --- Handle "Sell" button click ---
        If dgvInfo.Columns(e.ColumnIndex).Name = "SellBtn" Then
            ' Get the data directly from the row that was clicked
            Dim productID As String = dgvInfo.Rows(e.RowIndex).Cells("id").Value.ToString()
            Dim currentQuantity As Integer = CInt(dgvInfo.Rows(e.RowIndex).Cells("quantity").Value)

            If currentQuantity > 0 Then
                PerformSale(productID, currentQuantity)
            Else
                MsgBox("This product is already out of stock.", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Sub ApplyGridTheme()
        ' --- GENERAL GRID STYLE ---
        dgvInfo.BorderStyle = BorderStyle.FixedSingle
        dgvInfo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvInfo.RowHeadersVisible = False
        dgvInfo.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvInfo.DefaultCellStyle.SelectionForeColor = Color.White
        dgvInfo.BackgroundColor = Color.White

        ' --- COLUMN HEADER STYLE ---
        dgvInfo.EnableHeadersVisualStyles = False ' Required to apply custom styles
        dgvInfo.ColumnHeadersHeight = 40
        dgvInfo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvInfo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 54) ' Dark Blue/Gray
        dgvInfo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvInfo.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        dgvInfo.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

        ' --- ROW STYLE ---
        dgvInfo.RowTemplate.Height = 35
        dgvInfo.DefaultCellStyle.Font = New Font("Segoe UI", 10.5F)
        dgvInfo.DefaultCellStyle.BackColor = Color.White
        dgvInfo.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64)
        dgvInfo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255) ' A standard "primary" blue

        ' --- ALTERNATING ROW STYLE ---
        ' This makes the grid much easier to read
        dgvInfo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249)
        dgvInfo.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64)
        dgvInfo.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255)
        dgvInfo.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White
    End Sub

  
    Private Sub dgvInfo_DataBindingComplete1(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvInfo.DataBindingComplete
        ' This code runs every time the grid's data source is updated.

        ' Check if the "id" column exists before trying to hide it, to prevent errors.
        If dgvInfo.Columns.Contains("id") Then
            dgvInfo.Columns("id").Visible = False
        End If

        If dgvInfo.Columns.Contains("lastupdated") Then
            dgvInfo.Columns("lastupdated").Visible = False
        End If

        ' Check if the "barcode" column exists before trying to hide it.
        If dgvInfo.Columns.Contains("barcode") Then
            dgvInfo.Columns("barcode").Visible = False
        End If
    End Sub

    Private Sub Form1_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.VisibleChanged
        FrmUpdateItem.isBarcode = True
    End Sub

    Private Sub GunaButton7_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton7.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to Logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            LoginForm.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub GunaButton6_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton6.Click
        FrmSales.SalesPanel()
        Me.Hide()
        FrmSales.Show()
    End Sub

    Private Sub GunaButton8_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton8.Click
        FrmUser.Actlog()
        Me.Hide()
        FrmUser.Show()
    End Sub

    Private Sub GunaButton5_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton5.Click
        Me.Hide()
        FrmReports.Show()
    End Sub

    Private Sub GunaButton10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton10.Click
        Me.Hide()
        FrmDashboard.LoadDashboardData()
        FrmDashboard.Show()
    End Sub

    Private Sub GunaButton9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton9.Click
        FrmSales.AddSalePanel.Visible = False
        FrmSales.Label6.Text = "Sales"
        FrmSales.AddSalesBack.Visible = False
        FrmSales.BtnAddSale.Visible = True
    End Sub
End Class
