<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmsach
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnThoat = New Button()
        dgvSach = New DataGridView()
        txtTim = New TextBox()
        lblTim = New Label()
        btnTim = New Button()
        btnXoa = New Button()
        btnSua = New Button()
        btnThem = New Button()
        txtMaTL = New TextBox()
        txtNamXB = New TextBox()
        txtTacGia = New TextBox()
        txtTenSach = New TextBox()
        txtMaSach = New TextBox()
        lblMaTL = New Label()
        lblNamXB = New Label()
        lblTacGia = New Label()
        lblTenSach = New Label()
        lblMaSach = New Label()
        chuyenform = New Button()
        Button1 = New Button()
        CType(dgvSach, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnThoat
        ' 
        btnThoat.Location = New Point(560, 363)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(94, 29)
        btnThoat.TabIndex = 35
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' dgvSach
        ' 
        dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSach.Location = New Point(12, 12)
        dgvSach.Name = "dgvSach"
        dgvSach.RowHeadersWidth = 51
        dgvSach.Size = New Size(888, 202)
        dgvSach.TabIndex = 34
        ' 
        ' txtTim
        ' 
        txtTim.Location = New Point(171, 220)
        txtTim.Name = "txtTim"
        txtTim.Size = New Size(329, 27)
        txtTim.TabIndex = 33
        ' 
        ' lblTim
        ' 
        lblTim.AutoSize = True
        lblTim.Location = New Point(62, 223)
        lblTim.Name = "lblTim"
        lblTim.Size = New Size(69, 20)
        lblTim.TabIndex = 32
        lblTim.Text = "Tìm Sách"
        ' 
        ' btnTim
        ' 
        btnTim.Location = New Point(560, 328)
        btnTim.Name = "btnTim"
        btnTim.Size = New Size(94, 29)
        btnTim.TabIndex = 31
        btnTim.Text = "Tìm"
        btnTim.UseVisualStyleBackColor = True
        ' 
        ' btnXoa
        ' 
        btnXoa.Location = New Point(560, 293)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(94, 29)
        btnXoa.TabIndex = 30
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Location = New Point(560, 258)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(94, 29)
        btnSua.TabIndex = 29
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnThem
        ' 
        btnThem.Location = New Point(560, 223)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(94, 29)
        btnThem.TabIndex = 28
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' txtMaTL
        ' 
        txtMaTL.Location = New Point(171, 385)
        txtMaTL.Name = "txtMaTL"
        txtMaTL.Size = New Size(329, 27)
        txtMaTL.TabIndex = 27
        ' 
        ' txtNamXB
        ' 
        txtNamXB.Location = New Point(170, 352)
        txtNamXB.Name = "txtNamXB"
        txtNamXB.Size = New Size(329, 27)
        txtNamXB.TabIndex = 26
        ' 
        ' txtTacGia
        ' 
        txtTacGia.Location = New Point(171, 319)
        txtTacGia.Name = "txtTacGia"
        txtTacGia.Size = New Size(329, 27)
        txtTacGia.TabIndex = 25
        ' 
        ' txtTenSach
        ' 
        txtTenSach.Location = New Point(171, 286)
        txtTenSach.Name = "txtTenSach"
        txtTenSach.Size = New Size(329, 27)
        txtTenSach.TabIndex = 24
        ' 
        ' txtMaSach
        ' 
        txtMaSach.Location = New Point(171, 253)
        txtMaSach.Name = "txtMaSach"
        txtMaSach.Size = New Size(329, 27)
        txtMaSach.TabIndex = 23
        ' 
        ' lblMaTL
        ' 
        lblMaTL.AutoSize = True
        lblMaTL.Location = New Point(62, 388)
        lblMaTL.Name = "lblMaTL"
        lblMaTL.Size = New Size(49, 20)
        lblMaTL.TabIndex = 22
        lblMaTL.Text = "Mã TL"
        ' 
        ' lblNamXB
        ' 
        lblNamXB.AutoSize = True
        lblNamXB.Location = New Point(62, 355)
        lblNamXB.Name = "lblNamXB"
        lblNamXB.Size = New Size(102, 20)
        lblNamXB.TabIndex = 21
        lblNamXB.Text = "Năm xuất bản"
        ' 
        ' lblTacGia
        ' 
        lblTacGia.AutoSize = True
        lblTacGia.Location = New Point(62, 322)
        lblTacGia.Name = "lblTacGia"
        lblTacGia.Size = New Size(55, 20)
        lblTacGia.TabIndex = 20
        lblTacGia.Text = "Tác giả"
        ' 
        ' lblTenSach
        ' 
        lblTenSach.AutoSize = True
        lblTenSach.Location = New Point(60, 289)
        lblTenSach.Name = "lblTenSach"
        lblTenSach.Size = New Size(67, 20)
        lblTenSach.TabIndex = 19
        lblTenSach.Text = "Tên Sách"
        ' 
        ' lblMaSach
        ' 
        lblMaSach.AutoSize = True
        lblMaSach.Location = New Point(62, 256)
        lblMaSach.Name = "lblMaSach"
        lblMaSach.Size = New Size(65, 20)
        lblMaSach.TabIndex = 18
        lblMaSach.Text = "Mã Sách"
        ' 
        ' chuyenform
        ' 
        chuyenform.Location = New Point(758, 457)
        chuyenform.Name = "chuyenform"
        chuyenform.Size = New Size(191, 29)
        chuyenform.TabIndex = 36
        chuyenform.Text = "Chuyển sang Độc giả"
        chuyenform.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(758, 422)
        Button1.Name = "Button1"
        Button1.Size = New Size(191, 29)
        Button1.TabIndex = 37
        Button1.Text = "Chuyển sang Phiếu Mượn"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' frmsach
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(961, 498)
        Controls.Add(Button1)
        Controls.Add(chuyenform)
        Controls.Add(btnThoat)
        Controls.Add(dgvSach)
        Controls.Add(txtTim)
        Controls.Add(lblTim)
        Controls.Add(btnTim)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(txtMaTL)
        Controls.Add(txtNamXB)
        Controls.Add(txtTacGia)
        Controls.Add(txtTenSach)
        Controls.Add(txtMaSach)
        Controls.Add(lblMaTL)
        Controls.Add(lblNamXB)
        Controls.Add(lblTacGia)
        Controls.Add(lblTenSach)
        Controls.Add(lblMaSach)
        Name = "frmsach"
        Text = "SÁCH"
        CType(dgvSach, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnThoat As Button
    Friend WithEvents dgvSach As DataGridView
    Friend WithEvents txtTim As TextBox
    Friend WithEvents lblTim As Label
    Friend WithEvents btnTim As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents txtMaTL As TextBox
    Friend WithEvents txtNamXB As TextBox
    Friend WithEvents txtTacGia As TextBox
    Friend WithEvents txtTenSach As TextBox
    Friend WithEvents txtMaSach As TextBox
    Friend WithEvents lblMaTL As Label
    Friend WithEvents lblNamXB As Label
    Friend WithEvents lblTacGia As Label
    Friend WithEvents lblTenSach As Label
    Friend WithEvents lblMaSach As Label
    Friend WithEvents chuyenform As Button
    Friend WithEvents Button1 As Button

End Class
