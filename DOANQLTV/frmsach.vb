Imports Microsoft.Data.SqlClient
Module DBConnect
    Public conn As SqlConnection

    Public Sub KetNoi()
        Dim str As String = "Data Source=DESKTOP-JGL8J35\SQLSERVER;Initial Catalog=QLTV;Integrated Security=True;TrustServerCertificate=True"

        conn = New SqlConnection(str)
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
        Catch ex As Exception
            MsgBox("Lỗi kết nối: " & ex.Message)
        End Try
    End Sub
End Module

Public Class frmsach
    Dim da As SqlDataAdapter
    Dim dt As DataTable
    Dim cmd As SqlCommand
    Private Sub HienThi()
        KetNoi()
        da = New SqlDataAdapter("SELECT * FROM Sach", conn)
        dt = New DataTable()
        da.Fill(dt)
        dgvSach.DataSource = dt
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        HienThi()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        KetNoi()
        Dim sql As String = "INSERT INTO Sach VALUES(@MaSach,@TenSach,@TacGia,@NamXB,@MaTL)"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text)
        cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text)
        cmd.Parameters.AddWithValue("@TacGia", txtTacGia.Text)
        cmd.Parameters.AddWithValue("@NamXB", txtNamXB.Text)
        cmd.Parameters.AddWithValue("@MaTL", txtMaTL.Text)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        KetNoi()
        Dim sql As String = "UPDATE Sach SET TenSach=@TenSach, TacGia=@TacGia, NamXB=@NamXB, MaTL=@MaTL WHERE MaSach=@MaSach"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text)
        cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text)
        cmd.Parameters.AddWithValue("@TacGia", txtTacGia.Text)
        cmd.Parameters.AddWithValue("@NamXB", txtNamXB.Text)
        cmd.Parameters.AddWithValue("@MaTL", txtMaTL.Text)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        KetNoi()
        Dim sql As String = "DELETE FROM Sach WHERE MaSach=@MaSach"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnTim_Click(sender As Object, e As EventArgs) Handles btnTim.Click
        KetNoi()
        da = New SqlDataAdapter("SELECT * FROM Sach WHERE TenSach LIKE N'%" & txtTim.Text & "%'", conn)
        dt = New DataTable
        da.Fill(dt)
        dgvSach.DataSource = dt
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        End
    End Sub

    Private Sub chuyenform_Click(sender As Object, e As EventArgs) Handles chuyenform.Click
        frmDocGia.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmPhieuMuon.Show()
    End Sub
End Class
