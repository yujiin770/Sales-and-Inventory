<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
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
        Me.components = New System.ComponentModel.Container()
        Dim Animation6 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation1 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LoginForm))
        Dim Animation5 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation3 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation9 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation7 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation4 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation8 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation2 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Me.txtUsername = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GunaTransition1 = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GunaButton2 = New Guna.UI.WinForms.GunaButton()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.BtnLogin = New Guna.UI.WinForms.GunaButton()
        Me.ScanBtn = New Guna.UI.WinForms.GunaButton()
        Me.GunaTransition2 = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.GunaTransition3 = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.GunaTransition4 = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.GunaTransition5 = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.GunaTransition6 = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.GunaTransition7 = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.GunaTransition8 = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.GunaTransition9 = New Guna.UI.WinForms.GunaTransition(Me.components)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.txtUsername.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtUsername.BorderRadius = 7
        Me.txtUsername.BorderThickness = 2
        Me.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.GunaTransition2.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.txtUsername, Guna.UI.Animation.DecorationType.None)
        Me.txtUsername.DefaultText = ""
        Me.txtUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUsername.DisabledState.Parent = Me.txtUsername
        Me.txtUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtUsername.FocusedState.Parent = Me.txtUsername
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtUsername.HoverState.Parent = Me.txtUsername
        Me.txtUsername.Location = New System.Drawing.Point(710, 423)
        Me.txtUsername.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtUsername.PlaceholderText = ""
        Me.txtUsername.SelectedText = ""
        Me.txtUsername.ShadowDecoration.Parent = Me.txtUsername
        Me.txtUsername.Size = New System.Drawing.Size(191, 35)
        Me.txtUsername.TabIndex = 0
        Me.txtUsername.Visible = False
        '
        'txtPassword
        '
        Me.txtPassword.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.txtPassword.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtPassword.BorderRadius = 7
        Me.txtPassword.BorderThickness = 2
        Me.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.GunaTransition2.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.txtPassword, Guna.UI.Animation.DecorationType.None)
        Me.txtPassword.DefaultText = ""
        Me.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPassword.DisabledState.Parent = Me.txtPassword
        Me.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtPassword.FocusedState.Parent = Me.txtPassword
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.txtPassword.HoverState.Parent = Me.txtPassword
        Me.txtPassword.Location = New System.Drawing.Point(710, 495)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.PlaceholderText = ""
        Me.txtPassword.SelectedText = ""
        Me.txtPassword.ShadowDecoration.Parent = Me.txtPassword
        Me.txtPassword.Size = New System.Drawing.Size(191, 35)
        Me.txtPassword.TabIndex = 1
        Me.txtPassword.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaTransition2.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.Label1, Guna.UI.Animation.DecorationType.None)
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(705, 390)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 25)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Username"
        Me.Label1.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaTransition2.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(705, 467)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(97, 25)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Password"
        Me.Label2.Visible = False
        '
        'GunaTransition1
        '
        Me.GunaTransition1.AnimationType = Guna.UI.Animation.AnimationType.HorizSlide
        Me.GunaTransition1.Cursor = Nothing
        Animation6.AnimateOnlyDifferences = True
        Animation6.BlindCoeff = CType(resources.GetObject("Animation6.BlindCoeff"), System.Drawing.PointF)
        Animation6.LeafCoeff = 0.0!
        Animation6.MaxTime = 1.0!
        Animation6.MinTime = 0.0!
        Animation6.MosaicCoeff = CType(resources.GetObject("Animation6.MosaicCoeff"), System.Drawing.PointF)
        Animation6.MosaicShift = CType(resources.GetObject("Animation6.MosaicShift"), System.Drawing.PointF)
        Animation6.MosaicSize = 0
        Animation6.Padding = New System.Windows.Forms.Padding(0)
        Animation6.RotateCoeff = 0.0!
        Animation6.RotateLimit = 0.0!
        Animation6.ScaleCoeff = CType(resources.GetObject("Animation6.ScaleCoeff"), System.Drawing.PointF)
        Animation6.SlideCoeff = CType(resources.GetObject("Animation6.SlideCoeff"), System.Drawing.PointF)
        Animation6.TimeCoeff = 0.0!
        Animation6.TransparencyCoeff = 0.0!
        Me.GunaTransition1.DefaultAnimation = Animation6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaTransition2.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.Label4, Guna.UI.Animation.DecorationType.None)
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Black", 42.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(312, 37)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(450, 74)
        Me.Label4.TabIndex = 41
        Me.Label4.Text = "MINI GROCERY"
        Me.Label4.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaTransition2.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.Label3, Guna.UI.Animation.DecorationType.None)
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Black", 28.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(87, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(438, 111)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(554, 51)
        Me.Label3.TabIndex = 39
        Me.Label3.Text = "SALE && INVENTORY SYSTEM"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label3.Visible = False
        '
        'GunaButton2
        '
        Me.GunaButton2.AnimationHoverSpeed = 0.07!
        Me.GunaButton2.AnimationSpeed = 0.03!
        Me.GunaButton2.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaButton2.BaseColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaButton2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaButton2.BorderSize = 2
        Me.GunaButton2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaTransition8.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition2.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.GunaButton2, Guna.UI.Animation.DecorationType.None)
        Me.GunaButton2.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GunaButton2.FocusedColor = System.Drawing.Color.Empty
        Me.GunaButton2.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaButton2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.GunaButton2.Image = CType(resources.GetObject("GunaButton2.Image"), System.Drawing.Image)
        Me.GunaButton2.ImageSize = New System.Drawing.Size(0, 0)
        Me.GunaButton2.Location = New System.Drawing.Point(951, 12)
        Me.GunaButton2.Name = "GunaButton2"
        Me.GunaButton2.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaButton2.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaButton2.OnHoverForeColor = System.Drawing.Color.White
        Me.GunaButton2.OnHoverImage = Nothing
        Me.GunaButton2.OnPressedColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaButton2.Size = New System.Drawing.Size(41, 33)
        Me.GunaButton2.TabIndex = 42
        Me.GunaButton2.Text = "X"
        Me.GunaButton2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.White
        Me.GunaTransition1.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition2.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.PictureBox2, Guna.UI.Animation.DecorationType.None)
        Me.PictureBox2.Image = Global.Barcode.My.Resources.Resources.logo
        Me.PictureBox2.Location = New System.Drawing.Point(12, 337)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(392, 368)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 40
        Me.PictureBox2.TabStop = False
        Me.PictureBox2.Visible = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.White
        Me.GunaTransition1.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition2.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.PictureBox1, Guna.UI.Animation.DecorationType.None)
        Me.PictureBox1.Image = Global.Barcode.My.Resources.Resources.Bg21
        Me.PictureBox1.Location = New System.Drawing.Point(2, -8)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1053, 730)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaTransition2.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.Label5, Guna.UI.Animation.DecorationType.None)
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Black", 14.0!)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(179, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(525, 178)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(457, 75)
        Me.Label5.TabIndex = 43
        Me.Label5.Text = """Welcome to Lucky 7 Grocery Inventory System" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Manage sales, track stock, and keep" & _
            " your store " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "running smoothly."""
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Label5.Visible = False
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.GunaTransition2.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.lblTitle, Guna.UI.Animation.DecorationType.None)
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Black", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(606, 340)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(398, 41)
        Me.lblTitle.TabIndex = 44
        Me.lblTitle.Text = "LOGIN"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblTitle.Visible = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.FromArgb(CType(CType(61, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.GunaTransition2.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.Label7, Guna.UI.Animation.DecorationType.None)
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(782, 591)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(38, 25)
        Me.Label7.TabIndex = 45
        Me.Label7.Text = "OR"
        Me.Label7.Visible = False
        '
        'BtnLogin
        '
        Me.BtnLogin.Animated = True
        Me.BtnLogin.AnimationHoverSpeed = 0.07!
        Me.BtnLogin.AnimationSpeed = 0.03!
        Me.BtnLogin.BackColor = System.Drawing.Color.Transparent
        Me.BtnLogin.BaseColor = System.Drawing.Color.White
        Me.BtnLogin.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.BtnLogin.BorderSize = 3
        Me.BtnLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaTransition8.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition2.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.BtnLogin, Guna.UI.Animation.DecorationType.None)
        Me.BtnLogin.DialogResult = System.Windows.Forms.DialogResult.None
        Me.BtnLogin.FocusedColor = System.Drawing.Color.Empty
        Me.BtnLogin.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnLogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.BtnLogin.Image = CType(resources.GetObject("BtnLogin.Image"), System.Drawing.Image)
        Me.BtnLogin.ImageSize = New System.Drawing.Size(0, 0)
        Me.BtnLogin.Location = New System.Drawing.Point(710, 551)
        Me.BtnLogin.Name = "BtnLogin"
        Me.BtnLogin.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.BtnLogin.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.BtnLogin.OnHoverForeColor = System.Drawing.Color.White
        Me.BtnLogin.OnHoverImage = Nothing
        Me.BtnLogin.OnPressedColor = System.Drawing.Color.Black
        Me.BtnLogin.Size = New System.Drawing.Size(191, 37)
        Me.BtnLogin.TabIndex = 2
        Me.BtnLogin.Text = "Login"
        Me.BtnLogin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.BtnLogin.Visible = False
        '
        'ScanBtn
        '
        Me.ScanBtn.Animated = True
        Me.ScanBtn.AnimationHoverSpeed = 0.07!
        Me.ScanBtn.AnimationSpeed = 0.03!
        Me.ScanBtn.BackColor = System.Drawing.Color.Transparent
        Me.ScanBtn.BaseColor = System.Drawing.Color.White
        Me.ScanBtn.BorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.ScanBtn.BorderSize = 3
        Me.ScanBtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaTransition8.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition7.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition2.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me.ScanBtn, Guna.UI.Animation.DecorationType.None)
        Me.ScanBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.ScanBtn.FocusedColor = System.Drawing.Color.Empty
        Me.ScanBtn.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ScanBtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.ScanBtn.Image = CType(resources.GetObject("ScanBtn.Image"), System.Drawing.Image)
        Me.ScanBtn.ImageSize = New System.Drawing.Size(0, 0)
        Me.ScanBtn.Location = New System.Drawing.Point(710, 619)
        Me.ScanBtn.Name = "ScanBtn"
        Me.ScanBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.ScanBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.ScanBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.ScanBtn.OnHoverImage = Nothing
        Me.ScanBtn.OnPressedColor = System.Drawing.Color.Black
        Me.ScanBtn.Size = New System.Drawing.Size(191, 37)
        Me.ScanBtn.TabIndex = 46
        Me.ScanBtn.Text = "Scan QR Code"
        Me.ScanBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ScanBtn.Visible = False
        '
        'GunaTransition2
        '
        Me.GunaTransition2.AnimationType = Guna.UI.Animation.AnimationType.HorizSlide
        Me.GunaTransition2.Cursor = Nothing
        Animation1.AnimateOnlyDifferences = True
        Animation1.BlindCoeff = CType(resources.GetObject("Animation1.BlindCoeff"), System.Drawing.PointF)
        Animation1.LeafCoeff = 0.0!
        Animation1.MaxTime = 1.0!
        Animation1.MinTime = 0.0!
        Animation1.MosaicCoeff = CType(resources.GetObject("Animation1.MosaicCoeff"), System.Drawing.PointF)
        Animation1.MosaicShift = CType(resources.GetObject("Animation1.MosaicShift"), System.Drawing.PointF)
        Animation1.MosaicSize = 0
        Animation1.Padding = New System.Windows.Forms.Padding(0)
        Animation1.RotateCoeff = 0.0!
        Animation1.RotateLimit = 0.0!
        Animation1.ScaleCoeff = CType(resources.GetObject("Animation1.ScaleCoeff"), System.Drawing.PointF)
        Animation1.SlideCoeff = CType(resources.GetObject("Animation1.SlideCoeff"), System.Drawing.PointF)
        Animation1.TimeCoeff = 0.0!
        Animation1.TransparencyCoeff = 0.0!
        Me.GunaTransition2.DefaultAnimation = Animation1
        '
        'GunaTransition3
        '
        Me.GunaTransition3.AnimationType = Guna.UI.Animation.AnimationType.HorizSlide
        Me.GunaTransition3.Cursor = Nothing
        Animation5.AnimateOnlyDifferences = True
        Animation5.BlindCoeff = CType(resources.GetObject("Animation5.BlindCoeff"), System.Drawing.PointF)
        Animation5.LeafCoeff = 0.0!
        Animation5.MaxTime = 1.0!
        Animation5.MinTime = 0.0!
        Animation5.MosaicCoeff = CType(resources.GetObject("Animation5.MosaicCoeff"), System.Drawing.PointF)
        Animation5.MosaicShift = CType(resources.GetObject("Animation5.MosaicShift"), System.Drawing.PointF)
        Animation5.MosaicSize = 0
        Animation5.Padding = New System.Windows.Forms.Padding(0)
        Animation5.RotateCoeff = 0.0!
        Animation5.RotateLimit = 0.0!
        Animation5.ScaleCoeff = CType(resources.GetObject("Animation5.ScaleCoeff"), System.Drawing.PointF)
        Animation5.SlideCoeff = CType(resources.GetObject("Animation5.SlideCoeff"), System.Drawing.PointF)
        Animation5.TimeCoeff = 0.0!
        Animation5.TransparencyCoeff = 0.0!
        Me.GunaTransition3.DefaultAnimation = Animation5
        '
        'GunaTransition4
        '
        Me.GunaTransition4.AnimationType = Guna.UI.Animation.AnimationType.HorizSlide
        Me.GunaTransition4.Cursor = Nothing
        Animation3.AnimateOnlyDifferences = True
        Animation3.BlindCoeff = CType(resources.GetObject("Animation3.BlindCoeff"), System.Drawing.PointF)
        Animation3.LeafCoeff = 0.0!
        Animation3.MaxTime = 1.0!
        Animation3.MinTime = 0.0!
        Animation3.MosaicCoeff = CType(resources.GetObject("Animation3.MosaicCoeff"), System.Drawing.PointF)
        Animation3.MosaicShift = CType(resources.GetObject("Animation3.MosaicShift"), System.Drawing.PointF)
        Animation3.MosaicSize = 0
        Animation3.Padding = New System.Windows.Forms.Padding(0)
        Animation3.RotateCoeff = 0.0!
        Animation3.RotateLimit = 0.0!
        Animation3.ScaleCoeff = CType(resources.GetObject("Animation3.ScaleCoeff"), System.Drawing.PointF)
        Animation3.SlideCoeff = CType(resources.GetObject("Animation3.SlideCoeff"), System.Drawing.PointF)
        Animation3.TimeCoeff = 0.0!
        Animation3.TransparencyCoeff = 0.0!
        Me.GunaTransition4.DefaultAnimation = Animation3
        '
        'GunaTransition5
        '
        Me.GunaTransition5.AnimationType = Guna.UI.Animation.AnimationType.VertSlide
        Me.GunaTransition5.Cursor = Nothing
        Animation9.AnimateOnlyDifferences = True
        Animation9.BlindCoeff = CType(resources.GetObject("Animation9.BlindCoeff"), System.Drawing.PointF)
        Animation9.LeafCoeff = 0.0!
        Animation9.MaxTime = 1.0!
        Animation9.MinTime = 0.0!
        Animation9.MosaicCoeff = CType(resources.GetObject("Animation9.MosaicCoeff"), System.Drawing.PointF)
        Animation9.MosaicShift = CType(resources.GetObject("Animation9.MosaicShift"), System.Drawing.PointF)
        Animation9.MosaicSize = 0
        Animation9.Padding = New System.Windows.Forms.Padding(0)
        Animation9.RotateCoeff = 0.0!
        Animation9.RotateLimit = 0.0!
        Animation9.ScaleCoeff = CType(resources.GetObject("Animation9.ScaleCoeff"), System.Drawing.PointF)
        Animation9.SlideCoeff = CType(resources.GetObject("Animation9.SlideCoeff"), System.Drawing.PointF)
        Animation9.TimeCoeff = 0.0!
        Animation9.TransparencyCoeff = 0.0!
        Me.GunaTransition5.DefaultAnimation = Animation9
        '
        'GunaTransition6
        '
        Me.GunaTransition6.AnimationType = Guna.UI.Animation.AnimationType.VertSlide
        Me.GunaTransition6.Cursor = Nothing
        Animation7.AnimateOnlyDifferences = True
        Animation7.BlindCoeff = CType(resources.GetObject("Animation7.BlindCoeff"), System.Drawing.PointF)
        Animation7.LeafCoeff = 0.0!
        Animation7.MaxTime = 1.0!
        Animation7.MinTime = 0.0!
        Animation7.MosaicCoeff = CType(resources.GetObject("Animation7.MosaicCoeff"), System.Drawing.PointF)
        Animation7.MosaicShift = CType(resources.GetObject("Animation7.MosaicShift"), System.Drawing.PointF)
        Animation7.MosaicSize = 0
        Animation7.Padding = New System.Windows.Forms.Padding(0)
        Animation7.RotateCoeff = 0.0!
        Animation7.RotateLimit = 0.0!
        Animation7.ScaleCoeff = CType(resources.GetObject("Animation7.ScaleCoeff"), System.Drawing.PointF)
        Animation7.SlideCoeff = CType(resources.GetObject("Animation7.SlideCoeff"), System.Drawing.PointF)
        Animation7.TimeCoeff = 0.0!
        Animation7.TransparencyCoeff = 0.0!
        Me.GunaTransition6.DefaultAnimation = Animation7
        '
        'GunaTransition7
        '
        Me.GunaTransition7.AnimationType = Guna.UI.Animation.AnimationType.VertSlide
        Me.GunaTransition7.Cursor = Nothing
        Animation4.AnimateOnlyDifferences = True
        Animation4.BlindCoeff = CType(resources.GetObject("Animation4.BlindCoeff"), System.Drawing.PointF)
        Animation4.LeafCoeff = 0.0!
        Animation4.MaxTime = 1.0!
        Animation4.MinTime = 0.0!
        Animation4.MosaicCoeff = CType(resources.GetObject("Animation4.MosaicCoeff"), System.Drawing.PointF)
        Animation4.MosaicShift = CType(resources.GetObject("Animation4.MosaicShift"), System.Drawing.PointF)
        Animation4.MosaicSize = 0
        Animation4.Padding = New System.Windows.Forms.Padding(0)
        Animation4.RotateCoeff = 0.0!
        Animation4.RotateLimit = 0.0!
        Animation4.ScaleCoeff = CType(resources.GetObject("Animation4.ScaleCoeff"), System.Drawing.PointF)
        Animation4.SlideCoeff = CType(resources.GetObject("Animation4.SlideCoeff"), System.Drawing.PointF)
        Animation4.TimeCoeff = 0.0!
        Animation4.TransparencyCoeff = 0.0!
        Me.GunaTransition7.DefaultAnimation = Animation4
        '
        'GunaTransition8
        '
        Me.GunaTransition8.AnimationType = Guna.UI.Animation.AnimationType.VertSlide
        Me.GunaTransition8.Cursor = Nothing
        Animation8.AnimateOnlyDifferences = True
        Animation8.BlindCoeff = CType(resources.GetObject("Animation8.BlindCoeff"), System.Drawing.PointF)
        Animation8.LeafCoeff = 0.0!
        Animation8.MaxTime = 1.0!
        Animation8.MinTime = 0.0!
        Animation8.MosaicCoeff = CType(resources.GetObject("Animation8.MosaicCoeff"), System.Drawing.PointF)
        Animation8.MosaicShift = CType(resources.GetObject("Animation8.MosaicShift"), System.Drawing.PointF)
        Animation8.MosaicSize = 0
        Animation8.Padding = New System.Windows.Forms.Padding(0)
        Animation8.RotateCoeff = 0.0!
        Animation8.RotateLimit = 0.0!
        Animation8.ScaleCoeff = CType(resources.GetObject("Animation8.ScaleCoeff"), System.Drawing.PointF)
        Animation8.SlideCoeff = CType(resources.GetObject("Animation8.SlideCoeff"), System.Drawing.PointF)
        Animation8.TimeCoeff = 0.0!
        Animation8.TransparencyCoeff = 0.0!
        Me.GunaTransition8.DefaultAnimation = Animation8
        '
        'GunaTransition9
        '
        Me.GunaTransition9.AnimationType = Guna.UI.Animation.AnimationType.VertSlide
        Me.GunaTransition9.Cursor = Nothing
        Animation2.AnimateOnlyDifferences = True
        Animation2.BlindCoeff = CType(resources.GetObject("Animation2.BlindCoeff"), System.Drawing.PointF)
        Animation2.LeafCoeff = 0.0!
        Animation2.MaxTime = 1.0!
        Animation2.MinTime = 0.0!
        Animation2.MosaicCoeff = CType(resources.GetObject("Animation2.MosaicCoeff"), System.Drawing.PointF)
        Animation2.MosaicShift = CType(resources.GetObject("Animation2.MosaicShift"), System.Drawing.PointF)
        Animation2.MosaicSize = 0
        Animation2.Padding = New System.Windows.Forms.Padding(0)
        Animation2.RotateCoeff = 0.0!
        Animation2.RotateLimit = 0.0!
        Animation2.ScaleCoeff = CType(resources.GetObject("Animation2.ScaleCoeff"), System.Drawing.PointF)
        Animation2.SlideCoeff = CType(resources.GetObject("Animation2.SlideCoeff"), System.Drawing.PointF)
        Animation2.TimeCoeff = 0.0!
        Animation2.TransparencyCoeff = 0.0!
        Me.GunaTransition9.DefaultAnimation = Animation2
        '
        'LoginForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(69, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1004, 717)
        Me.Controls.Add(Me.ScanBtn)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.GunaButton2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnLogin)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.PictureBox1)
        Me.GunaTransition7.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition2.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition9.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition1.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition6.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition5.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition3.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition8.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransition4.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "LoginForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LoginForm"
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtUsername As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GunaTransition1 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GunaTransition3 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaTransition4 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaTransition2 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaTransition8 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaTransition7 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaTransition5 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaTransition6 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaTransition9 As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaButton2 As Guna.UI.WinForms.GunaButton
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents BtnLogin As Guna.UI.WinForms.GunaButton
    Friend WithEvents ScanBtn As Guna.UI.WinForms.GunaButton
End Class
