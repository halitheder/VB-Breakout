Public Class LevelManager
    Public Levels As New List(Of Integer(,))
    Public Sub New()
        ' Add 10 levels
        Levels.Add(Level1())
        Levels.Add(Level2())
        ' ... up to Level10
    End Sub
    Private Function Level1() As Integer(,)
        ' Simple single row
        Dim arr(4, 9) As Integer
        For r As Integer = 0 To 4
            For c As Integer = 0 To 9
                arr(r, c) = 1
            Next
        Next
        Return arr
    End Function
    Private Function Level2() As Integer(,)
        Dim arr(5, 9) As Integer
        For r As Integer = 0 To 5
            For c As Integer = 0 To 9
                arr(r, c) = If((r + c) Mod 2 = 0, 1, 0)
            Next
        Next
        Return arr
    End Function
    ' Define Level3..Level10 similarly with increasing difficulty
    Public Function CreateBricksFrom(ByVal levelIndex As Integer, ByVal brickWidth As Integer, ByVal brickHeight As Integer, ByVal offsetX As Integer, ByVal offsetY As Integer) As List(Of Brick)
        Dim bricks As New List(Of Brick)
        Dim arr = Levels(levelIndex)
        Dim rows = arr.GetLength(0)
        Dim cols = arr.GetLength(1)
        For r As Integer = 0 To rows - 1
            For c As Integer = 0 To cols - 1
                Dim val = arr(r, c)
                If val > 0 Then
                    Dim hits = val
                    Dim x = offsetX + c * brickWidth
                    Dim y = offsetY + r * brickHeight
                    bricks.Add(New Brick(x, y, brickWidth - 2, brickHeight - 2, hits))
                End If
            Next
        Next
        Return bricks
    End Function
End Class
