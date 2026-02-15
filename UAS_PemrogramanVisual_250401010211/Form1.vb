Imports System.IO 'Penting untuk membaca/menulis file

Public Class Form1

    'Variabel global untuk menyimpan lokasi file yang sedang aktif
    'Defaultnya kosong dulu, nanti diisi saat pilih file atau simpan
    Dim fileLokasi As String = "data_gudang.txt"

    '-----------------------------------------------------------------------
    ' KRITERIA D: Terdapat PROCEDURE (Sub) di dalam program
    '-----------------------------------------------------------------------
    Private Sub SiapkanTabel()
        dgvBarang.Columns.Clear()
        dgvBarang.Columns.Add("Kode", "Kode Barang")
        dgvBarang.Columns.Add("Nama", "Nama Barang")
        dgvBarang.Columns.Add("Harga", "Harga (Rp)")
        dgvBarang.Columns.Add("Stok", "Stok")
        dgvBarang.Columns.Add("Status", "Status Stok")

        'Agar tampilan tabel responsif (lebar kolom menyesuaikan isi)
        dgvBarang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SiapkanTabel()
    End Sub

    '-----------------------------------------------------------------------
    ' KRITERIA A: Program dapat MEMBACA FILE (DENGAN PILIH FILE MANUAL)
    '-----------------------------------------------------------------------
    Private Sub btnMuat_Click(sender As Object, e As EventArgs) Handles btnMuat.Click
        '1. Siapkan dialog untuk memilih file
        Dim openFileDialog1 As New OpenFileDialog()

        'Hanya munculkan file .txt
        openFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
        openFileDialog1.Title = "Pilih File Database Gudang"

        '2. Jika user memilih file dan klik OK
        If openFileDialog1.ShowDialog() = DialogResult.OK Then

            'Simpan lokasi file yang dipilih ke variabel global
            fileLokasi = openFileDialog1.FileName

            'Bersihkan tabel dulu
            dgvBarang.Rows.Clear()

            'Mulai membaca file
            Dim pembaca As New StreamReader(fileLokasi)
            Dim baris As String

            '-------------------------------------------------------------------
            ' KRITERIA C: Terdapat PERULANGAN (Looping)
            '-------------------------------------------------------------------
            Do Until pembaca.EndOfStream
                baris = pembaca.ReadLine()
                If baris <> "" Then
                    Dim data() As String = baris.Split(","c)
                    If data.Length >= 4 Then
                        dgvBarang.Rows.Add(data(0), data(1), data(2), data(3), "-")
                    End If
                End If
            Loop

            pembaca.Close()
            lblstatus.Text = "Status: Berhasil memuat data dari " & Path.GetFileName(fileLokasi)
            MessageBox.Show("Data berhasil dibaca!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtKode.Text = "" Or txtNama.Text = "" Or txtHarga.Text = "" Or txtStok.Text = "" Then
            MessageBox.Show("Semua kolom harus diisi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        'Menulis ke file (Append = True)
        'Ini akan menyimpan ke fileLokasi (bisa file default, atau file yang barusan dipilih)
        Dim penulis As New StreamWriter(fileLokasi, True)
        penulis.WriteLine(txtKode.Text & "," & txtNama.Text & "," & txtHarga.Text & "," & txtStok.Text)
        penulis.Close()

        'Update UI
        dgvBarang.Rows.Add(txtKode.Text, txtNama.Text, txtHarga.Text, txtStok.Text, "-")

        'Bersihkan textbox
        txtKode.Clear()
        txtNama.Clear()
        txtHarga.Clear()
        txtStok.Clear()

        lblstatus.Text = "Status: Data berhasil disimpan ke " & Path.GetFileName(fileLokasi)
    End Sub

    '-----------------------------------------------------------------------
    ' KRITERIA B: Terdapat PERCABANGAN (If-Else)
    '-----------------------------------------------------------------------
    Private Sub btnCekStatus_Click(sender As Object, e As EventArgs) Handles btnCekStatus.Click
        Dim jumlahBaris As Integer = dgvBarang.Rows.Count - 1
        Dim stok As Integer

        For i As Integer = 0 To jumlahBaris - 1
            stok = CInt(dgvBarang.Rows(i).Cells(3).Value)

            If stok = 0 Then
                dgvBarang.Rows(i).Cells(4).Value = "HABIS!"
                dgvBarang.Rows(i).DefaultCellStyle.BackColor = Color.Red
                dgvBarang.Rows(i).DefaultCellStyle.ForeColor = Color.White
            ElseIf stok < 10 Then
                dgvBarang.Rows(i).Cells(4).Value = "KRITIS (Order Lagi)"
                dgvBarang.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                dgvBarang.Rows(i).DefaultCellStyle.ForeColor = Color.Black
            Else
                dgvBarang.Rows(i).Cells(4).Value = "Aman"
                dgvBarang.Rows(i).DefaultCellStyle.BackColor = Color.White
                dgvBarang.Rows(i).DefaultCellStyle.ForeColor = Color.Black
            End If
        Next

        lblstatus.Text = "Status: Pengecekan stok selesai."
    End Sub

End Class