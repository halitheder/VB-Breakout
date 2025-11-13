Public Class Ball
    Private _x As Single
    Public Property X() As Single
        Get
            Return _x
        End Get
        Set(ByVal value As Single)
            _x = value
        End Set
    End Property

    Private _yp As Single
    Public Property Y() As Single
        Get
            Return _yp
        End Get
        Set(ByVal value As Single)
            _yp = value
        End Set
    End Property


    Private _vx As Single
    Public Property VX() As Single
        Get
            Return _vx
        End Get
        Set(ByVal value As Single)
            _vx = value
        End Set
    End Property

    Private _vy As Single
    Public Property VY() As Single
        Get
            Return _vy
        End Get
        Set(ByVal value As Single)
            _vy = value
        End Set
    End Property


    Private _radius As Integer = 8
    Public Property Radius() As Integer
        Get
            Return _radius
        End Get
        Set(ByVal value As Integer)
            _radius = value
        End Set
    End Property

    Public Sub New(ByVal x As Single, ByVal y As Single, ByVal radius As Integer)
        Me.X = x
        Me.Y = y
        Me.Radius = radius

    End Sub

    Public ReadOnly Property Bounds() As RectangleF
        Get
            Return New RectangleF(Me.X - Radius, Me.Y - Radius, 2 * Me.Radius, 2 * Me.Radius)
        End Get
    End Property

    Public Sub Update()
        Me.X += Me.VX
        Me.Y += Me.VY
    End Sub
    Public Sub Draw(ByVal g As Graphics)
        g.FillEllipse(Brushes.OrangeRed, Me.Bounds)
        g.DrawEllipse(Pens.Black, Me.Bounds)
    End Sub
    Public Sub Reset(ByVal x As Single, ByVal y As Single, ByVal speed As Single)
        Me.X = x
        Me.Y = y
        ' launch angle: slightly upward
        Me.VX = speed * Math.Cos(-Math.PI / 4)
        Me.VY = -Math.Abs(speed * Math.Sin(Math.PI / 4))
    End Sub

End Class
