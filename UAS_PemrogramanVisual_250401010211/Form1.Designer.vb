<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        OpenFileDialog1 = New OpenFileDialog()
        SaveFileDialog1 = New SaveFileDialog()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtKode = New TextBox()
        txtNama = New TextBox()
        txtHarga = New TextBox()
        txtStok = New TextBox()
        btnSimpan = New Button()
        btnMuat = New Button()
        btnCekStatus = New Button()
        dgvBarang = New DataGridView()
        lblstatus = New Label()
        CType(dgvBarang, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(21, 22)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 20)
        Label1.TabIndex = 0
        Label1.Text = "Kode Barang"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(21, 64)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 20)
        Label2.TabIndex = 1
        Label2.Text = "Nama Barang"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(21, 107)
        Label3.Name = "Label3"
        Label3.Size = New Size(82, 20)
        Label3.TabIndex = 2
        Label3.Text = "Harga (Rp)"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(21, 152)
        Label4.Name = "Label4"
        Label4.Size = New Size(88, 20)
        Label4.TabIndex = 3
        Label4.Text = "Jumlah Stok"
        ' 
        ' txtKode
        ' 
        txtKode.Location = New Point(203, 15)
        txtKode.Name = "txtKode"
        txtKode.Size = New Size(392, 27)
        txtKode.TabIndex = 4
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(203, 64)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(392, 27)
        txtNama.TabIndex = 5
        ' 
        ' txtHarga
        ' 
        txtHarga.Location = New Point(203, 104)
        txtHarga.Name = "txtHarga"
        txtHarga.Size = New Size(392, 27)
        txtHarga.TabIndex = 6
        ' 
        ' txtStok
        ' 
        txtStok.Location = New Point(203, 147)
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(392, 27)
        txtStok.TabIndex = 7
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(60, 210)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(130, 29)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan Data"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnMuat
        ' 
        btnMuat.Location = New Point(298, 210)
        btnMuat.Name = "btnMuat"
        btnMuat.Size = New Size(114, 29)
        btnMuat.TabIndex = 9
        btnMuat.Text = "Muat Data"
        btnMuat.UseVisualStyleBackColor = True
        ' 
        ' btnCekStatus
        ' 
        btnCekStatus.Location = New Point(488, 210)
        btnCekStatus.Name = "btnCekStatus"
        btnCekStatus.Size = New Size(107, 29)
        btnCekStatus.TabIndex = 10
        btnCekStatus.Text = "Cek Status Stok"
        btnCekStatus.UseVisualStyleBackColor = True
        ' 
        ' dgvBarang
        ' 
        dgvBarang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBarang.Location = New Point(60, 250)
        dgvBarang.Name = "dgvBarang"
        dgvBarang.RowHeadersWidth = 51
        dgvBarang.Size = New Size(535, 283)
        dgvBarang.TabIndex = 11
        ' 
        ' lblstatus
        ' 
        lblstatus.AutoSize = True
        lblstatus.Location = New Point(21, 618)
        lblstatus.Name = "lblstatus"
        lblstatus.Size = New Size(85, 20)
        lblstatus.TabIndex = 12
        lblstatus.Text = "Status: Siap"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 673)
        Controls.Add(lblstatus)
        Controls.Add(dgvBarang)
        Controls.Add(btnCekStatus)
        Controls.Add(btnMuat)
        Controls.Add(btnSimpan)
        Controls.Add(txtStok)
        Controls.Add(txtHarga)
        Controls.Add(txtNama)
        Controls.Add(txtKode)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(dgvBarang, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtKode As TextBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnMuat As Button
    Friend WithEvents btnCekStatus As Button
    Friend WithEvents dgvBarang As DataGridView
    Friend WithEvents lblstatus As Label

End Class
