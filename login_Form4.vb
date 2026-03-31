Imports System.Data.OleDb
Public Class login_Form4

    Dim cn As OleDbConnection
    Dim cmd As OleDbCommand
    Private Sub login_Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            cn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Admin\Documents\Database12.accdb")
            cn.Open()

            cn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ErrorProvider1.Clear()

        If TextBox1.Text = "" Then
            ErrorProvider1.SetError(TextBox1, "please enter  username")
            TextBox1.Focus()

        ElseIf TextBox2.Text = "" Then

            ErrorProvider1.SetError(TextBox2, "please enter password")
            TextBox2.Focus()
        Else

            Try
                cmd = New OleDbCommand("select*from plant_record where FullName=@FullName and password=@password", cn)
                cn.Open()
                cmd.Parameters.AddWithValue("@FullName", TextBox1.Text)
                cmd.Parameters.AddWithValue("@password", TextBox2.Text)

                Dim dr As OleDbDataReader
                dr = cmd.ExecuteReader()

                If dr.HasRows Then
                    MessageBox.Show("Login Successfully")
                    'redirection 

                    Dim rm As New about_form5
                    rm.FullName = TextBox1.Text
                    rm.Show()

                Else
                    MessageBox.Show("Invalid Username or Password")
                End If

                cn.Close()


            Catch ex As Exception
                MessageBox.Show(ex.Message)

            End Try

        End If

    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

        If TextBox2.UseSystemPasswordChar = True Then
            TextBox2.UseSystemPasswordChar = False
        Else
            TextBox2.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim r1 As New REGISTRATION_FORM3
        r1.Show()
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Dim b1 As New home1
        b1.Show()
    End Sub
    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter
        Button1.BackColor = Color.DarkGreen
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.BackColor = Color.Lime
    End Sub

    Private Sub Button2_MouseEnter(sender As Object, e As EventArgs) Handles Button2.MouseEnter
        Button2.BackColor = Color.DarkGreen
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.BackColor = Color.Lime
    End Sub


End Class