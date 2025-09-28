<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPhieuMuon
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        txtTim = New TextBox()
        lblTim = New Label()
        btnTim = New Button()
        lblhoten = New Label()
        dtpMuon = New DateTimePicker()
        btnThoat = New Button()
        dgvPhieuMuon = New DataGridView()
        btnXoa = New Button()
        btnSua = New Button()
        btnThem = New Button()
        txtmaDG = New TextBox()
        txtmaPM = New TextBox()
        lblNamXB = New Label()
        lblTacGia = New Label()
        lblMaPhieuMuon = New Label()
        dtpTra = New DateTimePicker()
        CType(dgvPhieuMuon, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtTim
        ' 
        txtTim.Location = New Point(180, 220)
        txtTim.Name = "txtTim"
        txtTim.Size = New Size(329, 27)
        txtTim.TabIndex = 76
        ' 
        ' lblTim
        ' 
        lblTim.AutoSize = True
        lblTim.Location = New Point(61, 223)
        lblTim.Name = "lblTim"
        lblTim.Size = New Size(69, 20)
        lblTim.TabIndex = 75
        lblTim.Text = "Tìm Sách"
        ' 
        ' btnTim
        ' 
        btnTim.Location = New Point(567, 328)
        btnTim.Name = "btnTim"
        btnTim.Size = New Size(94, 29)
        btnTim.TabIndex = 74
        btnTim.Text = "Tìm"
        btnTim.UseVisualStyleBackColor = True
        ' 
        ' lblhoten
        ' 
        lblhoten.AutoSize = True
        lblhoten.Location = New Point(61, 289)
        lblhoten.Name = "lblhoten"
        lblhoten.Size = New Size(62, 20)
        lblhoten.TabIndex = 73
        lblhoten.Text = "Độc Giả"
        ' 
        ' dtpMuon
        ' 
        dtpMuon.Location = New Point(180, 319)
        dtpMuon.Name = "dtpMuon"
        dtpMuon.Size = New Size(250, 27)
        dtpMuon.TabIndex = 72
        ' 
        ' btnThoat
        ' 
        btnThoat.Location = New Point(567, 363)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(94, 29)
        btnThoat.TabIndex = 71
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' dgvPhieuMuon
        ' 
        dgvPhieuMuon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPhieuMuon.Location = New Point(21, 12)
        dgvPhieuMuon.Name = "dgvPhieuMuon"
        dgvPhieuMuon.RowHeadersWidth = 51
        dgvPhieuMuon.Size = New Size(888, 202)
        dgvPhieuMuon.TabIndex = 70
        ' 
        ' btnXoa
        ' 
        btnXoa.Location = New Point(567, 293)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(94, 29)
        btnXoa.TabIndex = 69
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Location = New Point(567, 258)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(94, 29)
        btnSua.TabIndex = 68
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnThem
        ' 
        btnThem.Location = New Point(567, 223)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(94, 29)
        btnThem.TabIndex = 67
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' txtmaDG
        ' 
        txtmaDG.Location = New Point(180, 286)
        txtmaDG.Name = "txtmaDG"
        txtmaDG.Size = New Size(329, 27)
        txtmaDG.TabIndex = 64
        ' 
        ' txtmaPM
        ' 
        txtmaPM.Location = New Point(180, 253)
        txtmaPM.Name = "txtmaPM"
        txtmaPM.Size = New Size(329, 27)
        txtmaPM.TabIndex = 63
        ' 
        ' lblNamXB
        ' 
        lblNamXB.AutoSize = True
        lblNamXB.Location = New Point(61, 355)
        lblNamXB.Name = "lblNamXB"
        lblNamXB.Size = New Size(68, 20)
        lblNamXB.TabIndex = 61
        lblNamXB.Text = "Ngày Trả"
        ' 
        ' lblTacGia
        ' 
        lblTacGia.AutoSize = True
        lblTacGia.Location = New Point(61, 322)
        lblTacGia.Name = "lblTacGia"
        lblTacGia.Size = New Size(87, 20)
        lblTacGia.TabIndex = 60
        lblTacGia.Text = "Ngày Mượn"
        ' 
        ' lblMaPhieuMuon
        ' 
        lblMaPhieuMuon.AutoSize = True
        lblMaPhieuMuon.Location = New Point(61, 256)
        lblMaPhieuMuon.Name = "lblMaPhieuMuon"
        lblMaPhieuMuon.Size = New Size(113, 20)
        lblMaPhieuMuon.TabIndex = 59
        lblMaPhieuMuon.Text = "Mã Phiếu Mượn"
        ' 
        ' dtpTra
        ' 
        dtpTra.Location = New Point(180, 355)
        dtpTra.Name = "dtpTra"
        dtpTra.Size = New Size(250, 27)
        dtpTra.TabIndex = 77
        ' 
        ' frmPhieuMuon
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(960, 537)
        Controls.Add(dtpTra)
        Controls.Add(txtTim)
        Controls.Add(lblTim)
        Controls.Add(btnTim)
        Controls.Add(lblhoten)
        Controls.Add(dtpMuon)
        Controls.Add(btnThoat)
        Controls.Add(dgvPhieuMuon)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(txtmaDG)
        Controls.Add(txtmaPM)
        Controls.Add(lblNamXB)
        Controls.Add(lblTacGia)
        Controls.Add(lblMaPhieuMuon)
        Name = "frmPhieuMuon"
        Text = "Phiếu Mượn"
        CType(dgvPhieuMuon, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtTim As TextBox
    Friend WithEvents lblTim As Label
    Friend WithEvents btnTim As Button
    Friend WithEvents lblhoten As Label
    Friend WithEvents dtpMuon As DateTimePicker
    Friend WithEvents btnThoat As Button
    Friend WithEvents dgvPhieuMuon As DataGridView
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents txtmaDG As TextBox
    Friend WithEvents txtmaPM As TextBox
    Friend WithEvents lblNamXB As Label
    Friend WithEvents lblTacGia As Label
    Friend WithEvents lblMaPhieuMuon As Label
    Friend WithEvents dtpTra As DateTimePicker
End Class
