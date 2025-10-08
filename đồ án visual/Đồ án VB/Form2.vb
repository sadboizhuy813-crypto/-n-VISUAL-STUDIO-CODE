Imports System.Data.SqlClient
Public Class Form2
    Dim oconn As SqlConnection
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        oconn = New SqlConnection("Data Source=QUANGHUY\SQLEXPRESS05;Initial Catalog=QLSinhVien;Integrated Security=True")
        oconn.Open()
        If oconn.State = ConnectionState.Open Then
            MessageBox.Show("Ket noi thanh cong")
        Else
            MessageBox.Show("Loi ket noi")
        End If
        Dim da As New SqlDataAdapter("select * from phonghoc", oconn)
        Dim dt As New DataTable
        da.Fill(dt)
        dtvsinhvien.DataSource = dt
    End Sub
End Class