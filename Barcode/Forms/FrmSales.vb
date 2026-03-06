Imports System.Data.SqlClient
Public Class FrmSales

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
        Me.Hide()
        FrmUser.Show()
    End Sub
    Private Sub GunaButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton5.Click
        Me.Hide()
        FrmReports.Show()
    End Sub

    Private Sub GunaButton9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton9.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub BtnAddSale_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAddSale.Click
        AddSalePanel.Visible = True
        AddSalesBack.Visible = True
        BtnAddSale.Visible = False
        Label6.Text = "Add Sales"
    End Sub

    Private Sub AddSalesBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddSalesBack.Click
        AddSalePanel.Visible = False
        AddSalesBack.Visible = False
        BtnAddSale.Visible = True
        Label6.Text = "Sales"

    End Sub

    Private Sub GunaButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton6.Click
        SalesPanel()
    End Sub

    Sub SalesPanel()
        AddSalePanel.Visible = False
        Label6.Text = "Sales"
        AddSalesBack.Visible = False
        BtnAddSale.Visible = True
    End Sub


    Private Sub FrmSales_Shown(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Shown
        Dim query As String = "SELECT * FROM Sales ORDER BY SaleDate;"
        LoadSales(query)

        AddSalePanel.Visible = False
        AddSalesBack.Visible = False
        BtnAddSale.Visible = True
        Label6.Text = "Sales"
    End Sub

    Private Sub LoadSales(ByVal query As String)
        Try
            If Connect.State = ConnectionState.Closed Then
                Connect.Open()
            End If

            Dim cmd As New SqlCommand(query, Connect)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)

            dgvSales.DataSource = dt
            dgvSales2.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            If Connect.State = ConnectionState.Open Then
                Connect.Close()
            End If
        End Try
    End Sub


    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim searchText As String = txtSearch.Text.Trim()
        If searchText = "" Then
            MessageBox.Show("Please enter a search value.")
            Exit Sub
        End If

        Dim query As String = "SELECT * FROM Sales WHERE CAST(ProductID AS VARCHAR) LIKE @search OR CAST(SaleDate AS VARCHAR) LIKE @search OR CAST(TotalAmount AS VARCHAR) LIKE @search ORDER BY SaleDate;"

        Try
            If Connect.State = ConnectionState.Closed Then Connect.Open()
            Dim cmd As New SqlCommand(query, Connect)
            cmd.Parameters.AddWithValue("@search", "%" & searchText & "%")
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvSales2.AutoGenerateColumns = True
            dgvSales2.DataSource = dt
            dgvSales2.Refresh()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            If Connect.State = ConnectionState.Open Then Connect.Close()
        End Try
    End Sub

End Class