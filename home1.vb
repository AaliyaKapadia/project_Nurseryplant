Public Class home1
    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click
        Dim h1 As New home1
        h1.Show()

    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click
        Dim h1 As New about_form5
        h1.Show()
    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click
        Dim h1 As New contact_form
        h1.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim h1 As New REGISTRATION_FORM3
        h1.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim h1 As New login_Form4
        h1.Show()
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Me.Close()
    End Sub
End Class