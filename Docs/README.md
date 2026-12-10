# SpecPOS — Point of Sale Spesialis Komputer & Spesifikasi

Aplikasi desktop **Point of Sale (POS)** untuk toko komputer, dibangun dengan **C# Windows Forms** sebagai
tugas **Ujian Tengah Semester (UTS)** mata kuliah **Pemrograman Visual**.

| Item | Keterangan |
| --- | --- |
| Nama aplikasi | SpecPOS |
| Tagline | Point of Sale Spesialis Komputer & Spesifikasi |
| Versi | 1.0.0 |
| Tema | E-Business (penjualan komponen & periferal komputer) |
| Database | File JSON lokal (`Assets/data_barang.json`) — tanpa server, tanpa cloud, tanpa AI |
| Platform | Windows 10 / 11 (x64) |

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
| 3 | Febryadi Artha Diansyah | 250401010404 | QA Tester & Dokumentasi |

> Identitas di atas juga ditampilkan di dalam aplikasi pada **FormAbout** (menu **Bantuan → Tentang SpecPOS**).

---

## 2. Fitur Utama

### 2.1 Sembilan Form

| Form | Kelas | Fungsi |
| --- | --- | --- |
| Splash | `FormSplash` | Loading awal, progress bar animasi (Timer), auto-close ke FormMain |
| Utama | `FormMain` | MDI-style shell: MenuStrip, ToolStrip, StatusStrip, TabControl, dashboard statistik |
| Master Barang | `FormMasterBarang` | CRUD barang, kelola nomor seri (serial number), filter kategori, cari produk |
| Transaksi | `FormTransaksi` | Katalog produk + keranjang, diskon, PPN 11%, metode pembayaran, tombol bayar |
| Pembayaran | `FormPembayaran` | Dialog modal: total tagihan, nominal bayar, uang pas, kembalian, referensi |
| Struk | `FormStruk` | Struk teks monospace, cetak via `PrintDocument`, salin ke clipboard |
| Riwayat | `FormRiwayat` | Grid transaksi, filter `DateTimePicker`, context menu lihat struk / salin nomor |
| Tentang | `FormAbout` | Identitas kampus, kelompok, konstanta aplikasi, versi |
| Pilih Serial | `FormPilihSerial` | Dialog modal pemilihan nomor seri + qty saat barang masuk keranjang |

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

---

## 3. Teknologi

| Komponen | Pilihan |
| --- | --- |
| Bahasa | C# (file-scoped namespace, target-typed `new`, collection expression) |
| UI Framework | .NET Windows Forms (`UseWindowsForms`) |
| Target Framework | `net10.0-windows` *(lihat Asumsi, bagian 9)* |
| Serializer | `System.Text.Json` (bawaan .NET, tanpa NuGet tambahan) |
| Data | File JSON di folder `Assets/` output aplikasi |
| IDE | Visual Studio (Community) atau `dotnet` CLI |
| NuGet eksternal | **Tidak ada** |

---

## 4. Struktur Proyek

```
UTS_Pemograman_Visual/
├── .gitignore                     # sudah dikonfigurasi, tidak diubah
├── SpecPOS.sln
├── SpecPOS/
│   ├── SpecPOS.csproj
│   ├── Program.cs                 # entry point + budaya id-ID
│   ├── Forms/                     # 9 form × (.cs / .Designer.cs / .resx)
│   ├── Models/                    # Enums, Barang, TransaksiItem, Transaksi, DataManager
│   ├── Helpers/                   # CurrencyHelper, Validator
│   ├── Properties/Resources.resx
│   └── Assets/
│       ├── logo.png
│       ├── logo_unsia.png
│       └── data_barang.json       # database JSON (65 SKU)
└── Docs/
    ├── README.md                  # file ini
    ├── PETA_KRITERIA.md           # pembuktian 10 kriteria UTS
    └── screenshots/               # diisi manual (lihat bagian 8)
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
public const string NAMA_TOKO = "SpecPOS";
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

---

## 6. Cara Build & Menjalankan

### 6.1 Visual Studio

1. Buka `SpecPOS.sln`.
2. Pilih konfigurasi **Debug** → **Build Solution** (`Ctrl+Shift+B`).
3. Jalankan dengan **Start** (`F5`) atau **Run Without Debugging** (`Ctrl+F5`).

### 6.2 .NET CLI

```bash
dotnet build SpecPOS.sln
dotnet run --project SpecPOS/SpecPOS.csproj
# atau langsung exe hasil build:
SpecPOS/bin/Debug/net10.0-windows/SpecPOS.exe
```

### 6.3 Output Build

Hasil build menyalin `Assets/` ke folder output (`CopyToOutputDirectory = PreserveNewest`), sehingga
aplikasi membaca `bin/Debug/<tfm>/Assets/data_barang.json`, **bukan** file sumber di repository.

---

## 7. Alur Penggunaan (Golden Path)

```
FormSplash  →  FormMain (Dashboard)
     ↓ menu/toolbar Transaksi Baru
FormTransaksi: pilih produk (double-click baris)
     ↓
FormPilihSerial: pilih nomor seri + qty  →  OK (DialogResult.OK)
     ↓
Baris masuk keranjang, subtotal/PPN/total dihitung
     ↓ tombol "Bayar / Proses Pembayaran"
FormPembayaran: metode, nominal, referensi  →  OK
     ↓
FormStruk: struk teks  →  Selesai
     ↓
MessageBox Information "Transaksi berhasil"
     ↓
FormRiwayat (tab): transaksi baru langsung tampil (Segarkan)
```

Menu lain: **File → Keluar** (konfirmasi YesNo), **Bantuan → Panduan Penggunaan**, **Bantuan → Tentang SpecPOS**.

---

## 8. Screenshot

Folder `Docs/screenshots/` sengaja dikosongkan dan **diisi manual** oleh praktikan, karena screenshot
harus diambil dari mesin dan resolusi presenter. Nama file yang diharapkan:

| File | Isi |
| --- | --- |
| `01_splash.png` | FormSplash saat loading |
| `02_main_dashboard.png` | FormMain tab Dashboard (statistik SKU/serial) |
| `03_master_barang.png` | FormMasterBarang (CRUD + daftar serial) |
| `04_transaksi.png` | FormTransaksi dengan keranjang terisi |
| `05_pilih_serial.png` | Dialog FormPilihSerial |
| `06_pembayaran.png` | Dialog FormPembayaran (kembalian) |
| `07_struk.png` | FormStruk |
| `08_riwayat.png` | FormRiwayat dengan hasil filter |
| `09_about.png` | FormAbout (identitas kelompok) |

Setelah diisi, tambahkan ke Git dengan `git add Docs/screenshots/` lalu commit.

---

## 9. Asumsi & Keterbatasan

1. **Target framework `net10.0-windows`.** Spesifikasi menyebut .NET 8, namun di mesin pengembang
   **tidak terpasang .NET 8 SDK/runtime** (terpasang: SDK 10.0.400 & 11.0.100, WindowsDesktop 10.x & 11.0.0).
   Seluruh kode WinForms yang dipakai bersifat standar (`Label`, `DataGridView`, `PrintDocument`,
   `System.Text.Json`), sehingga **dapat dikompilasi ulang tanpa perubahan kode** dengan mengubah
   `<TargetFramework>` menjadi `net8.0-windows` selama .NET 8 SDK dipasang.
2. **Build diverifikasi dengan `dotnet build`**, bukan dari dalam Visual Studio. Hasil:
   **0 Warning(s), 0 Error(s)**.
3. **Riwayat transaksi bersifat in-memory** (`FormTransaksi.RiwayatTransaksi`). Data transaksi hilang
   saat aplikasi ditutup; hanya perubahan stok/serial yang ditulis kembali ke JSON. Ini disengaja agar
   tidak ada file database kedua di luar struktur folder yang diwajibkan.
4. **Cetak struk butuh printer.** Pada mesin pengujian tidak ada printer terpasang, sehingga tombol
   **Cetak Struk** menampilkan `MessageBox` Warning dan struk tetap dapat dibaca/disalin manual.
5. **Ukuran file `.Designer.cs`** melebihi batas gaya 400 baris karena seluruh layout dibuat manual
   (bukan hasil wizard Visual Studio). File logika `FormMasterBarang.cs` (463 baris) dan
   `FormTransaksi.cs` (420 baris) juga sedikit melebihi batas; keduanya tidak dipecah karena struktur
   folder `Forms/` sudah dibakukan (1 form = 1 `.cs` + 1 `.Designer.cs` + 1 `.resx`).
6. **Tidak ada database server, API online, cloud, atau model AI** sesuai batasan tugas.
7. **Tidak ada paket NuGet tambahan**; hanya `System.Text.Json` bawaan SDK.

---

## 10. Hasil Pengujian Manual

| # | Skenario | Hasil |
| --- | --- | --- |
| 1 | Aplikasi start dari `FormSplash` lalu auto-transition ke `FormMain` | ✅ Berhasil |
| 2 | Dashboard: ringkasan 65 SKU / 119 unit / indikator `ProgressBar` | ✅ Sesuai data JSON |
| 3 | Double-click produk → `FormPilihSerial` menampilkan serial unik | ✅ Berhasil |
| 4 | Keranjang: subtotal Rp 8.500.000, PPN 11% = Rp 935.000, total Rp 9.435.000 | ✅ Perhitungan benar |
| 5 | `FormPembayaran`: kembalian, validasi nominal kurang, uang pas | ✅ Berhasil |
| 6 | `FormStruk`: tanggal Indonesia + jam (titik dua benar) + status garansi | ✅ `Kamis, 11 Desember 2026 00:47:27` |
| 7 | Setelah transaksi, tab **Riwayat** langsung menampilkan nota baru | ✅ `Menampilkan 1 transaksi` |
| 8 | `FormAbout`: identitas kampus, dosen, 3 anggota kelompok | ✅ Lengkap |
| 9 | Clock realtime (Timer 1 detik) di seluruh form | ✅ Format `HH:mm:ss` |
| 10 | Keluar aplikasi dengan konfirmasi `YesNo` | ✅ Berhasil |
| 11 | `dotnet build SpecPOS.sln` | ✅ 0 Warning, 0 Error |
| 12 | Cetak struk tanpa printer | ⚠️ MessageBox Warning (sesuai ekspektasi) |

---

## 11. Repository

- Remote: `https://github.com/ramaekayudha/UTS_PemVis` (private)
- Branch: `main`
- `.gitignore` **tidak diubah** — artefak build (`bin/`, `obj/`, `.vs/`, `*.user`) tidak ikut ter-commit.

---

## 12. Kredit

Dibuat untuk memenuhi kriteria UTS **Pemrograman Visual** — Kelas **IF103**,
Program Studi **PJJ Informatika S1**, **UNIVERSITAS SIBER ASIA (UNSIA)**.

© 2026 Kelompok 8 — Rama Eka Yudha · Aditya Nanda · Febryadi Artha Diansyah
