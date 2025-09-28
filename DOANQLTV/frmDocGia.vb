Imports Microsoft.Data.SqlClient
Public Class frmDocGia
    Dim da As SqlDataAdapter
    Dim dt As DataTable
    Dim cmd As SqlCommand
    Private Sub HienThi()
        KetNoi()
        da = New SqlDataAdapter("SELECT * FROM DocGia", conn)
        dt = New DataTable()
        da.Fill(dt)
        dgvDocGia.DataSource = dt
    End Sub
    Private Sub frmDocGia_Load(sender As Object, e As EventArgs) Handles Me.Load
        HienThi()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        KetNoi()
        Dim sql As String = "INSERT INTO DocGia(MaDG, HoTen, NgaySinh, DiaChi, SoDT) VALUES(@MaDG,@HoTen,@NgaySinh,@DiaChi,@SoDT)"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaDG", txtMaDG.Text)
        cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
        cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
        cmd.Parameters.AddWithValue("@SoDT", txtSoDT.Text)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        KetNoi()
        Dim sql As String = "UPDATE DocGia SET HoTen=@HoTen, NgaySinh=@NgaySinh, DiaChi=@DiaChi, SoDT=@SoDT WHERE MaDG=@MaDG"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaDG", txtmaDG.Text)
        cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
        cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
        cmd.Parameters.AddWithValue("@SoDT", txtSoDT.Text)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        KetNoi()
        Dim sql As String = "DELETE FROM DocGia WHERE MaDG=@MaDG"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaDG", txtmaDG.Text)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    Private Sub btnTim_Click(sender As Object, e As EventArgs) Handles btnTim.Click
        KetNoi()
        da = New SqlDataAdapter("SELECT * FROM DocGia WHERE HoTen LIKE N'%" & txtTim.Text & "%'", conn)
        dt = New DataTable()
        da.Fill(dt)
        dgvDocGia.DataSource = dt
    End Sub

    Private Sub chuyenform_Click(sender As Object, e As EventArgs)
        frmPhieuMuon.Show
    End Sub
End Class