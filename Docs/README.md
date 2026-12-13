<h1 align="center">RAF Projects - Point of Sale Spesialis Komputer &amp; Spesifikasi</h1>

<div align="center">
  <img src="../RAF_Projects/Assets/logo.png" alt="Logo RAF Projects" width="150">
  <br><br>
  
  ![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet?style=for-the-badge&logo=dotnet)
  ![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
  ![Windows](https://img.shields.io/badge/Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)
  ![WinForms](https://img.shields.io/badge/WinForms-512BD4?style=for-the-badge&logo=windows&logoColor=white)
  ![JSON](https://img.shields.io/badge/JSON-000000?style=for-the-badge&logo=json&logoColor=white)
  <br>
  ![UNSIA](https://img.shields.io/badge/Institution-UNSIA-red?style=for-the-badge)
  ![Course](https://img.shields.io/badge/Course-Pemrograman_Visual-orange?style=for-the-badge)
  ![Status](https://img.shields.io/badge/Status-UTS_Completed-success?style=for-the-badge)
</div>

Aplikasi desktop **Point of Sale (POS)** untuk toko komputer, dibangun dengan **C# Windows Forms**
(.NET SDK-style, `net10.0-windows`) sebagai tugas **Ujian Tengah Semester (UTS)** mata kuliah
**Pemrograman Visual**. Antarmuka memakai layout modern: **MenuStrip putih + Sidebar biru +
Header putih + Content Panel**, dengan seluruh halaman kerja berbentuk `UserControl`.

| Item | Keterangan |
| --- | --- |
| Nama aplikasi | RAF Projects |
| Tagline | RAF Projects - Point of Sale Spesialis Komputer & Spesifikasi |
| Versi | 1.0.0 |
| Tema | E-Business (penjualan komponen & periferal komputer) |
| Layout | MenuStrip + Sidebar (220 px, #0D47A1) + Header (60 px) + Content Panel (#F5F5F5) |
| Database | File JSON lokal (`Assets/data_barang.json`) — tanpa server, tanpa cloud, tanpa AI |
| Platform | Windows 10 / 11 (x64) |

---

## Pemenuhan Kriteria UTS

| No | Kriteria UTS | Status | Bukti Implementasi di RAF Projects |
| --- | --- | --- | --- |
| 1 | **Common Controls** | ✅ | 13 jenis kontrol standar dipakai: `Label`, `TextBox`, `NumericUpDown`, `MaskedTextBox`, `ComboBox`, `Button`, `CheckBox`, `RadioButton`, `DateTimePicker`, `DataGridView`, `PictureBox`, `ProgressBar`, `ListBox` |
| 2 | **Events** | ✅ | Lebih dari 15 event handler (75 metode handler, 77 baris wiring): `Click`, `Load`, `TextChanged`, `ValueChanged`, `SelectedIndexChanged`, `CellClick`, `DoubleClick`, `KeyDown`, `Tick`, `FormClosing` |
| 3 | **MessageBox** | ✅ | Empat jenis pesan dipakai pada alur nyata: `MessageBoxIcon.Information`, `.Warning`, `.Error`, dan `.YesNo` |
| 4 | **Form** | ✅ | 6 `Form` + 4 `UserControl` (`FormSplash`, `FormMain`, `FormPembayaran`, `FormStruk`, `FormAbout`, `FormPilihSerial`, `UcDashboard`, `UcMasterBarang`, `UcTransaksi`, `UcRiwayat`) |
| 5 | **Custom Dialog** | ✅ | 4 dialog modal dengan `ShowDialog()`, `DialogResult`, dan properti publik: `FormPembayaran`, `FormStruk`, `FormAbout`, `FormPilihSerial` |
| 6 | **Variable** | ✅ | Field kelas, variabel lokal, dan parameter method dipakai di seluruh halaman (kode barang, keranjang, subtotal, total, filter tanggal) |
| 7 | **Konstanta** | ✅ | 6 konstanta `const` di `Models/DataManager.cs`: `PPN`, `DISKON_MAKS`, `NAMA_TOKO`, `TAGLINE`, `VERSI`, `ALAMAT_TOKO` |
| 8 | **Operator Aritmatika** | ✅ | Operator `+ - * / %` dipakai untuk subtotal, diskon, PPN 11%, total tagihan, kembalian, dan perhitungan stok |
| 9 | **Enum** | ✅ | 5 enum di `Models/Enums.cs`: `KategoriBarang`, `MetodePembayaran`, `StatusTransaksi`, `StatusGaransi`, `StatusStok` |
| 10 | **Studi Kasus E-Business** | ✅ | Studi kasus toko komputer: katalog 65 SKU / 119 unit, penjualan per nomor seri, keranjang, diskon, PPN, 5 metode pembayaran, struk, dan laporan omzet |

---

## 1. Identitas Akademik

| Identitas | Keterangan |
| --- | --- |
| Perguruan Tinggi | **UNIVERSITAS SIBER ASIA (UNSIA)** |
| Mata Kuliah | Pemrograman Visual |
| Kelas | **IF103** |
| Program Studi | PJJ Informatika S1 |
| Dosen Pengampu | **Ir. Ahmad Chusyairi, M.Kom., CDS., IPM., ASEAN Eng** |

### Kelompok 8

| No | Nama | NIM | Peran |
| --- | --- | --- | --- |
| 1 | Rama Eka Yudha | 250401010385 | Developer & Designer UI |
| 2 | Aditya Nanda | 250401010388 | Developer & Database JSON |
| 3 | Febryadi Artha Diansyah | 250401010404 | Developer & QA Tester |

> Identitas di atas juga ditampilkan di dalam aplikasi pada **FormAbout** (menu **Bantuan → Tentang Aplikasi**).

---

## 2. Fitur Utama

### 2.1 Shell Aplikasi dan Halaman

| Komponen | Kelas | Fungsi |
| --- | --- | --- |
| Splash | `FormSplash` | Loading awal, progress bar animasi (Timer), auto-close ke FormMain |
| Utama | `FormMain` | Shell: MenuStrip (putih), Sidebar (#0D47A1) dengan 4 tombol nav, Header putih (judul halaman + jam realtime + logo UNSIA), Content Panel, StatusStrip |
| Dashboard | `UcDashboard` | Ringkasan penjualan + indikator katalog (`ProgressBar`), seluruhnya `TableLayoutPanel` |
| Master Barang | `UcMasterBarang` | CRUD barang, kelola nomor seri unit fisik, filter, statistik kategori |
| Transaksi | `UcTransaksi` | Katalog produk + keranjang, diskon, PPN 11%, metode pembayaran, tombol bayar |
| Riwayat | `UcRiwayat` | Grid transaksi, filter `DateTimePicker`, context menu lihat struk / salin nomor |
| Pembayaran | `FormPembayaran` | Dialog modal: total tagihan, nominal bayar, uang pas, kembalian, referensi |
| Struk | `FormStruk` | Struk teks monospace, cetak via `PrintDocument`, salin ke clipboard |
| Tentang | `FormAbout` | Identitas kampus, kelompok, konstanta aplikasi, versi |
| Pilih Serial | `FormPilihSerial` | Dialog modal pemilihan nomor seri saat barang masuk keranjang |

Empat halaman kerja (`UcDashboard`, `UcTransaksi`, `UcMasterBarang`, `UcRiwayat`) adalah
`UserControl` yang ditanam ke Content Panel melalui satu method:

```csharp
// RAF_Projects/Forms/FormMain.cs
public void ShowView(UserControl view, string title)
{
    if (view == null) return;

    if (_viewAktif != null) pnlContent.Controls.Remove(_viewAktif);

    pnlContent.Controls.Clear();
    view.Dock = DockStyle.Fill;
    pnlContent.Controls.Add(view);
    _viewAktif = view;

    lblFormTitle.Text = title;
}
```

View dibuat **sekali** di `FormMain_Load` dan hanya dilepas (tidak dibuang) saat berpindah halaman,
sehingga isi keranjang, isian form master, dan hasil filter riwayat tetap hidup ketika
pengguna bolak-balik membuka halaman.

### 2.2 Kemampuan Fungsional

- **Katalog 65 SKU** komponen komputer (prosesor, motherboard, VGA, RAM, storage, PSU, casing, monitor,
  periferal, aksesoris) dengan **119 unit stok** dan **119 nomor seri unik**.
- **Penjualan per-unit berbasis serial**: setiap unit yang terjual punya nomor seri sendiri, sehingga
  garansi dapat ditelusuri per unit.
- **Perhitungan otomatis**: subtotal → diskon (maks 25%) → PPN 11% → total → kembalian.
- **Lima metode pembayaran**: Tunai, Transfer, QRIS, Kartu Debit, Kartu Kredit.
- **Status stok otomatis**: Tersedia / Menipis / Habis / PreOrder, dengan indikator `ProgressBar` di dashboard.
- **Riwayat & laporan**: omzet harian dan bulanan, filter tanggal, status transaksi (Sukses/Batal/Pending).
- **Cetak struk** multi-halaman dengan `PrintDocument` (dengan peringatan bila tidak ada printer).
- **Format Indonesia**: mata uang `Rp 9.435.000`, tanggal `Kamis, 11 Desember 2026 00:47:27`
  (thread culture `id-ID` diatur di `Program.cs`).

### 2.3 Desain Visual

| Aspek | Terapkan |
| --- | --- |
| Warna primer | `#0D47A1` (sidebar, tombol aksi, header grid, judul halaman) |
| Warna aksen | `#FF6F00` (tombol nav aktif, tombol destruktif, ProgressBar kedua) |
| Latar | `#F5F5F5` Content Panel, putih untuk header dan kartu |
| Tipografi | Segoe UI; merek 16 pt Bold, judul halaman 16 pt Bold, nav 11.25 pt Bold |
| Ikon jendela | `Assets/app.ico` via `<ApplicationIcon>` + `ThemeHelper.PasangIkon(this)` |
| Anti-flicker | `DoubleBuffered = true` pada FormMain, 4 UserControl, dan seluruh dialog |
| Layout | `TableLayoutPanel` / `FlowLayoutPanel` + `Dock` / `Anchor`, tanpa koordinat X/Y manual |
| Pusat tema | `Helpers/ThemeHelper.cs` (sidebar, header, warna tombol, gaya grid, ikon) |

---

## 3. Teknologi

| Komponen | Pilihan |
| --- | --- |
| Bahasa | C# (file-scoped namespace, target-typed `new`, collection expression) |
| UI Framework | .NET Windows Forms (`UseWindowsForms`) |
| Target Framework | `net10.0-windows` *(lihat Asumsi, bagian 10)* |
| Serializer | `System.Text.Json` (bawaan .NET, tanpa NuGet tambahan) |
| Data | File JSON di folder `Assets/` output aplikasi |
| IDE | Visual Studio (Community) atau `dotnet` CLI |
| NuGet eksternal | **Tidak ada** |

---

## 4. Struktur Proyek

```
UTS_Pemograman_Visual/
├── .gitignore                     # whitelist: hanya kode, docs, dan aset yang ter-commit
├── RAF_Projects.sln
├── RAF_Projects/
│   ├── RAF_Projects.csproj             # <ApplicationIcon>Assets\app.ico</ApplicationIcon>
│   ├── Program.cs                 # entry point + budaya id-ID
│   ├── Forms/
│   │   ├── FormMain.(cs|Designer.cs)        # shell MenuStrip + Sidebar + Header + Content
│   │   ├── UcDashboard / UcTransaksi / UcMasterBarang / UcRiwayat   # UserControl halaman
│   │   └── FormSplash / FormPembayaran / FormStruk / FormAbout / FormPilihSerial
│   ├── Models/                    # Enums, Barang, TransaksiItem, Transaksi, DataManager
│   ├── Helpers/                   # ThemeHelper, CurrencyHelper, Validator
│   ├── Properties/Resources.resx
│   └── Assets/
│       ├── logo.png
│       ├── logo_unsia.png
│       ├── app.ico
│       └── data_barang.json       # database JSON (65 SKU)
└── Docs/
    ├── README.md                  # file ini
    ├── PETA_KRITERIA.md           # pembuktian 10 kriteria UTS
    └── screenshots/               # diambil otomatis (lihat bagian Screenshots)
```

---

## 5. Model Data & Enum

### 5.1 Enum (`Models/Enums.cs`)

| Enum | Nilai |
| --- | --- |
| `KategoriBarang` | Laptop, Desktop, Processor, Motherboard, VGA, RAM, Storage, PSU, Casing, Monitor, Peripheral, Aksesoris, Lainnya |
| `MetodePembayaran` | Tunai, Transfer, QRIS, KartuDebit, KartuKredit |
| `StatusTransaksi` | Sukses, Batal, Pending |
| `StatusGaransi` | Aktif, Kadaluarsa, Void |
| `StatusStok` | Tersedia, Menipis, Habis, PreOrder |

### 5.2 Konstanta (`Models/DataManager.cs`)

```csharp
public const double PPN = 0.11;
public const double DISKON_MAKS = 0.25;
public const string NAMA_TOKO = "RAF Projects";
public const string TAGLINE = "Point of Sale Spesialis Komputer & Spesifikasi";
public const string VERSI = "1.0.0";
public const string ALAMAT_TOKO = "Jl. Raya Toko Komputer No. 88, Jakarta";
```

### 5.3 Skema `data_barang.json`

```json
{
  "Barang": [
    {
      "Kode": "PRC-001",
      "Nama": "AMD Ryzen 9 7950X",
      "Kategori": "Processor",
      "Spesifikasi": "16 Core / 32 Thread, 4.5-5.7 GHz",
      "Harga": 8500000,
      "Stok": 2,
      "GaransiBulan": 24,
      "StatusStok": "Tersedia",
      "SerialNumbers": ["SN-PRC001-A1", "SN-PRC001-A2"]
    }
  ]
}
```

Path file **tidak pernah di-hardcode** — selalu diambil dari
`DataManager.GetDataBarangPath()` yang berbasis `AppDomain.CurrentDomain.BaseDirectory`.

### 5.4 Data Contoh (Seed)

Agar menu **Laporan → Harian/Bulanan** dan grid **Riwayat** dapat diperiksa tanpa harus
melakukan transaksi manual lebih dulu, aplikasi diisi dengan **sepuluh transaksi contoh**
di dalam metode `SeedDataRiwayat()` pada `Forms/UcTransaksi.cs:49`.

| Aspek | Nilai |
| --- | --- |
| Jumlah transaksi seed | **10** (9 `Sukses`, 1 `Batal`) |
| Sebaran waktu | 2 hari ini, 3 kemarin, 3 minggu lalu, 2 bulan lalu |
| Metode pembayaran | Tunai, Transfer, QRIS |
| Total omzet seluruh seed | **Rp 82.301.200** |
| Laporan harian (hari ini) | 2 transaksi — **Rp 21.296.700** |
| Laporan bulanan | 8 transaksi — **Rp 66.272.500** |

Catatan:

- Subtotal, PPN, diskon, total, dan kembalian seed dihitung dengan rumus yang sama
  dengan `btnBayar_Click`, sehingga angka laporan konsisten dengan transaksi riil.
- Nomor seri **dipinjam** dari katalog tanpa dikurangi, sehingga `Assets/data_barang.json`
  tetap utuh selama sesi demo.
- Seed hanya mengisi daftar bila masih kosong (`RiwayatTransaksi.Count == 0`), jadi
  menjalankan ulang aplikasi tidak menggandakan data.
- Data seed bersifat **in-memory** bersama `UcTransaksi.RiwayatTransaksi` dan hilang
  saat aplikasi ditutup.

---

## 6. Cara Build & Menjalankan

### 6.1 Visual Studio

1. Buka `RAF_Projects.sln`.
2. Pilih konfigurasi **Debug** → **Build Solution** (`Ctrl+Shift+B`).
3. Jalankan dengan **Start** (`F5`) atau **Run Without Debugging** (`Ctrl+F5`).

### 6.2 .NET CLI

```bash
dotnet build RAF_Projects.sln
dotnet run --project RAF_Projects/RAF_Projects.csproj
# atau langsung exe hasil build:
RAF_Projects/bin/Debug/net10.0-windows/RAF_Projects.exe
```

### 6.3 Output Build

Hasil build menyalin `Assets/` ke folder output (`CopyToOutputDirectory = PreserveNewest`), sehingga
aplikasi membaca `bin/Debug/<tfm>/Assets/data_barang.json`, **bukan** file sumber di repository.

---

## 7. Navigasi & Alur Penggunaan (Golden Path)

```
FormSplash  →  FormMain (Sidebar "Dashboard" aktif, header "Dashboard")
     ↓ klik 🛒 Transaksi pada sidebar (atau menu Transaksi → Transaksi Baru)
UcTransaksi: klik dua kali produk di grid katalog
     ↓
FormPilihSerial: pilih nomor seri unit  →  OK (DialogResult.OK)
     ↓
Baris masuk keranjang, subtotal / diskon / PPN / total dihitung
     ↓ tombol "BAYAR"
FormPembayaran: metode, nominal, referensi  →  OK
     ↓
FormStruk: struk teks  →  Selesai
     ↓
MessageBox Information "Transaksi berhasil" + dashboard & riwayat ikut disegarkan
     ↓ klik 📜 Riwayat
UcRiwayat: nota baru langsung tampil (Segarkan)
```

Menu lain: **File → Keluar** (konfirmasi YesNo), **Master → Statistik Kategori**,
**Laporan → Harian / Bulanan**, **Bantuan → Panduan Penggunaan**, **Bantuan → Tentang Aplikasi**.

---

## 8. Screenshots

Seluruh gambar diambil otomatis dari build terbaru (`net10.0-windows`, DPI 114%) dengan
sebuah Console App sementara yang me-referensikan `RAF_Projects.dll`, mengklik tombol sidebar,
lalu menangkap jendela lewat `PrintWindow`. Tool tersebut tidak ikut di-commit dan data
demo hanya hidup di memori, sehingga `Assets/data_barang.json` tidak berubah.

<p align="center">
  <img src="screenshots/FormSplash.png" alt="FormSplash" width="420">
</p>

<p align="center">
  <img src="screenshots/FormMain_Dashboard.png" alt="Dashboard dengan sidebar" width="900"><br>
  <b>Dashboard</b> — sidebar biru, tombol aktif oranye, header putih + jam + logo UNSIA; kartu
  <i>Ringkasan Penjualan</i> dan <i>Indikator Katalog</i> (dua progress bar) menempel pada isinya
</p>

<p align="center">
  <img src="screenshots/UcTransaksi.png" alt="Halaman Transaksi" width="900"><br>
  <b>Transaksi</b> — keranjang lebar tanpa kolom terpotong, tombol Hapus berada di panel khusus di
  bawah grid, ringkasan pembayaran (Subtotal/Diskon/PPN/TOTAL) rata kanan
</p>

<p align="center">
  <img src="screenshots/UcMasterBarang.png" alt="Halaman Master Barang" width="900"><br>
  <b>Master Barang</b> — panel kiri (Data Barang, Nomor Seri, Aksi) tinggi mengikuti isi form dan
  kolom <i>Spesifikasi</i> pada grid mendapat lebar lebih
</p>

<p align="center">
  <img src="screenshots/UcRiwayat.png" alt="Halaman Riwayat" width="900"><br>
  <b>Riwayat</b> — filter tanggal dan grid <code>AutoSizeColumnsMode = Fill</code> yang mengisi
  area tanpa blok putih kosong
</p>

<table align="center">
  <tr>
    <td align="center"><img src="screenshots/FormPembayaran.png" alt="Pembayaran" width="280"><br><b>FormPembayaran</b></td>
    <td align="center"><img src="screenshots/FormPilihSerial.png" alt="Pilih Serial" width="280"><br><b>FormPilihSerial</b></td>
    <td align="center"><img src="screenshots/FormStruk.png" alt="Struk" width="260"><br><b>FormStruk</b></td>
    <td align="center"><img src="screenshots/FormAbout.png" alt="Tentang" width="300"><br><b>FormAbout</b></td>
  </tr>
</table>

---

## 9. Hasil Pengujian Manual

| # | Skenario | Hasil |
| --- | --- | --- |
| 1 | Aplikasi start dari `FormSplash` lalu auto-transition ke `FormMain` | ✅ Berhasil |
| 2 | Sidebar: tombol aktif berubah `#FF6F00`, tombol lain kembali ke warna sidebar | ✅ Berhasil |
| 3 | Header: judul halaman berubah sesuai nav, jam realtime format Indonesia | ✅ Berhasil |
| 4 | Dashboard: ringkasan 65 SKU / 119 unit / indikator `ProgressBar` | ✅ Sesuai data JSON |
| 5 | Double-click produk → `FormPilihSerial` menampilkan serial unik | ✅ Berhasil |
| 6 | Keranjang: subtotal Rp 8.500.000, PPN 11% = Rp 935.000, total Rp 9.435.000 | ✅ Perhitungan benar |
| 7 | `FormPembayaran`: kembalian, validasi nominal kurang, uang pas | ✅ Berhasil |
| 8 | `FormStruk`: tanggal Indonesia + jam (titik dua benar) + status garansi | ✅ `Kamis, 11 Desember 2026 00:47:27` |
| 9 | Setelah transaksi, halaman **Riwayat** langsung menampilkan nota baru | ✅ `Menampilkan 11 transaksi` (10 data seed + 1 transaksi baru) |
| 10 | Pindah halaman lalu kembali: isi keranjang dan hasil filter tidak hilang | ✅ View hanya dilepas, tidak dibuang |
| 11 | `FormAbout`: identitas kampus, dosen, 3 anggota kelompok | ✅ Lengkap |
| 12 | Keluar aplikasi dengan konfirmasi `YesNo` | ✅ Berhasil |
| 13 | `dotnet build RAF_Projects.sln` | ✅ 0 Warning, 0 Error |
| 14 | Cetak struk tanpa printer | ⚠️ MessageBox Warning (sesuai ekspektasi) |

---

## 10. Asumsi & Keterbatasan

1. **Target framework `net10.0-windows`.** Spesifikasi menyebut .NET 8, namun di mesin pengembang
   **tidak terpasang .NET 8 SDK/runtime** (terpasang: SDK 10.0.400 & 11.0.100, WindowsDesktop 10.x & 11.0.0).
   Seluruh kode WinForms yang dipakai bersifat standar (`Label`, `DataGridView`, `PrintDocument`,
   `System.Text.Json`), sehingga **dapat dikompilasi ulang tanpa perubahan kode** dengan mengubah
   `<TargetFramework>` menjadi `net8.0-windows` selama .NET 8 SDK dipasang.
2. **Build diverifikasi dengan `dotnet build`**, bukan dari dalam Visual Studio. Hasil:
   **0 Warning(s), 0 Error(s)**.
3. **Riwayat transaksi bersifat in-memory** (`UcTransaksi.RiwayatTransaksi`). Data transaksi hilang
   saat aplikasi ditutup; hanya perubahan stok/serial yang ditulis kembali ke JSON. Ini disengaja agar
   tidak ada file database kedua di luar struktur folder yang diwajibkan.
4. **Cetak struk butuh printer.** Pada mesin pengujian tidak ada printer terpasang, sehingga tombol
   **Cetak Struk** menampilkan `MessageBox` Warning dan struk tetap dapat dibaca/disalin manual.
5. **Ukuran file `.Designer.cs`** melebihi batas gaya 400 baris karena seluruh layout dibuat manual
   (bukan hasil wizard Visual Studio). File logika `UcMasterBarang.cs` dan `UcTransaksi.cs` juga
   sedikit melebihi batas; keduanya tidak dipecah karena struktur folder `Forms/` sudah dibakukan
   (1 halaman = 1 `.cs` + 1 `.Designer.cs`).
6. **Screenshot diambil otomatis** oleh Console App sementara yang me-referensikan `RAF_Projects.dll`
   dan menangkap jendela dengan `PrintWindow` (synthetic mouse/keyboard diblokir di mesin ini,
   jadi navigasi dilakukan lewat `Button.PerformClick()` di dalam proses). Tool beserta folder
   `bin/obj`-nya berada di luar repo dan sudah dihapus, sehingga tidak ikut ter-commit; data demo
   hanya dibuat di memori dan tombol **BAYAR** tidak pernah diklik saat pengambilan gambar.
7. **Emoji pada tombol nav** (`📊 🛒 📦 📜`) dirender WinForms dengan fallback font Segoe UI Emoji
   (mono-color), bukan emoji berwarna seperti di browser.
8. **Tidak ada database server, API online, cloud, atau model AI** sesuai batasan tugas.
9. **Tidak ada paket NuGet tambahan**; hanya `System.Text.Json` bawaan SDK.

---

## 11. Repository

- Remote: `https://github.com/ramaekayudha/UTS_PemVis` (private)
- Branch: `main`
- `.gitignore` memakai pola **whitelist**: seluruh isi repo diabaikan kecuali
  `RAF_Projects.sln`, folder `RAF_Projects/` (kode + aset), dan folder `Docs/` (README, PETA_KRITERIA, screenshots).
  Artefak build (`bin/`, `obj/`, `.vs/`, `*.user`) **tidak ter-commit** — diverifikasi dengan `git ls-files`.

---

## 12. Kredit

Dibuat untuk memenuhi kriteria UTS **Pemrograman Visual** — Kelas **IF103**,
Program Studi **PJJ Informatika S1**, **UNIVERSITAS SIBER ASIA (UNSIA)**.

© 2026 Kelompok 8 — Rama Eka Yudha · Aditya Nanda · Febryadi Artha Diansyah
