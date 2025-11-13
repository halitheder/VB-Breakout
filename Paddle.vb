Imports System.Drawing
Public Class Paddle

    Private _x As Single
    Public Property X() As Single
        Get
            Return _x
        End Get
        Set(ByVal value As Single)
            _x = value
        End Set
    End Property

    Private _y As Single
    Public Property Y() As Single
        Get
            Return _y
        End Get
        Set(ByVal value As Single)
            _y = value
        End Set
    End Property


    Private _width As Integer
    Public Property Width() As Integer
        Get
            Return _width
        End Get
        Set(ByVal value As Integer)
            _width = value
        End Set
    End Property

    Private _height As Integer
    Public Property Height() As Integer
        Get
            Return _height
        End Get
        Set(ByVal value As Integer)
            _height = value
        End Set
    End Property

    Private _speed As Single = 8.0F
    Public Property Speed() As Single
        Get
            Return _speed
        End Get
        Set(ByVal value As Single)
            _speed = value
        End Set
    End Property

    Public Sub New(ByVal x As Single, ByVal y As Single, ByVal width As Integer, ByVal height As Integer)
        Me.X = x
        Me.Y = y
        Me.Width = width
        Me.Height = height
    End Sub

    Public ReadOnly Property Bounds() As RectangleF
        Get
            Return New RectangleF(Me.X, Me.Y, Me.Width, Me.Height)
        End Get
    End Property

    Public Sub MoveLeft()
        Me.X -= Speed
    End Sub
    Public Sub MoveRight()
        Me.X += Speed
    End Sub
    Public Sub Draw(ByVal g As Graphics)
        g.FillRectangle(Brushes.DarkBlue, Me.Bounds)
        g.DrawRectangle(Pens.Black, Me.X, Me.Y, Me.Width, Me.Height)

    End Sub

    Public Sub Clamp(ByVal screenWidth As Integer)
        If Me.X < 0 Then Me.X = 0
        If Me.X + Me.Width > screenWidth Then Me.X = screenWidth - Me.Width
    End Sub

End Class
