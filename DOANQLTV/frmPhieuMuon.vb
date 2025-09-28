Imports Microsoft.Data.SqlClient
Public Class frmPhieuMuon
    Dim da As SqlDataAdapter
    Dim dt As DataTable
    Dim cmd As SqlCommand
    Private Sub HienThi()
        KetNoi()
        da = New SqlDataAdapter("SELECT * FROM DocGia", conn)
        dt = New DataTable()
        da.Fill(dt)
        dgvPhieuMuon.DataSource = dt
    End Sub

    Private Sub frmPhieuMuon_Load(sender As Object, e As EventArgs) Handles Me.Load
        HienThi()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        KetNoi()
        Dim sql As String = "INSERT INTO PhieuMuon(MaPM, MaDG, NgayMuon, NgayTra) VALUES(@MaPM,@MaDG,@NgayMuon,@NgayTra)"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaPM", txtmaPM.Text)
        cmd.Parameters.AddWithValue("@MaDG", txtmaDG.Text)
        cmd.Parameters.AddWithValue("@NgayMuon", dtpMuon.Value)
        cmd.Parameters.AddWithValue("@NgayTra", dtpTra.Value)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        KetNoi()
        Dim sql As String = "UPDATE PhieuMuon SET MaDG=@MaDG, NgayMuon=@NgayMuon, NgayTra=@NgayTra WHERE MaPM=@MaPM"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaPM", txtmaPM.Text)
        cmd.Parameters.AddWithValue("@MaDG", txtmaDG.Text)
        cmd.Parameters.AddWithValue("@NgayMuon", dtpMuon.Value)
        cmd.Parameters.AddWithValue("@NgayTra", dtpTra.Value)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        KetNoi()
        Dim sql As String = "DELETE FROM PhieuMuon WHERE MaPM=@MaPM"
        cmd = New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaPM", txtmaPM.Text)
        cmd.ExecuteNonQuery()
        HienThi()
    End Sub

    Private Sub btnTim_Click(sender As Object, e As EventArgs) Handles btnTim.Click
        KetNoi()
        da = New SqlDataAdapter("SELECT * FROM PhieuMuon WHERE MaDG LIKE N'%" & txtTim.Text & "%'", conn)
        dt = New DataTable()
        da.Fill(dt)
        dgvPhieuMuon.DataSource = dt
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class