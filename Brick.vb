Imports System.Drawing

Public Class Brick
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

    Private _alive As Boolean = True
    Public Property Alive() As Boolean
        Get
            Return _alive
        End Get
        Set(ByVal value As Boolean)
            _alive = value
        End Set
    End Property

    Private _hits As Integer = 4
    Public Property Hits() As Integer
        Get
            Return _hits
        End Get
        Set(ByVal value As Integer)
            _hits = value
        End Set
    End Property


    Public Sub New(ByVal x As Single, ByVal y As Single, ByVal width As Integer, ByVal height As Integer, ByVal hits As Integer)
        Me.X = x
        Me.Y = y
        Me.Width = width
        Me.Height = height
        Me.Hits = hits
        Me.Alive = True
    End Sub

    Public ReadOnly Property Bounds() As RectangleF
        Get
            Return New RectangleF(Me.X, Me.Y, Me.Width, Me.Height)
        End Get
    End Property

    Public Sub Hit()
        Me.Hits -= 1
        If Me.Hits <= 0 Then Me.Alive = False
    End Sub

    Public Sub Draw(ByVal g As Graphics)
        If Not Alive Then Return
        Dim rect = Me.Bounds
        g.FillRectangle(Brushes.Gold, rect)
        g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height)

        If Me.Hits >= 1 Then
            'g.DrawString(Me.Hits.ToString(), SystemFonts.DefaultFont, Brushes.Black, rect)
            g.DrawString(Me.Hits.ToString(), SystemFonts.DefaultFont, Brushes.Black, rect)
        End If
    End Sub

End Class
