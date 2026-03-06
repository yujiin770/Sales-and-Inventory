<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUpdateItem
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUpdateItem))
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.PicBarcode = New System.Windows.Forms.PictureBox()
        Me.cmbCategory = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtQuantity = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtProdID = New Guna.UI2.WinForms.Guna2TextBox()
        Me.labelD = New System.Windows.Forms.Label()
        Me.labelC = New System.Windows.Forms.Label()
        Me.labelB = New System.Windows.Forms.Label()
        Me.txtId = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LabelTitle = New System.Windows.Forms.Label()
        Me.lblLastUpdated = New System.Windows.Forms.Label()
        Me.labelA = New System.Windows.Forms.Label()
        Me.GunaButton2 = New Guna.UI.WinForms.GunaButton()
        Me.GenerateBtn = New Guna.UI.WinForms.GunaButton()
        Me.BtnUpdate = New Guna.UI.WinForms.GunaButton()
        Me.Guna2Panel1.SuspendLayout()
        CType(Me.PicBarcode, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Panel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(87, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Panel1.BorderRadius = 10
        Me.Guna2Panel1.BorderThickness = 5
        Me.Guna2Panel1.Controls.Add(Me.PicBarcode)
        Me.Guna2Panel1.FillColor = System.Drawing.Color.White
        Me.Guna2Panel1.Location = New System.Drawing.Point(102, 358)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.ShadowDecoration.Parent = Me.Guna2Panel1
        Me.Guna2Panel1.Size = New System.Drawing.Size(275, 134)
        Me.Guna2Panel1.TabIndex = 55
        '
        'PicBarcode
        '
        Me.PicBarcode.BackColor = System.Drawing.Color.Transparent
        Me.PicBarcode.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.PicBarcode.Location = New System.Drawing.Point(15, 14)
        Me.PicBarcode.Name = "PicBarcode"
        Me.PicBarcode.Size = New System.Drawing.Size(243, 104)
        Me.PicBarcode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicBarcode.TabIndex = 29
        Me.PicBarcode.TabStop = False
        '
        'cmbCategory
        '
        Me.cmbCategory.BackColor = System.Drawing.Color.Transparent
        Me.cmbCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCategory.FocusedColor = System.Drawing.Color.Empty
        Me.cmbCategory.FocusedState.Parent = Me.cmbCategory
        Me.cmbCategory.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.HoverState.Parent = Me.cmbCategory
        Me.cmbCategory.ItemHeight = 30
        Me.cmbCategory.ItemsAppearance.Parent = Me.cmbCategory
        Me.cmbCategory.Location = New System.Drawing.Point(103, 96)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.ShadowDecoration.Parent = Me.cmbCategory
        Me.cmbCategory.Size = New System.Drawing.Size(274, 36)
        Me.cmbCategory.TabIndex = 53
        '
        'txtQuantity
        '
        Me.txtQuantity.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtQuantity.BorderRadius = 5
        Me.txtQuantity.BorderThickness = 2
        Me.txtQuantity.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtQuantity.DefaultText = ""
        Me.txtQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtQuantity.DisabledState.Parent = Me.txtQuantity
        Me.txtQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtQuantity.FocusedState.Parent = Me.txtQuantity
        Me.txtQuantity.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQuantity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.txtQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtQuantity.HoverState.Parent = Me.txtQuantity
        Me.txtQuantity.Location = New System.Drawing.Point(102, 292)
        Me.txtQuantity.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtQuantity.PlaceholderText = "Enter Quantity"
        Me.txtQuantity.SelectedText = ""
        Me.txtQuantity.ShadowDecoration.Parent = Me.txtQuantity
        Me.txtQuantity.Size = New System.Drawing.Size(275, 37)
        Me.txtQuantity.TabIndex = 51
        '
        'txtName
        '
        Me.txtName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtName.BorderRadius = 5
        Me.txtName.BorderThickness = 2
        Me.txtName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtName.DefaultText = ""
        Me.txtName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtName.DisabledState.Parent = Me.txtName
        Me.txtName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtName.FocusedState.Parent = Me.txtName
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.txtName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtName.HoverState.Parent = Me.txtName
        Me.txtName.Location = New System.Drawing.Point(102, 226)
        Me.txtName.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtName.Name = "txtName"
        Me.txtName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtName.PlaceholderText = "Enter ProductName"
        Me.txtName.SelectedText = ""
        Me.txtName.ShadowDecoration.Parent = Me.txtName
        Me.txtName.Size = New System.Drawing.Size(275, 37)
        Me.txtName.TabIndex = 50
        '
        'txtProdID
        '
        Me.txtProdID.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtProdID.BorderRadius = 5
        Me.txtProdID.BorderThickness = 2
        Me.txtProdID.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtProdID.DefaultText = ""
        Me.txtProdID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtProdID.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtProdID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProdID.DisabledState.Parent = Me.txtProdID
        Me.txtProdID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProdID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProdID.FocusedState.Parent = Me.txtProdID
        Me.txtProdID.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProdID.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.txtProdID.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProdID.HoverState.Parent = Me.txtProdID
        Me.txtProdID.Location = New System.Drawing.Point(102, 160)
        Me.txtProdID.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtProdID.Name = "txtProdID"
        Me.txtProdID.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtProdID.PlaceholderText = "Enter Product Id"
        Me.txtProdID.SelectedText = ""
        Me.txtProdID.ShadowDecoration.Parent = Me.txtProdID
        Me.txtProdID.Size = New System.Drawing.Size(275, 37)
        Me.txtProdID.TabIndex = 49
        '
        'labelD
        '
        Me.labelD.AutoSize = True
        Me.labelD.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.labelD.ForeColor = System.Drawing.Color.White
        Me.labelD.Location = New System.Drawing.Point(98, 267)
        Me.labelD.Name = "labelD"
        Me.labelD.Size = New System.Drawing.Size(89, 25)
        Me.labelD.TabIndex = 48
        Me.labelD.Text = "Quantity"
        '
        'labelC
        '
        Me.labelC.AutoSize = True
        Me.labelC.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.labelC.ForeColor = System.Drawing.Color.White
        Me.labelC.Location = New System.Drawing.Point(98, 201)
        Me.labelC.Name = "labelC"
        Me.labelC.Size = New System.Drawing.Size(146, 25)
        Me.labelC.TabIndex = 47
        Me.labelC.Text = "Product Name:"
        '
        'labelB
        '
        Me.labelB.AutoSize = True
        Me.labelB.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.labelB.ForeColor = System.Drawing.Color.White
        Me.labelB.Location = New System.Drawing.Point(100, 135)
        Me.labelB.Name = "labelB"
        Me.labelB.Size = New System.Drawing.Size(104, 25)
        Me.labelB.TabIndex = 46
        Me.labelB.Text = "ProductID"
        '
        'txtId
        '
        Me.txtId.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtId.BorderRadius = 5
        Me.txtId.BorderThickness = 2
        Me.txtId.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtId.DefaultText = ""
        Me.txtId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtId.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtId.DisabledState.Parent = Me.txtId
        Me.txtId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtId.Enabled = False
        Me.txtId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtId.FocusedState.Parent = Me.txtId
        Me.txtId.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtId.HoverState.Parent = Me.txtId
        Me.txtId.Location = New System.Drawing.Point(12, 482)
        Me.txtId.Name = "txtId"
        Me.txtId.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtId.PlaceholderText = ""
        Me.txtId.SelectedText = ""
        Me.txtId.ShadowDecoration.Parent = Me.txtId
        Me.txtId.Size = New System.Drawing.Size(48, 24)
        Me.txtId.TabIndex = 58
        Me.txtId.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(8, 458)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(27, 21)
        Me.Label1.TabIndex = 57
        Me.Label1.Text = "ID"
        Me.Label1.Visible = False
        '
        'LabelTitle
        '
        Me.LabelTitle.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelTitle.ForeColor = System.Drawing.Color.White
        Me.LabelTitle.Location = New System.Drawing.Point(42, 9)
        Me.LabelTitle.Name = "LabelTitle"
        Me.LabelTitle.Size = New System.Drawing.Size(400, 30)
        Me.LabelTitle.TabIndex = 59
        Me.LabelTitle.Text = "Update Items"
        Me.LabelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblLastUpdated
        '
        Me.lblLastUpdated.ForeColor = System.Drawing.Color.White
        Me.lblLastUpdated.Location = New System.Drawing.Point(213, 342)
        Me.lblLastUpdated.Name = "lblLastUpdated"
        Me.lblLastUpdated.Size = New System.Drawing.Size(270, 13)
        Me.lblLastUpdated.TabIndex = 60
        Me.lblLastUpdated.Text = "Last Update here"
        Me.lblLastUpdated.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'labelA
        '
        Me.labelA.AutoSize = True
        Me.labelA.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.labelA.ForeColor = System.Drawing.Color.White
        Me.labelA.Location = New System.Drawing.Point(99, 68)
        Me.labelA.Name = "labelA"
        Me.labelA.Size = New System.Drawing.Size(106, 25)
        Me.labelA.TabIndex = 62
        Me.labelA.Text = "Categories"
        '
        'GunaButton2
        '
        Me.GunaButton2.AnimationHoverSpeed = 0.07!
        Me.GunaButton2.AnimationSpeed = 0.03!
        Me.GunaButton2.BackColor = System.Drawing.Color.Transparent
        Me.GunaButton2.BaseColor = System.Drawing.Color.Transparent
        Me.GunaButton2.BorderColor = System.Drawing.Color.Empty
        Me.GunaButton2.BorderSize = 2
        Me.GunaButton2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaButton2.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GunaButton2.FocusedColor = System.Drawing.Color.Empty
        Me.GunaButton2.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaButton2.ForeColor = System.Drawing.Color.White
        Me.GunaButton2.Image = CType(resources.GetObject("GunaButton2.Image"), System.Drawing.Image)
        Me.GunaButton2.ImageSize = New System.Drawing.Size(0, 0)
        Me.GunaButton2.Location = New System.Drawing.Point(432, 6)
        Me.GunaButton2.Name = "GunaButton2"
        Me.GunaButton2.OnHoverBaseColor = System.Drawing.Color.Empty
        Me.GunaButton2.OnHoverBorderColor = System.Drawing.Color.Empty
        Me.GunaButton2.OnHoverForeColor = System.Drawing.Color.White
        Me.GunaButton2.OnHoverImage = Nothing
        Me.GunaButton2.OnPressedColor = System.Drawing.Color.Empty
        Me.GunaButton2.Radius = 8
        Me.GunaButton2.Size = New System.Drawing.Size(41, 33)
        Me.GunaButton2.TabIndex = 61
        Me.GunaButton2.Text = "X"
        Me.GunaButton2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GenerateBtn
        '
        Me.GenerateBtn.Animated = True
        Me.GenerateBtn.AnimationHoverSpeed = 0.07!
        Me.GenerateBtn.AnimationSpeed = 0.03!
        Me.GenerateBtn.BackColor = System.Drawing.Color.Transparent
        Me.GenerateBtn.BaseColor = System.Drawing.Color.Transparent
        Me.GenerateBtn.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GenerateBtn.BorderSize = 2
        Me.GenerateBtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GenerateBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GenerateBtn.FocusedColor = System.Drawing.Color.Empty
        Me.GenerateBtn.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GenerateBtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GenerateBtn.Image = CType(resources.GetObject("GenerateBtn.Image"), System.Drawing.Image)
        Me.GenerateBtn.ImageSize = New System.Drawing.Size(0, 0)
        Me.GenerateBtn.Location = New System.Drawing.Point(182, 498)
        Me.GenerateBtn.Name = "GenerateBtn"
        Me.GenerateBtn.OnHoverBaseColor = System.Drawing.Color.White
        Me.GenerateBtn.OnHoverBorderColor = System.Drawing.Color.White
        Me.GenerateBtn.OnHoverForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.GenerateBtn.OnHoverImage = Nothing
        Me.GenerateBtn.OnPressedColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.GenerateBtn.Radius = 8
        Me.GenerateBtn.Size = New System.Drawing.Size(125, 33)
        Me.GenerateBtn.TabIndex = 56
        Me.GenerateBtn.Text = "GENERATE"
        Me.GenerateBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'BtnUpdate
        '
        Me.BtnUpdate.Animated = True
        Me.BtnUpdate.AnimationHoverSpeed = 0.07!
        Me.BtnUpdate.AnimationSpeed = 0.03!
        Me.BtnUpdate.BackColor = System.Drawing.Color.Transparent
        Me.BtnUpdate.BaseColor = System.Drawing.Color.Transparent
        Me.BtnUpdate.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.BtnUpdate.BorderSize = 2
        Me.BtnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnUpdate.DialogResult = System.Windows.Forms.DialogResult.None
        Me.BtnUpdate.FocusedColor = System.Drawing.Color.Empty
        Me.BtnUpdate.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnUpdate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.BtnUpdate.Image = CType(resources.GetObject("BtnUpdate.Image"), System.Drawing.Image)
        Me.BtnUpdate.ImageSize = New System.Drawing.Size(0, 0)
        Me.BtnUpdate.Location = New System.Drawing.Point(348, 528)
        Me.BtnUpdate.Name = "BtnUpdate"
        Me.BtnUpdate.OnHoverBaseColor = System.Drawing.Color.White
        Me.BtnUpdate.OnHoverBorderColor = System.Drawing.Color.White
        Me.BtnUpdate.OnHoverForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.BtnUpdate.OnHoverImage = Nothing
        Me.BtnUpdate.OnPressedColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.BtnUpdate.Radius = 8
        Me.BtnUpdate.Size = New System.Drawing.Size(125, 33)
        Me.BtnUpdate.TabIndex = 54
        Me.BtnUpdate.Text = "Update"
        Me.BtnUpdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'FrmUpdateItem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(485, 573)
        Me.Controls.Add(Me.labelA)
        Me.Controls.Add(Me.GunaButton2)
        Me.Controls.Add(Me.lblLastUpdated)
        Me.Controls.Add(Me.LabelTitle)
        Me.Controls.Add(Me.txtId)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GenerateBtn)
        Me.Controls.Add(Me.Guna2Panel1)
        Me.Controls.Add(Me.BtnUpdate)
        Me.Controls.Add(Me.cmbCategory)
        Me.Controls.Add(Me.txtQuantity)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.txtProdID)
        Me.Controls.Add(Me.labelD)
        Me.Controls.Add(Me.labelC)
        Me.Controls.Add(Me.labelB)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmUpdateItem"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmUpdateItem"
        Me.Guna2Panel1.ResumeLayout(False)
        CType(Me.PicBarcode, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GenerateBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents PicBarcode As System.Windows.Forms.PictureBox
    Friend WithEvents BtnUpdate As Guna.UI.WinForms.GunaButton
    Friend WithEvents cmbCategory As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents txtQuantity As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtProdID As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents labelD As System.Windows.Forms.Label
    Friend WithEvents labelC As System.Windows.Forms.Label
    Friend WithEvents labelB As System.Windows.Forms.Label
    Friend WithEvents txtId As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents LabelTitle As System.Windows.Forms.Label
    Friend WithEvents lblLastUpdated As System.Windows.Forms.Label
    Friend WithEvents GunaButton2 As Guna.UI.WinForms.GunaButton
    Friend WithEvents labelA As System.Windows.Forms.Label
End Class
