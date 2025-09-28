<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDocGia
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
        btnThoat = New Button()
        dgvDocGia = New DataGridView()
        btnXoa = New Button()
        btnSua = New Button()
        btnThem = New Button()
        txtSoDT = New TextBox()
        txtDiaChi = New TextBox()
        txtHoTen = New TextBox()
        txtmaDG = New TextBox()
        lblMaTL = New Label()
        lblNamXB = New Label()
        lblTacGia = New Label()
        lblMaDG = New Label()
        dtpNgaySinh = New DateTimePicker()
        lblhoten = New Label()
        txtTim = New TextBox()
        lblTim = New Label()
        btnTim = New Button()
        CType(dgvDocGia, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnThoat
        ' 
        btnThoat.Location = New Point(550, 363)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(94, 29)
        btnThoat.TabIndex = 53
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' dgvDocGia
        ' 
        dgvDocGia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDocGia.Location = New Point(12, 12)
        dgvDocGia.Name = "dgvDocGia"
        dgvDocGia.RowHeadersWidth = 51
        dgvDocGia.Size = New Size(888, 202)
        dgvDocGia.TabIndex = 52
        ' 
        ' btnXoa
        ' 
        btnXoa.Location = New Point(550, 293)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(94, 29)
        btnXoa.TabIndex = 48
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Location = New Point(550, 258)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(94, 29)
        btnSua.TabIndex = 47
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnThem
        ' 
        btnThem.Location = New Point(550, 223)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(94, 29)
        btnThem.TabIndex = 46
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' txtSoDT
        ' 
        txtSoDT.Location = New Point(171, 385)
        txtSoDT.Name = "txtSoDT"
        txtSoDT.Size = New Size(329, 27)
        txtSoDT.TabIndex = 45
        ' 
        ' txtDiaChi
        ' 
        txtDiaChi.Location = New Point(170, 352)
        txtDiaChi.Name = "txtDiaChi"
        txtDiaChi.Size = New Size(329, 27)
        txtDiaChi.TabIndex = 44
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Location = New Point(171, 286)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(329, 27)
        txtHoTen.TabIndex = 42
        ' 
        ' txtmaDG
        ' 
        txtmaDG.Location = New Point(171, 253)
        txtmaDG.Name = "txtmaDG"
        txtmaDG.Size = New Size(329, 27)
        txtmaDG.TabIndex = 41
        ' 
        ' lblMaTL
        ' 
        lblMaTL.AutoSize = True
        lblMaTL.Location = New Point(62, 388)
        lblMaTL.Name = "lblMaTL"
        lblMaTL.Size = New Size(102, 20)
        lblMaTL.TabIndex = 40
        lblMaTL.Text = "Số Điện Thoại"
        ' 
        ' lblNamXB
        ' 
        lblNamXB.AutoSize = True
        lblNamXB.Location = New Point(62, 355)
        lblNamXB.Name = "lblNamXB"
        lblNamXB.Size = New Size(57, 20)
        lblNamXB.TabIndex = 39
        lblNamXB.Text = "Địa Chỉ"
        ' 
        ' lblTacGia
        ' 
        lblTacGia.AutoSize = True
        lblTacGia.Location = New Point(62, 322)
        lblTacGia.Name = "lblTacGia"
        lblTacGia.Size = New Size(74, 20)
        lblTacGia.TabIndex = 38
        lblTacGia.Text = "Ngày sinh"
        ' 
        ' lblMaDG
        ' 
        lblMaDG.AutoSize = True
        lblMaDG.Location = New Point(62, 256)
        lblMaDG.Name = "lblMaDG"
        lblMaDG.Size = New Size(87, 20)
        lblMaDG.TabIndex = 36
        lblMaDG.Text = "Mã Độc Giả"
        ' 
        ' dtpNgaySinh
        ' 
        dtpNgaySinh.Location = New Point(171, 319)
        dtpNgaySinh.Name = "dtpNgaySinh"
        dtpNgaySinh.Size = New Size(250, 27)
        dtpNgaySinh.TabIndex = 54
        ' 
        ' lblhoten
        ' 
        lblhoten.AutoSize = True
        lblhoten.Location = New Point(62, 289)
        lblhoten.Name = "lblhoten"
        lblhoten.Size = New Size(56, 20)
        lblhoten.TabIndex = 55
        lblhoten.Text = "Họ Tên"
        ' 
        ' txtTim
        ' 
        txtTim.Location = New Point(171, 220)
        txtTim.Name = "txtTim"
        txtTim.Size = New Size(329, 27)
        txtTim.TabIndex = 58
        ' 
        ' lblTim
        ' 
        lblTim.AutoSize = True
        lblTim.Location = New Point(62, 223)
        lblTim.Name = "lblTim"
        lblTim.Size = New Size(69, 20)
        lblTim.TabIndex = 57
        lblTim.Text = "Tìm Sách"
        ' 
        ' btnTim
        ' 
        btnTim.Location = New Point(550, 328)
        btnTim.Name = "btnTim"
        btnTim.Size = New Size(94, 29)
        btnTim.TabIndex = 56
        btnTim.Text = "Tìm"
        btnTim.UseVisualStyleBackColor = True
        ' 
        ' frmDocGia
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(979, 564)
        Controls.Add(txtTim)
        Controls.Add(lblTim)
        Controls.Add(btnTim)
        Controls.Add(lblhoten)
        Controls.Add(dtpNgaySinh)
        Controls.Add(btnThoat)
        Controls.Add(dgvDocGia)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(txtSoDT)
        Controls.Add(txtDiaChi)
        Controls.Add(txtHoTen)
        Controls.Add(txtmaDG)
        Controls.Add(lblMaTL)
        Controls.Add(lblNamXB)
        Controls.Add(lblTacGia)
        Controls.Add(lblMaDG)
        Name = "frmDocGia"
        Text = "ĐỘC GIẢ"
        CType(dgvDocGia, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnThoat As Button
    Friend WithEvents dgvDocGia As DataGridView
    Friend WithEvents txtTim As TextBox
    Friend WithEvents lblTim As Label
    Friend WithEvents btnTim As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents txtSoDT As TextBox
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents txtmaDG As TextBox
    Friend WithEvents lblMaTL As Label
    Friend WithEvents lblNamXB As Label
    Friend WithEvents lblTacGia As Label
    Friend WithEvents lblTenSach As Label
    Friend WithEvents lblMaDG As Label
    Friend WithEvents dtpNgaySinh As DateTimePicker
    Friend WithEvents lblhoten As Label
End Class
