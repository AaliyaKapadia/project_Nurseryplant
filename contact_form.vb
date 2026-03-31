Public Class contact_form
    Private Sub contact_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim total As Integer = 0

        '  Combine both carts into one DataTable
        Dim combinedCart As DataTable = outdoor_plants.Cart.Copy()
        combinedCart.Merge(indoor_plants.Cart)

        DataGridView1.DataSource = combinedCart

        ' Calculate total from combined cart
        For Each row As DataRow In combinedCart.Rows
            total += CInt(row("price")) * CInt(row("qty"))
        Next

        Label2.Text = "Total:" & total.ToString()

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
        DataGridView1.Refresh()

    End Sub
End Class