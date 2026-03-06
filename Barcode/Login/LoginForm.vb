Imports System.Drawing.Drawing2D
Imports AForge.Video
Imports AForge.Video.DirectShow
Imports ZXing
Imports System.Data.SqlClient

Public Class LoginForm

    ' thread-safe storage for last decoded QR text
    Private decodedText As String = String.Empty
    Private decodedLock As New Object()


    Private Sub BtnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnLogin.Click
        Dim login_usertype = 1
        Dim result = Utilities.Login(txtUsername.Text, txtPassword.Text, login_usertype)
        If result Then
            Me.Hide()
            FrmDashboard.Show()
            FrmDashboard.LoadDashboardData()
            txtPassword.Text = Nothing
            txtUsername.Text = Nothing
        End If
    End Sub

    Sub LoginTransition()
        GunaTransition1.Show(PictureBox1)
        GunaTransition2.Show(PictureBox2)
        GunaTransition3.Show(Label3)
        GunaTransition4.Show(Label4)
        GunaTransition5.Show(Label1)
        GunaTransition6.Show(Label2)
        GunaTransition7.Show(txtPassword)
        GunaTransition8.Show(txtUsername)
        GunaTransition9.Show(BtnLogin)
        GunaTransition9.Show(Label5)
        GunaTransition9.Show(Label7)
        GunaTransition1.Show(ScanBtn)
        GunaTransition9.Show(lblTitle)
    End Sub

    Private Sub LoginForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoginTransition()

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

    Private Sub LoginForm_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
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
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to Exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            End
        End If
    End Sub

    Dim cam As VideoCaptureDevice
    Dim filterInfo As FilterInfoCollection
    Dim scanTimer As New Timer()
    Dim latestSquare As Bitmap
    Dim toggleCam As Boolean = False
    ' Start Camera
    Private Sub btnStartCam_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ScanBtn.Click
        toggleCam = Not toggleCam
        filterInfo = New FilterInfoCollection(FilterCategory.VideoInputDevice)
        If Not toggleCam Then
            scanTimer.Stop()
            cam.Stop()
            PictureBox2.Image = My.Resources.logo
            Return
        End If
        If filterInfo.Count > 0 Then
            cam = New VideoCaptureDevice(filterInfo(0).MonikerString)
            AddHandler cam.NewFrame, AddressOf Cam_NewFrame
            cam.Start()

            ' start QR scan timer
            scanTimer.Interval = 100
            AddHandler scanTimer.Tick, AddressOf ScanFrame
            scanTimer.Start()
        Else
            MessageBox.Show("No camera found!")
        End If
    End Sub

    ' Camera frame event
    Private Sub Cam_NewFrame(ByVal sender As Object, ByVal eventArgs As NewFrameEventArgs)
        Dim frame As Bitmap = DirectCast(eventArgs.Frame.Clone(), Bitmap)

        ' crop square
        Dim size As Integer = Math.Min(frame.Width, frame.Height)
        Dim rect As New Rectangle((frame.Width - size) \ 2, (frame.Height - size) \ 2, size, size)
        Dim square As Bitmap = frame.Clone(rect, frame.PixelFormat)

        ' save latest square for scanning
        SyncLock Me
            If latestSquare IsNot Nothing Then latestSquare.Dispose()
            latestSquare = CType(square.Clone(), Bitmap)
        End SyncLock

        ' show preview
        Dim resized As New Bitmap(square, PictureBox2.Size)
        PictureBox2.Image = resized
    End Sub

    ' decode every 500ms
    ' Add another timer for the pause
    Dim pauseTimer As New Timer()

    Private Sub ScanFrame(ByVal sender As Object, ByVal e As EventArgs)
        If latestSquare Is Nothing Then Exit Sub

        Try
            Dim snapshot As Bitmap
            SyncLock Me
                snapshot = CType(latestSquare.Clone(), Bitmap)
            End SyncLock

            Dim reader As New ZXing.BarcodeReader() With {
                .Options = New ZXing.Common.DecodingOptions With {
                    .TryHarder = True,
                    .TryInverted = True,
                    .PossibleFormats = New List(Of ZXing.BarcodeFormat) From {
                        ZXing.BarcodeFormat.QR_CODE
                    }
                }
            }

            Dim result = reader.Decode(snapshot)
            snapshot.Dispose()

            If result IsNot Nothing Then
                scanTimer.Stop()

                ' Get decoded QR text
                Dim decodedText As String = result.Text.Trim()

                ' Debug: show what was decoded
                'MsgBox("Decoded QR text: '" & decodedText & "'")

                ' Split into username, password, role
                Dim parts() As String = decodedText.Split(","c) _
                                          .Select(Function(p) p.Trim()) _
                                          .Where(Function(p) p <> "").ToArray()

                If parts.Length <> 3 Then
                    MessageBox.Show("Invalid QR code format. Expected: username,password,role")
                    scanTimer.Start()
                    Exit Sub
                End If

                Dim role As String = parts(0)
                Dim username As String = parts(1)
                Dim password As String = parts(2)

                'MsgBox("Logging in user: " & username & " | Role: " & role)

                ' Connect to SQL Server
                Using con As New SqlConnection(connString)
                    con.Open()
                    Dim sql As String = "SELECT COUNT(*) FROM users " &
                                        "WHERE username=@u AND password=@p AND role=@r"
                    Using cmd As New SqlCommand(sql, con)
                        cmd.Parameters.AddWithValue("@u", username)
                        cmd.Parameters.AddWithValue("@p", password)
                        cmd.Parameters.AddWithValue("@r", role)

                        Dim count As Integer = CInt(cmd.ExecuteScalar())

                        If count > 0 Then
                            MessageBox.Show("Login successful! User: " & username & " | Role: " & role)
                            Me.Hide()
                            FrmDashboard.Show()
                            FrmDashboard.LoadDashboardData()
                            toggleCam = False
                            If Not toggleCam Then
                                scanTimer.Stop()
                                cam.Stop()
                                PictureBox2.Image = My.Resources.logo
                                Return
                            End If
                        Else
                            MessageBox.Show("Invalid login credentials.")
                        End If
                    End Using
                End Using
            Else
                ' Still scanning
                Me.Invoke(Sub() lblTitle.Text = "Scanning...")
            End If

        Catch ex As Exception
            MessageBox.Show("DB Error: " & ex.Message)
        Finally
            ' Resume scanning
            scanTimer.Start()
        End Try
    End Sub





    Private Sub ResumeScanning(ByVal sender As Object, ByVal e As EventArgs)
        pauseTimer.Stop()
        RemoveHandler pauseTimer.Tick, AddressOf ResumeScanning

        Try
            ' Decode QR code
            Dim decodedText As String = lblTitle.Text.Replace("QR Found! ", "").Trim()

            ' Split and trim safely
            Dim parts() As String = decodedText.Split(","c).Select(Function(p) p.Trim()).Where(Function(p) p <> "").ToArray()

            ' Debug: show what we got
            MsgBox("Decoded QR parts count: " & parts.Length & vbCrLf &
                   String.Join(vbCrLf, parts.Select(Function(p, i) "Part " & i & ": '" & p & "'")))

            ' Check if we actually have 3 parts
            If parts.Length < 3 Then
                MessageBox.Show("Invalid QR code format. Expected: username,password,role")
                scanTimer.Start()
                Exit Sub
            End If

            Dim username As String = parts(0)
            Dim password As String = parts(1)
            Dim role As String = parts(2)

            ' Connect to SQL Server
            Using con As New SqlConnection(connString)
                con.Open()

                Dim sql As String = "SELECT COUNT(*) FROM users WHERE username=@u AND password=@p AND role=@r"
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@u", username)
                    cmd.Parameters.AddWithValue("@p", password)
                    cmd.Parameters.AddWithValue("@r", role)

                    Dim count As Integer = CInt(cmd.ExecuteScalar())

                    If count > 0 Then
                        MessageBox.Show("Login successful! User: " & username & " | Role: " & role)
                        Me.Hide()
                        FrmDashboard.Show()
                        FrmDashboard.LoadDashboardData()
                    Else
                        MessageBox.Show("Invalid login credentials.")
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("DB Error: " & ex.Message)
        End Try

        scanTimer.Start()
    End Sub













    ' Stop Camera when closing
    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        If cam IsNot Nothing AndAlso cam.IsRunning Then
            cam.SignalToStop()
            cam.WaitForStop()
        End If
    End Sub

End Class
