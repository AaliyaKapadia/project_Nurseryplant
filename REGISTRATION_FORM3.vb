
Imports System.Data.OleDb
Public Class REGISTRATION_FORM3
    Dim cn As OleDbConnection
    Dim cmd As OleDbCommand
    Private Sub registration_form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        ' Full Name validation
        If TextBox1.Text = "" Then
            ErrorProvider1.SetError(TextBox2, "Please enter id")
            TextBox2.Focus()
            Exit Sub
        End If

        If IsNumeric(TextBox1.Text) Then
            ErrorProvider1.SetError(TextBox1, "Please enter ONLY Number")
            TextBox2.Focus()
            Exit Sub
        End If

        ' Full Name validation
        If TextBox2.Text = "" Then
            ErrorProvider1.SetError(TextBox2, "Please enter full name")
            TextBox2.Focus()
            Exit Sub
        End If

        ' email
        If TextBox3.Text = "" Then
            ErrorProvider1.SetError(TextBox3, "Please enter a email")
            TextBox3.Focus()
            Exit Sub
        End If

        ' Password validation
        If TextBox4.Text = "" Then
            ErrorProvider1.SetError(TextBox4, "Please enter password")
            Exit Sub
        End If

        If TextBox5.Text = "" Then
            ErrorProvider1.SetError(TextBox5, "enter confirm password")
            Exit Sub

        End If

        ' Password match check
        If TextBox4.Text <> TextBox5.Text Then
            MessageBox.Show("Password mismatch")
            TextBox5.Clear()
            TextBox5.Focus()
            Exit Sub
        End If

        ' Preferences validation
        Dim pref As String = ""

        If CheckBox1.Checked Then
            pref = pref & "Indoor Plant "
        End If

        If CheckBox2.Checked Then
            pref = pref & "Outdoor Plant "
        End If

        If pref = "" Then
            MessageBox.Show("Select preferences")
            Exit Sub
        End If
        Try
            cmd = New OleDbCommand("insert into plant_record values(@Id,@FullName,@Email,@Password,@preferences)", cn)
            cn.Open()
            cmd.Parameters.AddWithValue("@Id", TextBox1.Text)
            cmd.Parameters.AddWithValue("@FullName", TextBox2.Text)
            cmd.Parameters.AddWithValue("@Email", TextBox3.Text)
            cmd.Parameters.AddWithValue("@Password", TextBox4.Text)
            cmd.Parameters.AddWithValue("@preferences", pref)
            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
        ' Success message
        MessageBox.Show("Form registration successfully!")

        Dim l1 As New login_Form4
        l1.Show()

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()

        ' CheckBoxes clear
        CheckBox1.Checked = False
        CheckBox2.Checked = False

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If TextBox4.UseSystemPasswordChar = True Then
            TextBox4.UseSystemPasswordChar = False
        Else
            TextBox4.UseSystemPasswordChar = True
        End If

    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Dim b1 As New home1
        b1.Show()
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Dim l1 As New login_Form4
        l1.Show()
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


    Private Sub Button4_Click(sender As Object, e As EventArgs)
        Dim a As New about_form5
        a.Show()

    End Sub

    Private Sub LinkLabel2_LinkClicked_1(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Dim b1 As New home1
        b1.Show()

    End Sub
    Private Sub LinkLabel1_LinkClicked_1(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim ab As New login_Form4
        ab.Show()

    End Sub


End Class