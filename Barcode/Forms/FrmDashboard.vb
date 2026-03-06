Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms.DataVisualization.Charting
Public Class FrmDashboard

    Private Sub FrmDashboard_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' lblWelcome.Text = "Welcome " + Utilities.Session("username") + "!"
        LoadDashboardData()
        ' Code for rounded form corners
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New GraphicsPath()
        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        
        DatagridDesign()


        path.CloseAllFigures()
        Me.Region = New Region(path)

        Timer1.Interval = 1000 ' 1 second
        Timer1.Start()
    End Sub

    Sub DatagridDesign()
        ' --- LOW STOCK GRID STYLING ---
        dgvLowStock.BorderStyle = BorderStyle.FixedSingle
        dgvLowStock.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvLowStock.RowHeadersVisible = False
        dgvLowStock.BackgroundColor = Color.White
        dgvLowStock.RowTemplate.Height = 32

        ' Header Style
        dgvLowStock.EnableHeadersVisualStyles = False ' MUST be false to use custom styles
        dgvLowStock.ColumnHeadersHeight = 35
        dgvLowStock.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 53, 69) ' A nice bootstrap "danger" red
        dgvLowStock.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvLowStock.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        dgvLowStock.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None

        ' --- RECENT PRODUCTS GRID STYLING ---
        dgvRecentProducts.BorderStyle = BorderStyle.FixedSingle
        dgvRecentProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvRecentProducts.RowHeadersVisible = False
        dgvRecentProducts.BackgroundColor = Color.White
        dgvRecentProducts.RowTemplate.Height = 32

        ' Header Style
        dgvRecentProducts.EnableHeadersVisualStyles = False ' MUST be false to use custom styles
        dgvRecentProducts.ColumnHeadersHeight = 35
        dgvRecentProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 123, 255) ' A standard "primary" blue
        dgvRecentProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvRecentProducts.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        dgvRecentProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None

        ' *** FIX: Explicitly define the default cell styles for Recent Products grid ***
        dgvRecentProducts.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        dgvRecentProducts.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64) ' A visible dark gray for the font
        dgvRecentProducts.DefaultCellStyle.BackColor = Color.White                 ' A standard white background
        dgvRecentProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 229, 255) ' A light blue for selection
        dgvRecentProducts.DefaultCellStyle.SelectionForeColor = Color.Black        ' Ensure font is visible when selected

        ' Optional: Add alternating row colors for even better readability
        dgvRecentProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242)
    End Sub

    Private Sub FrmDashboard_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New Drawing2D.GraphicsPath()

        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
    End Sub
    Sub LoadDashboardData()

        Using con As New SqlConnection(connString)
            Try
                con.Open()

                lblTotalSales.Text = GetSingleValue("SELECT ISNULL(SUM(TotalAmount),0) FROM Sales").ToString() + " PHP"
                lblTotalStock.Text = GetSingleValue("SELECT ISNULL(SUM(quantity),0) FROM productinfo2").ToString()
                lblTotalProducts.Text = GetSingleValue("SELECT COUNT(*) FROM productinfo2").ToString()

                ' Populate Low Stock Items
                PopulateLowStockItems(con)

                ' Populate Recently Added Products
                PopulateRecentProducts(con)

            Catch ex As Exception
                MessageBox.Show("Error loading dashboard data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    

    Private Sub PopulateLowStockItems(ByVal con As SqlConnection)
        ' Assuming "low stock" is a quantity of 10 or less
        Dim lowStockThreshold As Integer = 10
        Dim sql As String = "SELECT productname, quantity, category FROM productinfo2 WHERE quantity <= @threshold ORDER BY quantity ASC"
        Dim dt As New DataTable()

        Using cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@threshold", lowStockThreshold)
            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using
        End Using

        dgvLowStock.DataSource = dt
    End Sub

    Private Sub PopulateRecentProducts(ByVal con As SqlConnection)
        ' Get the top 5 most recently added products
        Dim sql As String = "SELECT TOP 5 productname, category, dateadded FROM productinfo2 ORDER BY dateadded DESC"
        Dim dt As New DataTable()

        Using adapter As New SqlDataAdapter(sql, con)
            adapter.Fill(dt)
        End Using

        dgvRecentProducts.DataSource = dt
        dgvRecentProducts.Refresh()
    End Sub

    Private Sub GunaButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub dgvRecentProducts_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvRecentProducts.CellContentClick

    End Sub

    Private Sub dgvLowStock_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvLowStock.CellContentClick

    End Sub

    Private Sub dgvLowStock_DataBindingComplete(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvLowStock.DataBindingComplete
        ' Define your thresholds
        Dim criticalStockThreshold As Integer = 5 ' Anything at or below this is critical

        ' Loop through every row in the grid
        For Each row As DataGridViewRow In dgvLowStock.Rows
            ' Safely get the quantity value from the "quantity" cell
            If row.Cells("quantity").Value IsNot Nothing AndAlso IsNumeric(row.Cells("quantity").Value) Then
                Dim currentQuantity As Integer = CInt(row.Cells("quantity").Value)

                ' --- Apply the color based on the quantity ---
                If currentQuantity <= criticalStockThreshold Then
                    ' CRITICAL STOCK: Color the entire row a light red to draw immediate attention
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 204, 204) ' Light Red
                    row.DefaultCellStyle.SelectionBackColor = Color.IndianRed ' Darker red when selected
                    row.DefaultCellStyle.ForeColor = Color.Black
                    row.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
                Else
                    ' LOW STOCK (but not critical): Color the entire row a light yellow as a warning
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 204) ' Light Yellow
                    row.DefaultCellStyle.SelectionBackColor = Color.Goldenrod ' Darker yellow when selected
                    row.DefaultCellStyle.ForeColor = Color.Black
                    row.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
                End If
            End If
        Next
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        lbltimeanddate.Text = DateTime.Now.ToString("dddd, MMMM dd yyyy hh:mm:ss tt")
    End Sub

    Private Sub GunaButton8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton8.Click
        FrmUser.Actlog()
        Me.Hide()
        FrmUser.Show()
    End Sub

    Private Sub GunaButton6_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton6.Click
        Me.Hide()
        Form1.Show()
    End Sub


    Private Sub GunaButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton2.Click
        FrmSales.SalesPanel()
        Me.Hide()
        FrmSales.Show()
    End Sub

    Private Sub GunaButton1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton1.Click
        Me.Hide()
        FrmReports.Show()
    End Sub

    Private Sub GunaButton7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton7.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to Logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            LoginForm.Show()
            LoginForm.LoginTransition()
            Me.Hide()
        End If
    End Sub

    Private Sub GunaButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton5.Click
        FrmSales.AddSalePanel.Visible = False
        FrmSales.Label6.Text = "Sales"
        FrmSales.AddSalesBack.Visible = False
        FrmSales.BtnAddSale.Visible = True
    End Sub

    Private Sub FrmDashboard_Shown(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Shown
        lblTotalSales.Text = GetSingleValue("SELECT ISNULL(SUM(TotalAmount),0) FROM Sales").ToString() + " PHP"
        lblTotalStock.Text = GetSingleValue("SELECT ISNULL(SUM(quantity),0) FROM productinfo2").ToString()
        lblTotalProducts.Text = GetSingleValue("SELECT COUNT(*) FROM productinfo2").ToString()
    End Sub

    Private Function GetSingleValue(ByVal query As String) As Object
        Dim result As Object = 0
        Try
            If Connect.State = ConnectionState.Closed Then Connect.Open()
            Dim cmd As New SqlCommand(query, Connect)
            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            If Connect.State = ConnectionState.Open Then Connect.Close()
        End Try
        Return result
    End Function
End Class