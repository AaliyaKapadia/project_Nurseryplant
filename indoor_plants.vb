Imports System.Data.OleDb
Public Class indoor_plants
    Public Shared Cart As New DataTable
    Public FullName As String
    Dim cn As OleDbConnection
    Dim cmd As OleDbCommand
    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Me.Close()
    End Sub
    Sub addtocart(name As String, price As Integer)
        Dim found As Boolean = False
        For Each row As DataRow In Cart.Rows
            If row("plants").ToString() = name Then
                row("qty") += 1
                found = True
                Exit For
            End If
        Next
        If Not found Then
            Cart.Rows.Add(name, price, 1)
        End If
        Dim p1 As New contact_form
        p1.Show()

    End Sub

    Private Sub indoor_plants_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Admin\Documents\Database13.accdb")
        cn.Open()

        cn.Close()

        Cart.Columns.Add("plants")
        Cart.Columns.Add("price", GetType(Integer))
        Cart.Columns.Add("qty", GetType(Integer))


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        addtocart("snake plant", 800.0)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        addtocart("money  plant", 400.0)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        addtocart("Lucky Bamboo", 500.0)
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        addtocart("kyari plant", 300.0)
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        addtocart("Areca plant", 1500)
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        addtocart("Peace Lily", 900.0)
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        addtocart("African plant", 600.0)
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        addtocart("aleo veera", 439.0)
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        buynow("Snake plant", "800")

    End Sub
    Private Sub buynow(plantname As String, price As String)
        Try
            cmd = New OleDbCommand("insert into orders values(@FullName,@plantname,@price)", cn)
            cn.Open()
            cmd.Parameters.AddWithValue("@FullName", FullName)
            cmd.Parameters.AddWithValue("@plantname", plantname)
            cmd.Parameters.AddWithValue("@price", price)
            cmd.ExecuteNonQuery()
            cn.Close()
            MessageBox.Show("order done")
            Dim f As New cont_form
            f.Show()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        buynow("money plant", "400")
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        buynow("Lucky plant", "699")
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        buynow("Kyari plant", "300")
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        buynow("Areca plant", "1500")
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        buynow("peaceLily", "900")
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        buynow("African Plant", "600")
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        buynow("Aloeveera Plant", "439")
    End Sub
End Class