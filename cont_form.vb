Imports System.Data.OleDb

Public Class cont_form
    Dim da As OleDbDataAdapter
    Dim cn As OleDbConnection
    Public FullName As String
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub cont_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Admin\Documents\Database13.accdb")
        cn.Open()
        ' Dim cmd As New OleDbCommand("delete from orders", cn)
        'cmd.ExecuteNonQuery()


        da = New OleDbDataAdapter("select *from orders", cn)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        cn.Close()


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Then
            MessageBox.Show("enter detail")
        Else
            MessageBox.Show("your message successfully send!")
            TextBox1.Clear()
            TextBox2.Clear()
            TextBox3.Clear()

        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        DataGridView1.DataSource = Nothing
        DataGridView1.Rows.Clear()

    End Sub
End Class