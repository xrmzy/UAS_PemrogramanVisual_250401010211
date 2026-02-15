# Simple Warehouse Inventory (VB.NET)

Aplikasi desktop sederhana untuk manajemen stok gudang, dibuat menggunakan **Visual Basic .NET** dan **Windows Forms**. Proyek ini mendemonstrasikan operasi file dasar (CRUD text file), logika percabangan, dan perulangan.

## 📋 Fitur Utama
1.  **Input Data Barang**: Menyimpan Kode, Nama, Harga, dan Stok.
2.  **File Handling Fleksibel**: 
    - Data disimpan ke dalam file `.txt`.
    - Pengguna dapat memilih file database (Open File) secara manual melalui jendela dialog Windows.
3.  **Load Data**: Membaca data dari file teks yang dipilih ke dalam tabel aplikasi.
4.  **Cek Status Stok**: Fitur analisis otomatis untuk melihat barang yang stoknya menipis atau habis.
    -   *Merah*: Stok Habis (0)
    -   *Kuning*: Stok Kritis (< 10)
    -   *Putih*: Stok Aman

## 🛠️ Teknologi yang Digunakan
* **Bahasa**: Visual Basic .NET
* **IDE**: Visual Studio
* **Framework**: .NET Framework (Windows Forms App)

## 📂 Struktur Kode (Memenuhi Kriteria Tugas)
Proyek ini dirancang untuk memenuhi kriteria pemrograman dasar:
* **Membaca File**: Menggunakan `System.IO.StreamReader` dikombinasikan dengan `OpenFileDialog` untuk fleksibilitas pemilihan file.
* **Percabangan**: Menggunakan `If-Else` untuk menentukan status warna stok berdasarkan jumlah barang.
* **Perulangan**: 
    - `Do Until`: Digunakan untuk membaca baris file sampai akhir (End of Stream).
    - `For Loop`: Digunakan untuk memindai setiap baris pada tabel (DataGridView) saat pengecekan stok.
* **Procedure**: Menggunakan `Sub SiapkanTabel()` terpisah untuk inisialisasi kolom tabel agar kode lebih rapi.

## 🚀 Cara Menjalankan
1.  Clone repository ini atau download sebagai ZIP.
2.  Buka file `.sln` menggunakan Visual Studio.
3.  Klik tombol **Start** (Run).
4.  Klik tombol **Muat Data** untuk memilih file database (`.txt`), atau isi form dan klik **Simpan Data** untuk membuat data baru.