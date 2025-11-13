Public Class GameForm
    Private paddle As Paddle
    Private ball As Ball
    Private bricks As List(Of Brick)
    Private levelMgr As LevelManager
    Private levelIndex As Integer = 0
    Private gameTimer As Timer
    Private leftDown As Boolean = False
    Private rightDown As Boolean = False
    Private playing As Boolean = False
    Private score As Integer = 0
    Private lives As Integer = 3
    Private ballSpeed As Single = 10.0F
    Private musicPlayer As System.Media.SoundPlayer
    Public Sub New()
        Me.DoubleBuffered = True
        Me.ClientSize = New Size(640, 480)
        Me.Text = "Breakout VB2008"
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer, True)
        InitializeComponent()
        ' Create objects
        paddle = New Paddle(280, 420, 160, 12)
        ball = New Ball(320, 400, 8)
        levelMgr = New LevelManager()
        bricks = levelMgr.CreateBricksFrom(levelIndex, 60, 20, 20, 40)
        ' Timer
        gameTimer = New Timer()
        gameTimer.Interval = 16
        AddHandler gameTimer.Tick, AddressOf GameTick
        gameTimer.Start()
        AddHandler Me.KeyDown, AddressOf GameForm_KeyDown
        AddHandler Me.KeyUp, AddressOf GameForm_KeyUp
        AddHandler Me.Paint, AddressOf GameForm_Paint
        ' Start music if available and in resources
        Try
            musicPlayer = New System.Media.SoundPlayer(My.Resources.bgmusic)
            musicPlayer.PlayLooping()
        Catch ex As Exception
            ' ignore if no music
        End Try
        ResetBallAndPaddle()
    End Sub
    Private Sub ResetBallAndPaddle()
        paddle.X = (Me.ClientSize.Width - paddle.Width) / 2
        paddle.Y = Me.ClientSize.Height - 60
        ball.Reset(paddle.X + paddle.Width / 2, paddle.Y - 10, ballSpeed)
    End Sub
    Private Sub GameTick(ByVal sender As Object, ByVal e As EventArgs)
        If Me.playing Then
            ' Input
            If leftDown Then paddle.MoveLeft()
            If rightDown Then paddle.MoveRight()
            paddle.Clamp(Me.ClientSize.Width)
            ' Update ball
            ball.Update()
            ' Collisions
            HandleCollisions()
            ' Check if ball fell
            If ball.Y - ball.Radius > Me.ClientSize.Height Then
                lives -= 1
                'PlaySfx(My.Resources.sfx_life_lost)
                If lives <= 0 Then
                    playing = False
                    ' Game over logic
                Else
                    ResetBallAndPaddle()
                End If
            End If
            ' Check level clear
            If bricks.FindIndex(Function(b) b.Alive) = -1 Then
                ' next level
                levelIndex += 1
                If levelIndex >= levelMgr.Levels.Count Then
                    ' win game
                    playing = False
                Else
                    bricks = levelMgr.CreateBricksFrom(levelIndex, 60, 20, 20, 40)
                    ResetBallAndPaddle()
                End If
            End If
        End If
        Me.Invalidate()
    End Sub
    Private Sub HandleCollisions()
        ' Ball vs walls
        If ball.X - ball.Radius <= 0 Then
            ball.X = ball.Radius
            ball.VX = Math.Abs(ball.VX)
            'PlaySfx(My.Resources.sfx_wall)
        ElseIf ball.X + ball.Radius >= Me.ClientSize.Width Then
            ball.X = Me.ClientSize.Width - ball.Radius
            ball.VX = -Math.Abs(ball.VX)
            PlaySfx(My.Resources.hitbrick)
        End If
        If ball.Y - ball.Radius <= 0 Then
            ball.Y = ball.Radius
            ball.VY = Math.Abs(ball.VY)
            PlaySfx(My.Resources.hitbrick)
        End If
        ' Ball vs paddle
        If ball.Bounds.IntersectsWith(paddle.Bounds) Then
            ball.Y = paddle.Y - ball.Radius - 1
            ball.VY = -Math.Abs(ball.VY)
            ' angle control
            Dim hitPos = (ball.X - (paddle.X + paddle.Width / 2)) / (paddle.Width / 2)
            ball.VX = ballSpeed * hitPos
            PlaySfx(My.Resources.hitpaddle)
        End If
        ' Ball vs bricks
        For Each br In bricks
            If br.Alive AndAlso ball.Bounds.IntersectsWith(br.Bounds) Then
                ' Simple response: reverse Y
                br.Hit()
                If Not br.Alive Then score += 100
                ball.VY = -ball.VY
                PlaySfx(My.Resources.hitbrick)
                Exit For
            End If
        Next
    End Sub
    Private Sub PlaySfx(ByVal wavObj As Object)
        Try
            Dim sp As New System.Media.SoundPlayer(CType(wavObj, System.IO.Stream))
            sp.Play()
        Catch ex As Exception
            ' ignore
        End Try
    End Sub
    Private Sub GameForm_Paint(ByVal sender As Object, ByVal e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Color.LightSkyBlue)
        ' Draw paddle/ball/bricks
        paddle.Draw(g)
        ball.Draw(g)
        For Each b In bricks
            b.Draw(g)
        Next
        ' UI
        g.DrawString("Score: " & score.ToString(), SystemFonts.DefaultFont, Brushes.Black, 8, 8)
        g.DrawString("Lives: " & lives.ToString(), SystemFonts.DefaultFont, Brushes.Black, 540, 8)
        g.DrawString("Level: " & (levelIndex + 1).ToString(), SystemFonts.DefaultFont, Brushes.Black, 280, 8)
        If Not playing Then
            Dim s As String = "Press ENTER to start"
            Dim sf = New StringFormat()
            sf.Alignment = StringAlignment.Center
            sf.LineAlignment = StringAlignment.Center
            g.DrawString(s, New Font("Arial", 16, FontStyle.Bold), Brushes.Black, New RectangleF(0, 0, Me.ClientSize.Width, Me.ClientSize.Height), sf)
        End If
    End Sub
    Private Sub GameForm_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
        If e.KeyCode = Keys.Left Then leftDown = True
        If e.KeyCode = Keys.Right Then rightDown = True
        If e.KeyCode = Keys.Enter Then playing = True
        If e.KeyCode = Keys.Space Then
            ' launch ball if not moving
            If Not playing Then playing = True
        End If
        If e.KeyCode = Keys.P Then playing = Not playing
    End Sub
    Private Sub GameForm_KeyUp(ByVal sender As Object, ByVal e As KeyEventArgs)
        If e.KeyCode = Keys.Left Then leftDown = False
        If e.KeyCode = Keys.Right Then rightDown = False
    End Sub
End Class
