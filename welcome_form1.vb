Public Class welcome_form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Timer1.Start()
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If ProgressBar1.Value < 100 Then
            ProgressBar1.Value += 1
            Label3.Text = ProgressBar1.Value & "%"
        Else
            Timer1.Stop()
            Dim F1 As New home1
            F1.Show()


        End If
    End Sub
End Class