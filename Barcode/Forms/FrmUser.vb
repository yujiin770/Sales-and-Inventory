Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D

Public Class FrmUser
    Sub viewdata()
        Dim sql As String = "SELECT * FROM users"

        Using con1 As New SqlConnection(connString)
            Dim Adapter As New SqlDataAdapter(sql, con1)
            Dim data As New DataTable("users")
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

    Private Sub FrmUser_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        viewdata()
    End Sub

    Private Sub GunaButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton10.Click
        FrmDashboard.LoadDashboardData()
        FrmDashboard.Show()
        Me.Hide()
    End Sub

    Private Sub GunaButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton9.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub GunaButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton3.Click
        FrmUpdateItem.Show()
        'Labels and Panel
        FrmUpdateItem.LabelTitle.Text = "Add User"
        FrmUpdateItem.labelA.Text = "Roles"
        FrmUpdateItem.labelB.Text = "Name"
        FrmUpdateItem.labelC.Text = "Password"
        FrmUpdateItem.labelD.Visible = False
        FrmUpdateItem.txtQuantity.Visible = False
        FrmUpdateItem.Guna2Panel1.Top = 280
        FrmUpdateItem.Guna2Panel1.Height = 213 : FrmUpdateItem.Guna2Panel1.Width = 213
        FrmUpdateItem.PicBarcode.Height = 190
        CenterHorizontally(FrmUpdateItem.PicBarcode, FrmUpdateItem.Guna2Panel1)
        FrmUpdateItem.lblLastUpdated.Top = 267

        'input (combobox, button and picturebox)
        FrmUpdateItem.cmbCategory.Items.Clear()
        FrmUpdateItem.cmbCategory.Items.AddRange(New String() {"Admin", "Manager", "Staff", "Cashier"})
        FrmUpdateItem.txtProdID.PlaceholderText = "Enter Name"
        FrmUpdateItem.txtName.PlaceholderText = "Enter Password"
        FrmUpdateItem.PicBarcode.BackgroundImage = Nothing
        CenterHorizontally(FrmUpdateItem.Guna2Panel1, FrmUpdateItem)

        FrmUpdateItem.BtnUpdate.Text = "Add"

    End Sub

    Private Sub BtmUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtmUpdate.Click
        clickondgvFrmUpdate()
        FrmUpdateItem.Show()
        'Labels and Panel
        FrmUpdateItem.LabelTitle.Text = "Update User"
        FrmUpdateItem.labelA.Text = "Roles"
        FrmUpdateItem.labelB.Text = "Name"
        FrmUpdateItem.labelC.Text = "Password"
        FrmUpdateItem.labelD.Visible = False
        FrmUpdateItem.txtQuantity.Visible = False
        FrmUpdateItem.Guna2Panel1.Top = 280
        FrmUpdateItem.Guna2Panel1.Height = 213 : FrmUpdateItem.Guna2Panel1.Width = 213
        FrmUpdateItem.PicBarcode.Height = 190
        CenterHorizontally(FrmUpdateItem.PicBarcode, FrmUpdateItem.Guna2Panel1)
        FrmUpdateItem.lblLastUpdated.Top = 267

        FrmUpdateItem.cmbCategory.Items.Clear()
        FrmUpdateItem.cmbCategory.Items.AddRange(New String() {"Admin", "Manager", "Staff", "Cashier"})
        FrmUpdateItem.txtProdID.PlaceholderText = "Enter Name"
        FrmUpdateItem.txtName.PlaceholderText = "Enter Password"
        FrmUpdateItem.PicBarcode.BackgroundImage = Nothing
        CenterHorizontally(FrmUpdateItem.Guna2Panel1, FrmUpdateItem)
        FrmUpdateItem.BtnUpdate.Text = "Update"

        
    End Sub

    Sub clickondgvFrmUpdate()
        If dgvInfo.CurrentRow Is Nothing Then Return

        Dim i As Integer = dgvInfo.CurrentRow.Index

        ' Accessing columns by name is safer than by index
        FrmUpdateItem.txtId.Text = Convert.ToString(dgvInfo.Item("id", i).Value)
        FrmUpdateItem.txtProdID.Text = Convert.ToString(dgvInfo.Item("username", i).Value)
        FrmUpdateItem.txtName.Text = Convert.ToString(dgvInfo.Item("password", i).Value)
        FrmUpdateItem.arrImage = TryCast(dgvInfo.Item("qr_code", i).Value, Byte())
        FrmUpdateItem.cmbCategory.SelectedItem = Convert.ToString(dgvInfo.Item("role", i).Value)

        If FrmUpdateItem.arrImage IsNot Nothing AndAlso FrmUpdateItem.arrImage.Length > 0 Then
            Using mstream As New System.IO.MemoryStream(FrmUpdateItem.arrImage)
                FrmUpdateItem.PicBarcode.BackgroundImage = Image.FromStream(mstream)
            End Using
        Else
            FrmUpdateItem.PicBarcode.BackgroundImage = Nothing
        End If
    End Sub

    Private Sub FrmUser_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.VisibleChanged
        FrmUpdateItem.isBarcode = False
    End Sub

    Private Sub GunaButton7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton7.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to Logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            LoginForm.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub GunaButton5_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton5.Click
        Me.Hide()
        FrmReports.Show()
    End Sub

    Private Sub GunaButton6_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton6.Click
        FrmSales.SalesPanel()
        Me.Hide()
        FrmSales.Show()
    End Sub

    Private Sub dgvInfo_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvInfo.CellContentClick

    End Sub

    Private Sub GunaButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub BtnActLog_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnActLog.Click
        ActivityLogPanel.Visible = True
        Label6.Text = "Activity Logs"
        Label7.Visible = False
    End Sub
    Sub Actlog()
     ActivityLogPanel.Visible = False
        Label6.Text = "Manage Accounts"
    End Sub
    Private Sub GunaButton8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton8.Click
     
    End Sub

    Private Sub BtnBackManageAcc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBackManageAcc.Click
        ActivityLogPanel.Visible = False
        Label6.Text = "Manage Accounts"
    End Sub
End Class