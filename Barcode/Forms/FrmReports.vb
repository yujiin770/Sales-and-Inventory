Imports System.Data.SqlClient
Public Class FrmReports

    Private Sub GunaButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton5.Click
        FrmSales.AddSalePanel.Visible = False
        FrmSales.Label6.Text = "Sales"
        FrmSales.AddSalesBack.Visible = False
        FrmSales.BtnAddSale.Visible = True
    End Sub

    Private Sub GunaButton7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton7.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to Logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            LoginForm.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub GunaButton10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton10.Click
        Me.Hide()
        FrmDashboard.LoadDashboardData()
        FrmDashboard.Show()
    End Sub

    Private Sub GunaButton8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton8.Click
        FrmUser.Actlog()
        FrmSales.SalesPanel()
        Me.Hide()
        FrmUser.Show()
    End Sub

    Private Sub GunaButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton6.Click
        Me.Hide()
        FrmSales.Show()
    End Sub

    Private Sub GunaButton9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton9.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub btnDaily_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDaily.Click
        Dim query As String = "SELECT CAST(SaleDate AS DATE) AS SalesDay, SUM(TotalAmount) AS TotalSales FROM Sales GROUP BY CAST(SaleDate AS DATE) ORDER BY SalesDay;"
        LoadReport(query)
    End Sub

    Private Sub btnWeekly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnWeekly.Click
        Dim query As String = "SELECT DATEPART(YEAR, SaleDate) AS SalesYear, DATEPART(WEEK, SaleDate) AS SalesWeek, SUM(TotalAmount) AS TotalSales FROM Sales GROUP BY DATEPART(YEAR, SaleDate), DATEPART(WEEK, SaleDate) ORDER BY SalesYear, SalesWeek;"
        LoadReport(query)
    End Sub

    Private Sub btnMonthly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnMonthly.Click
        Dim query As String = "SELECT DATEPART(YEAR, SaleDate) AS SalesYear, DATEPART(MONTH, SaleDate) AS SalesMonth, SUM(TotalAmount) AS TotalSales FROM Sales GROUP BY DATEPART(YEAR, SaleDate), DATEPART(MONTH, SaleDate) ORDER BY SalesYear, SalesMonth;"
        LoadReport(query)
    End Sub

    Private Sub btnYearly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnYearly.Click
        Dim query As String = "SELECT DATEPART(YEAR, SaleDate) AS SalesYear, SUM(TotalAmount) AS TotalSales FROM Sales GROUP BY DATEPART(YEAR, SaleDate) ORDER BY SalesYear;"
        LoadReport(query)
    End Sub

    Private Sub LoadReport(ByVal query As String)
        Try
            Connect.Open()
            Dim cmd As New SqlCommand(query, Connect)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvReports.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            Connect.Close()
        End Try
    End Sub



    Private Sub FrmReports_Shown(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Shown
        Dim query As String = "SELECT CAST(SaleDate AS DATE) AS SalesDay, SUM(TotalAmount) AS TotalSales FROM Sales GROUP BY CAST(SaleDate AS DATE) ORDER BY SalesDay;"
        LoadReport(query)
    End Sub
End Class