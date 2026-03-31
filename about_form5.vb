
Public Class about_form5
    Public FullName As String

    Private Sub about_form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label5.Text = "welcome to our website," & FullName

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim i1 As New indoor_plants
        i1.FullName = Me.FullName
        i1.Show()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim i1 As New outdoor_plants
        i1.FullName = Me.FullName
        i1.Show()
    End Sub

    Private Sub Button3_MouseEnter(sender As Object, e As EventArgs) Handles Button3.MouseEnter
        Button3.BackColor = Color.White
        Button3.ForeColor = Color.DarkGreen
    End Sub

    Private Sub Button3_MouseLeave(sender As Object, e As EventArgs) Handles Button3.MouseLeave
        Button3.BackColor = Color.DarkGreen
        Button3.ForeColor = Color.White
    End Sub

    Private Sub Button4_MouseEnter(sender As Object, e As EventArgs) Handles Button4.MouseEnter
        Button4.BackColor = Color.DarkGreen
        Button4.ForeColor = Color.White
    End Sub

    Private Sub Button4_MouseLeave(sender As Object, e As EventArgs) Handles Button4.MouseLeave
        Button4.BackColor = Color.White
        Button4.ForeColor = Color.DarkGreen
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Me.Close()
    End Sub
End Class