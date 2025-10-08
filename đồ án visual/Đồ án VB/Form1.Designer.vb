<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.dtvsinhvien = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtmasv = New System.Windows.Forms.TextBox()
        Me.txthoten = New System.Windows.Forms.TextBox()
        Me.txtgioitinh = New System.Windows.Forms.TextBox()
        Me.txtngaysinh = New System.Windows.Forms.TextBox()
        Me.btthem = New System.Windows.Forms.Button()
        Me.lbmasv = New System.Windows.Forms.Label()
        Me.lbhoten = New System.Windows.Forms.Label()
        Me.lbgioitinh = New System.Windows.Forms.Label()
        Me.lbngaysinh = New System.Windows.Forms.Label()
        Me.btsua = New System.Windows.Forms.Button()
        Me.btxoa = New System.Windows.Forms.Button()
        Me.btluu = New System.Windows.Forms.Button()
        Me.lbdiachi = New System.Windows.Forms.Label()
        Me.lbemail = New System.Windows.Forms.Label()
        Me.txtemail = New System.Windows.Forms.TextBox()
        Me.txtdiachi = New System.Windows.Forms.TextBox()
        Me.lbsdt = New System.Windows.Forms.Label()
        Me.txtsdt = New System.Windows.Forms.TextBox()
        CType(Me.dtvsinhvien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dtvsinhvien
        '
        Me.dtvsinhvien.AccessibleName = ""
        Me.dtvsinhvien.AccessibleRole = System.Windows.Forms.AccessibleRole.Application
        Me.dtvsinhvien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtvsinhvien.Location = New System.Drawing.Point(29, 12)
        Me.dtvsinhvien.Name = "dtvsinhvien"
        Me.dtvsinhvien.RowHeadersWidth = 51
        Me.dtvsinhvien.RowTemplate.Height = 24
        Me.dtvsinhvien.Size = New System.Drawing.Size(744, 347)
        Me.dtvsinhvien.TabIndex = 0
        Me.dtvsinhvien.Tag = "dtvsinhvien"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(45, 389)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(0, 16)
        Me.Label1.TabIndex = 1
        '
        'txtmasv
        '
        Me.txtmasv.Location = New System.Drawing.Point(131, 443)
        Me.txtmasv.Name = "txtmasv"
        Me.txtmasv.Size = New System.Drawing.Size(204, 22)
        Me.txtmasv.TabIndex = 4
        '
        'txthoten
        '
        Me.txthoten.Location = New System.Drawing.Point(131, 371)
        Me.txthoten.Name = "txthoten"
        Me.txthoten.Size = New System.Drawing.Size(204, 22)
        Me.txthoten.TabIndex = 7
        '
        'txtgioitinh
        '
        Me.txtgioitinh.Location = New System.Drawing.Point(530, 371)
        Me.txtgioitinh.Name = "txtgioitinh"
        Me.txtgioitinh.Size = New System.Drawing.Size(204, 22)
        Me.txtgioitinh.TabIndex = 9
        '
        'txtngaysinh
        '
        Me.txtngaysinh.Location = New System.Drawing.Point(530, 405)
        Me.txtngaysinh.Name = "txtngaysinh"
        Me.txtngaysinh.Size = New System.Drawing.Size(204, 22)
        Me.txtngaysinh.TabIndex = 10
        '
        'btthem
        '
        Me.btthem.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btthem.Location = New System.Drawing.Point(92, 534)
        Me.btthem.Name = "btthem"
        Me.btthem.Size = New System.Drawing.Size(110, 43)
        Me.btthem.TabIndex = 11
        Me.btthem.Text = "Thêm"
        Me.btthem.UseVisualStyleBackColor = True
        '
        'lbmasv
        '
        Me.lbmasv.AutoSize = True
        Me.lbmasv.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbmasv.Location = New System.Drawing.Point(35, 441)
        Me.lbmasv.Name = "lbmasv"
        Me.lbmasv.Size = New System.Drawing.Size(64, 20)
        Me.lbmasv.TabIndex = 14
        Me.lbmasv.Text = "Mã SV"
        '
        'lbhoten
        '
        Me.lbhoten.AutoSize = True
        Me.lbhoten.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbhoten.Location = New System.Drawing.Point(35, 373)
        Me.lbhoten.Name = "lbhoten"
        Me.lbhoten.Size = New System.Drawing.Size(65, 20)
        Me.lbhoten.TabIndex = 15
        Me.lbhoten.Text = "Họ tên"
        '
        'lbgioitinh
        '
        Me.lbgioitinh.AutoSize = True
        Me.lbgioitinh.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbgioitinh.Location = New System.Drawing.Point(432, 371)
        Me.lbgioitinh.Name = "lbgioitinh"
        Me.lbgioitinh.Size = New System.Drawing.Size(80, 20)
        Me.lbgioitinh.TabIndex = 16
        Me.lbgioitinh.Text = "Giới tính"
        '
        'lbngaysinh
        '
        Me.lbngaysinh.AutoSize = True
        Me.lbngaysinh.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbngaysinh.Location = New System.Drawing.Point(432, 407)
        Me.lbngaysinh.Name = "lbngaysinh"
        Me.lbngaysinh.Size = New System.Drawing.Size(92, 20)
        Me.lbngaysinh.TabIndex = 17
        Me.lbngaysinh.Text = "Ngày sinh"
        '
        'btsua
        '
        Me.btsua.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btsua.Location = New System.Drawing.Point(451, 534)
        Me.btsua.Name = "btsua"
        Me.btsua.Size = New System.Drawing.Size(110, 43)
        Me.btsua.TabIndex = 18
        Me.btsua.Text = "Sửa"
        Me.btsua.UseVisualStyleBackColor = True
        '
        'btxoa
        '
        Me.btxoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btxoa.Location = New System.Drawing.Point(624, 534)
        Me.btxoa.Name = "btxoa"
        Me.btxoa.Size = New System.Drawing.Size(110, 43)
        Me.btxoa.TabIndex = 19
        Me.btxoa.Text = "Xóa"
        Me.btxoa.UseVisualStyleBackColor = True
        '
        'btluu
        '
        Me.btluu.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btluu.Location = New System.Drawing.Point(275, 534)
        Me.btluu.Name = "btluu"
        Me.btluu.Size = New System.Drawing.Size(110, 43)
        Me.btluu.TabIndex = 20
        Me.btluu.Text = "Lưu TT"
        Me.btluu.UseVisualStyleBackColor = True
        '
        'lbdiachi
        '
        Me.lbdiachi.AutoSize = True
        Me.lbdiachi.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbdiachi.Location = New System.Drawing.Point(35, 405)
        Me.lbdiachi.Name = "lbdiachi"
        Me.lbdiachi.Size = New System.Drawing.Size(68, 20)
        Me.lbdiachi.TabIndex = 21
        Me.lbdiachi.Text = "Địa chỉ"
        '
        'lbemail
        '
        Me.lbemail.AutoSize = True
        Me.lbemail.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbemail.Location = New System.Drawing.Point(432, 443)
        Me.lbemail.Name = "lbemail"
        Me.lbemail.Size = New System.Drawing.Size(56, 20)
        Me.lbemail.TabIndex = 22
        Me.lbemail.Text = "Email"
        '
        'txtemail
        '
        Me.txtemail.Location = New System.Drawing.Point(530, 443)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(204, 22)
        Me.txtemail.TabIndex = 23
        '
        'txtdiachi
        '
        Me.txtdiachi.Location = New System.Drawing.Point(131, 407)
        Me.txtdiachi.Name = "txtdiachi"
        Me.txtdiachi.Size = New System.Drawing.Size(204, 22)
        Me.txtdiachi.TabIndex = 24
        '
        'lbsdt
        '
        Me.lbsdt.AutoSize = True
        Me.lbsdt.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbsdt.Location = New System.Drawing.Point(35, 477)
        Me.lbsdt.Name = "lbsdt"
        Me.lbsdt.Size = New System.Drawing.Size(45, 20)
        Me.lbsdt.TabIndex = 25
        Me.lbsdt.Text = "SĐT"
        '
        'txtsdt
        '
        Me.txtsdt.Location = New System.Drawing.Point(131, 477)
        Me.txtsdt.Name = "txtsdt"
        Me.txtsdt.Size = New System.Drawing.Size(204, 22)
        Me.txtsdt.TabIndex = 26
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(826, 604)
        Me.Controls.Add(Me.txtsdt)
        Me.Controls.Add(Me.lbsdt)
        Me.Controls.Add(Me.txtdiachi)
        Me.Controls.Add(Me.txtemail)
        Me.Controls.Add(Me.lbemail)
        Me.Controls.Add(Me.lbdiachi)
        Me.Controls.Add(Me.btluu)
        Me.Controls.Add(Me.btxoa)
        Me.Controls.Add(Me.btsua)
        Me.Controls.Add(Me.lbngaysinh)
        Me.Controls.Add(Me.lbgioitinh)
        Me.Controls.Add(Me.lbhoten)
        Me.Controls.Add(Me.lbmasv)
        Me.Controls.Add(Me.btthem)
        Me.Controls.Add(Me.txtngaysinh)
        Me.Controls.Add(Me.txtgioitinh)
        Me.Controls.Add(Me.txthoten)
        Me.Controls.Add(Me.txtmasv)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtvsinhvien)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dtvsinhvien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dtvsinhvien As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents txtmasv As TextBox
    Friend WithEvents txthoten As TextBox
    Friend WithEvents txtgioitinh As TextBox
    Friend WithEvents txtngaysinh As TextBox
    Friend WithEvents btthem As Button
    Friend WithEvents lbmasv As Label
    Friend WithEvents lbhoten As Label
    Friend WithEvents lbgioitinh As Label
    Friend WithEvents lbngaysinh As Label
    Friend WithEvents btsua As Button
    Friend WithEvents btxoa As Button
    Friend WithEvents btluu As Button
    Friend WithEvents lbdiachi As Label
    Friend WithEvents lbemail As Label
    Friend WithEvents txtemail As TextBox
    Friend WithEvents txtdiachi As TextBox
    Friend WithEvents lbsdt As Label
    Friend WithEvents txtsdt As TextBox
End Class
