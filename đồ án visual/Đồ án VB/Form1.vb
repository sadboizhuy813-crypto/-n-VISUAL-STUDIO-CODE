Imports System.Data.SqlClient
Public Class Form1
    Dim oconn As SqlConnection
    Private Sub laydulieu()
        Dim da As New SqlDataAdapter("select * from sinhvien", oconn)
        Dim dt As New DataTable
        da.Fill(dt)
        dtvsinhvien.DataSource = dt
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        oconn = New SqlConnection("Data Source=QUANGHUY\SQLEXPRESS05;Initial Catalog=QLSinhVien;Integrated Security=True")
        oconn.Open()
        If oconn.State = ConnectionState.Open Then
            MessageBox.Show("Ket noi thanh cong")
        Else
            MessageBox.Show("Loi ket noi")
        End If
        laydulieu()
    End Sub

    Private Sub btthem_Click(sender As Object, e As EventArgs) Handles btthem.Click
        txtmasv.Text = " "
        txthoten.Text = " "
        txtngaysinh.Text = " "
        txtgioitinh.Text = " "
        txtdiachi.Text = " "
        txtsdt.Text = " "
        txtemail.Text = " "
        txtmasv.Focus()
    End Sub

    Private Sub btluu_Click(sender As Object, e As EventArgs) Handles btluu.Click
        Dim dc As New SqlCommand
        Dim sql As String
        sql = "insert into sinhvien values(" + txtmasv.Text + ",'" + txthoten.Text + "'," + txtngaysinh.Text + "," + txtgioitinh.Text + "," + txtdiachi.Text + "," + txtsdt.Text + "," + txtemail.Text + ")"
        dc.Connection = oconn
        dc.CommandText = sql
        dc.CommandType = CommandType.Text
        If (dc.ExecuteNonQuery() > 0) Then
            MessageBox.Show("Cập nhật dữ liệu thành công")
            laydulieu()
        Else
            MessageBox.Show("Lỗi thêm dữ liệu")
        End If
    End Sub
End Class