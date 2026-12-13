# Peta Kriteria UTS — RAF Projects v1.0.0

Dokumen ini memetakan **10 kriteria penilaian UTS Pemrograman Visual** ke bukti nyata di dalam kode.
Semua referensi format `file:baris` merujuk pada file di folder `RAF_Projects/`.

> **Catatan redesign UI:** sejak versi ini `FormMain` memakai shell **MenuStrip + Sidebar + Header +
> Content Panel** (TabControl dan ToolStrip sudah dihapus), dan tiga halaman kerja diubah menjadi
> `UserControl`: `UcDashboard`, `UcTransaksi`, `UcMasterBarang`, `UcRiwayat`. Logika bisnis, skema
> JSON, dan perhitungan POS tidak berubah.

**Ringkasan pencapaian**

| Kriteria | Status | Bukti singkat |
| --- | --- | --- |
| 1. Kontrol standar | ✅ | 13 jenis kontrol wajib dipakai |
| 2. Kontrol container | ✅ | GroupBox, Panel, TableLayoutPanel, SplitContainer, FlowLayoutPanel |
| 3. ≥ 15 event handler | ✅ | 75 metode handler, 77 baris wiring |
| 4. MessageBox 4 jenis | ✅ | Information, Warning, Error, YesNo/Question |
| 5. ≥ 5 form | ✅ | 6 Form + 4 UserControl |
| 6. Custom dialog `ShowDialog()` | ✅ | 4 dialog modal + `DialogResult` + properti publik |
| 7. Field / lokal / parameter | ✅ | digunakan di seluruh halaman |
| 8. Konstanta `const` | ✅ | 6 konstanta wajib di `DataManager` |
| 9. Aritmetika `+ - * / %` | ✅ | perhitungan POS |
| 10. ≥ 3 enum | ✅ | 5 enum |

---

## Kriteria 1 — Penggunaan Kontrol Standar (13 jenis)

| Kontrol | Dipakai di | Contoh variabel & referensi |
| --- | --- | --- |
| `Label` | semua halaman | `lblJudul` — `Forms/FormAbout.Designer.cs:55`, `lblTotal` — `Forms/UcTransaksi`, `lblJam` — `Forms/FormMain.Designer.cs` |
| `TextBox` | MasterBarang, Pembayaran, Transaksi | `txtKode` — `Forms/UcMasterBarang.Designer.cs:73` |
| `ComboBox` | MasterBarang, Pembayaran, Transaksi | `cmbKategori` — `Forms/UcMasterBarang.Designer.cs:77` |
| `RadioButton` | Transaksi | `rdoTunai`, `rdoTransfer`, `rdoQRIS`, `rdoKartuDebit`, `rdoKartuKredit` — `Forms/UcTransaksi.Designer.cs:96` |
| `CheckBox` | MasterBarang, Riwayat, Transaksi | `chkSinkron` — `Forms/UcMasterBarang.Designer.cs:97` |
| `NumericUpDown` | MasterBarang, Pembayaran, Transaksi | `numStok` — `Forms/UcMasterBarang.Designer.cs:83` |
| `MaskedTextBox` | Pembayaran | `mtbReferensi` — `Forms/FormPembayaran.Designer.cs:58` |
| `DataGridView` | About, MasterBarang, Riwayat, Transaksi | `dgvBarang` — `Forms/UcMasterBarang.Designer.cs:110`, `dgvKeranjang` — `Forms/UcTransaksi.Designer.cs:79`, `dgvRiwayat` — `Forms/UcRiwayat.Designer.cs:47` |
| `PictureBox` | Main, Splash, About, dialog | `picUnsia` — `Forms/FormMain.Designer.cs:88`, `picLogo` — `Forms/FormSplash.Designer.cs:26` |
| `ProgressBar` | Dashboard, Splash | `prgSku`, `prgSerial` — `Forms/UcDashboard.Designer.cs:77`, `prgLoad` — `Forms/FormSplash.Designer.cs:31` |
| `Timer` | Main, About, Splash, dialog | `tmrJam` (clock realtime) — `Forms/FormMain.Designer.cs:95`, `tmrSplash` — `Forms/FormSplash.cs:31` |
| `DateTimePicker` | Riwayat | `dtpDari`, `dtpSampai` — `Forms/UcRiwayat.Designer.cs:40` |
| `ListBox` | MasterBarang, PilihSerial | `lstSerial` — `Forms/UcMasterBarang.Designer.cs:94`, `Forms/FormPilihSerial.Designer.cs:45` |

Kontrol tambahan di luar daftar wajib: `RichTextBox` (`Forms/FormStruk.Designer.cs:40`),
`ContextMenuStrip` (`Forms/UcRiwayat.Designer.cs:54`), `MenuStrip`/`StatusStrip`
(`Forms/FormMain.Designer.cs:58, 91`), `TableLayoutPanel` (`Forms/FormMain.Designer.cs:76`),
`PrintDocument` (`Forms/FormStruk.Designer.cs:46`).

---

## Kriteria 2 — Kontrol Container

| Container | Lokasi | Fungsi |
| --- | --- | --- |
| `GroupBox` | `UcDashboard.grpRingkasan`, `grpIndikator`; `UcMasterBarang.grpData`, `grpSerial`, `grpAksi`; `UcTransaksi.grpMetode`, `grpBayar`; `FormAbout.grpIdentitas`, `grpKelompok` | mengelompokkan field |
| `Panel` | `FormMain.pnlSidebar`, `pnlHeader`, `pnlContent` — `Forms/FormMain.Designer.cs:75, 84, 90`; `pnlIsi`, `pnlTombol` (`FormAbout`); `pnlInfo` (`UcMasterBarang`) | region layout |
| `TableLayoutPanel` | `FormMain.tlpSidebar` — `Forms/FormMain.Designer.cs:76`; `UcDashboard.tlpDash`, `tlpRingkasan`, `tlpIndikator` — `Forms/UcDashboard.Designer.cs:50, 54, 75`; `UcRiwayat.tlpFilter` — `Forms/UcRiwayat.Designer.cs:38`; `UcTransaksi.tlpBayar` — `Forms/UcTransaksi.Designer.cs:102`; `UcMasterBarang.tlpData`, `tlpSerial`, `tlpAksi` — `Forms/UcMasterBarang.Designer.cs:71, 91, 99` | pengganti koordinat X/Y: kolom/baris otomatis, anti tumpang-tindih |
| `SplitContainer` | `UcMasterBarang.splitMaster` — `Forms/UcMasterBarang.Designer.cs:68`; `UcTransaksi.splitTerjual` — `Forms/UcTransaksi.Designer.cs:66` | pemecah daftar ↔ detail |
| `FlowLayoutPanel` | `UcTransaksi.flpAksiKeranjang`, `flpMetode`, `flpAksiBayar` — `Forms/UcTransaksi.Designer.cs:91, 95, 111`; `UcMasterBarang.flpKiri`, `flpSerial`, `flpAksi` — `Forms/UcMasterBarang.Designer.cs:69, 95, 102` | baris tombol/field yang wrap otomatis |

Navigasi antar halaman tidak lagi memakai `TabControl`, melainkan satu method pada `FormMain`:

```csharp
// Forms/FormMain.cs:100 — ShowView()
if (_viewAktif != null) pnlContent.Controls.Remove(_viewAktif);

pnlContent.Controls.Clear();
view.Dock = DockStyle.Fill;
pnlContent.Controls.Add(view);
_viewAktif = view;

lblFormTitle.Text = title;
```

Empat tombol sidebar (`FormMain.Designer.cs:80-83`) memanggil `Navigasi()` →
`ThemeHelper.SetNavAktif()` sehingga hanya tombol aktif berwarna `#FF6F00` dan sisanya
kembali transparan di atas sidebar `#0D47A1`.

---

## Kriteria 3 — Event Handler (≥ 15)

**Total: 75 metode handler event, 77 baris wiring `+= new ...EventHandler`**
(dihitung dengan `grep -Ec "private (static )?void [A-Za-z0-9_]+\(object "` pada `Forms/*.cs`).

| Kelas | Jumlah | Contoh handler (file:baris) |
| --- | --- | --- |
| `FormMain` | 19 | `FormMain_Load` (`FormMain.cs:28`), `btnNavTransaksi_Click` (`:162`), `mnuTentang_Click` (`:258`), `tmrJam_Tick` (`:147`), `FormMain_FormClosing` (`:265`) |
| `UcMasterBarang` | 12 | `btnSimpan_Click` (`UcMasterBarang.cs:140`), `dgvBarang_CellClick` (`:335`), `txtCari_KeyDown` (`:325`), `numStok_ValueChanged` (`:421`), `chkSinkron_CheckedChanged` (`:413`) |
| `UcTransaksi` | 12 | `dgvProduk_CellDoubleClick` (`UcTransaksi.cs:220`), `btnBayar_Click` (`:352`), `numDiskon_ValueChanged` (`:482`), `rdoMetode_CheckedChanged` (`:488`), `txtCariProduk_KeyDown` (`:513`) |
| `UcRiwayat` | 9 | `dgvRiwayat_CellDoubleClick` (`UcRiwayat.cs:132`), `dtpDari_ValueChanged` (`:118`), `mnuLihatStruk_Click` (`:140`), `chkSukses_CheckedChanged` (`:112`) |
| `FormPembayaran` | 7 | `btnOK_Click` (`FormPembayaran.cs:85`), `btnUangPas_Click` (`:68`), `numBayar_ValueChanged` (`:53`), `cmbMetode_SelectedIndexChanged` (`:74`) |
| `FormStruk` | 5 | `btnCetak_Click` (`FormStruk.cs:125`), `printStruk_PrintPage` (`:166`), `btnTutup_Click` (`:184`) |
| `FormPilihSerial` | 5 | `btnPilih_Click` (`FormPilihSerial.cs:51`), `lstSerial_DoubleClick` (`:66`), `btnBatal_Click` (`:72`) |
| `FormAbout` | 3 | `FormAbout_Load` (`FormAbout.cs:16`), `tmrJam_Tick` (`:37`), `btnTutup_Click` (`:43`) |
| `UcDashboard` | 1 | `UcDashboard_Load` (`UcDashboard.cs:22`) |
| `FormSplash` | 2 | `FormSplash_Load` (`FormSplash.cs:19`), `tmrSplash_Tick` (`FormSplash.cs:31`) |

Jenis event yang dimanfaatkan: `Click`, `DoubleClick`, `Load`, `Tick`, `ValueChanged`,
`SelectedIndexChanged`, `CheckedChanged`, `KeyDown`, `FormClosing`, `PrintPage`.

---

## Kriteria 4 — MessageBox dalam Alur Nyata

| Jenis | Contoh pemicu | Referensi |
| --- | --- | --- |
| **Error** | file `data_barang.json` tidak ditemukan / gagal parse saat `FormMain` load | `Forms/FormMain.cs:58`, `Forms/FormMain.cs:72` |
| **Warning** | katalog kosong, stok habis, unit ganda, keranjang kosong, nominal bayar kurang, tidak ada printer | `Forms/FormMain.cs:80`, `Forms/UcTransaksi.cs:229,266,274,356`, `Forms/FormPembayaran.cs:89,99,108`, `Forms/FormStruk.cs:129` |
| **Information** | transaksi berhasil, sesi logout, data tersimpan | `Forms/UcTransaksi.cs:371,413,426`, `Forms/FormMain.cs:191`, `Forms/UcMasterBarang.cs:205,262` |
| **YesNo (Question)** | konfirmasi keluar aplikasi, konfirmasi hapus barang/unit, pre-order | `Forms/FormMain.cs:180,269`, `Forms/UcTransaksi.cs:237,431`, `Forms/UcMasterBarang.cs:167,176,277` |

Contoh (konfirmasi logout pada `FormMain`):

```csharp
// Forms/FormMain.cs:180-182
DialogResult jawab = MessageBox.Show(
    "Akhiri sesi Admin dan kosongkan transaksi berjalan?",
    "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
```

Total **53 pemanggilan `MessageBox.Show`** tersebar di 8 kelas UI.

---

## Kriteria 5 — Jumlah Form (≥ 5, dibuat 6 Form + 4 UserControl)

| # | Kelas | File | Mode tampil |
| --- | --- | --- | --- |
| 1 | `FormSplash` | `Forms/FormSplash.cs` + `.Designer.cs` + `.resx` | startup, auto-close |
| 2 | `FormMain` | `Forms/FormMain.cs` + `.Designer.cs` + `.resx` | `WindowState = Maximized`, shell sidebar |
| 3 | `UcDashboard` | `Forms/UcDashboard.cs` + `.Designer.cs` | `UserControl` di `pnlContent` |
| 4 | `UcMasterBarang` | `Forms/UcMasterBarang.cs` + `.Designer.cs` | `UserControl` di `pnlContent` |
| 5 | `UcTransaksi` | `Forms/UcTransaksi.cs` + `.Designer.cs` | `UserControl` di `pnlContent` |
| 6 | `UcRiwayat` | `Forms/UcRiwayat.cs` + `.Designer.cs` | `UserControl` di `pnlContent` |
| 7 | `FormPembayaran` | `Forms/FormPembayaran.cs` | dialog modal |
| 8 | `FormStruk` | `Forms/FormStruk.cs` | dialog modal |
| 9 | `FormAbout` | `Forms/FormAbout.cs` | dialog modal |
| 10 | `FormPilihSerial` | `Forms/FormPilihSerial.cs` | dialog modal |

Halaman ditanam ke Content Panel sebagai `UserControl` (bukan lagi child `Form`), sehingga
tidak ada `TopLevel`/`FormBorderStyle` hack dan Focus serta `ShowDialog(this)` tetap berfungsi:

```csharp
// Forms/FormMain.cs:88-96 — PasangView()
_ucDashboard = new UcDashboard();
_ucTransaksi = new UcTransaksi();
_ucMaster = new UcMasterBarang();
_ucRiwayat = new UcRiwayat();

_ucMaster.DataBerubah += FormAnak_DataBerubah;
_ucTransaksi.TransaksiSelesai += FormTransaksi_TransaksiSelesai;
```

---

## Kriteria 6 — Custom Dialog (`ShowDialog()` + `DialogResult` + Properti Publik)

| Dialog | Dipanggil dari | Properti hasil | Penanganan `DialogResult` |
| --- | --- | --- | --- |
| `FormPilihSerial` | `Forms/UcTransaksi.cs:248` | `SelectedSerial`, `SelectedQty` | `if (pilih.ShowDialog(this) != DialogResult.OK) return;` |
| `FormPembayaran` | `Forms/UcTransaksi.cs:369` | `Kembalian`, `TotalBayar`, `Metode`, `Referensi` | `if (dlg.ShowDialog(this) != DialogResult.OK)` |
| `FormStruk` | `Forms/UcTransaksi.cs:407`, `Forms/UcRiwayat.cs:156` | — (tampil & cetak) | mode modal |
| `FormAbout` | `Forms/FormMain.cs:258` | — (informasi) | mode modal |

`UserControl` mengimplementasikan `IWin32Window`, jadi `dlg.ShowDialog(this)` dari halaman
`UcTransaksi`/`UcRiwayat` tetap memusatkan dialog ke jendela induk.

Contoh dialog menolak menutup saat validasi gagal (`DialogResult.None`) lalu mengembalikan hasil:

```csharp
// Forms/FormPembayaran.cs:87-92 dan :130
if (cmbMetode.SelectedIndex < 0)
{
    MessageBox.Show("Metode pembayaran belum dipilih.", "Data belum lengkap",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
    DialogResult = DialogResult.None;   // dialog tetap terbuka
    return;
}
...
JumlahBayar = bayar;
Kembalian = kembali;
Metode = metode;
DialogResult = DialogResult.OK;
```

---

## Kriteria 7 — Field, Variabel Lokal, Parameter

**Field (instance/static)**

```csharp
// Forms/UcTransaksi.cs:12-14
private List<Barang> _daftarBarang = new();
private List<TransaksiItem> _keranjang = new();
private decimal _totalTerakhir = 0m;

// Forms/FormPembayaran.cs:10
private readonly decimal _total;

// Forms/FormMain.cs:12-18
private UcDashboard _ucDashboard;
private UcTransaksi _ucTransaksi;
private UcMasterBarang _ucMaster;
private UcRiwayat _ucRiwayat;
private UserControl _viewAktif;
private bool _bolehTutup = false;
```

**Variabel lokal**

```csharp
// Forms/UcTransaksi.cs:205-210
decimal subtotal = 0m;
decimal diskon = subtotal * numDiskon.Value / 100m;
decimal pajak  = subtotal * (decimal)DataManager.PPN;
decimal total  = subtotal - diskon + pajak;
```

**Parameter (termasuk `params`, default value, dan `ref`-style objek)**

```csharp
// Helpers/ThemeHelper.cs:197, :233
public static void PasangSidebar(Panel sidebar, PictureBox picLogo, Label lblMerek, params Button[] navs)
public static void SetNavAktif(Button aktif, params Button[] semua)

// Helpers/Validator.cs:28
public static bool IsUniqueKode(List<Barang> list, string kode, string excludeKode = null)

// Forms/FormPembayaran.cs:19
public FormPembayaran(decimal total)
```

---

## Kriteria 8 — Konstanta (`const`)

```csharp
// Models/DataManager.cs:11-16
public const double PPN = 0.11;
public const double DISKON_MAKS = 0.25;
public const string NAMA_TOKO = "RAF Projects";
public const string TAGLINE = "Point of Sale Spesialis Komputer & Spesifikasi";
public const string VERSI = "1.0.0";
public const string ALAMAT_TOKO = "Jl. Raya Toko Komputer No. 88, Jakarta";
```

```csharp
// Forms/UcDashboard.cs:10 — ambang stok menipis pada kartu indikator
private const int STOK_MENIPIS = 2;

// Forms/UcMasterBarang.cs:9 — ambang yang sama dipakai pada grid master
private const int STOK_MENIPIS = 2;
```

Pemakaian di UI:

```csharp
// Forms/UcTransaksi.cs:37-38
numDiskon.Maximum = (decimal)(DataManager.DISKON_MAKS * 100);
lblPpnTag.Text = "PPN " + ((int)(DataManager.PPN * 100)).ToString() + "%";
```

Konstanta `NAMA_TOKO`, `TAGLINE`, `VERSI`, `ALAMAT_TOKO` dipakai pada header struk (`Forms/FormStruk.cs`),
footer tiap halaman, dan merek pada sidebar (`ThemeHelper.PasangSidebar`).

---

## Kriteria 9 — Operator Aritmetika

| Operator | Baris kode | Konteks bisnis |
| --- | --- | --- |
| `+` | `Forms/UcTransaksi.cs:206` — `subtotal += item.Harga;` | menjumlah harga item keranjang |
| `-` | `Forms/FormPembayaran.cs:61` — `decimal kembalian = numBayar.Value - _total;` | menghitung uang kembalian |
| `*` | `Forms/UcTransaksi.cs:208` — `subtotal * numDiskon.Value / 100m` | nilai diskon |
| `/` | `Forms/UcDashboard.cs:69` — `int rataUnit = sku > 0 ? unit / sku : 0;` | rata-rata unit per SKU |
| `%` | `Forms/UcDashboard.cs:70` — `int sisaUnit = sku > 0 ? unit % sku : 0;` | sisa unit pembagian |
| `+ - *` gabungan | `Forms/UcTransaksi.cs:210` — `subtotal - diskon + pajak` | total tagihan |

```csharp
// Forms/UcDashboard.cs:69-75 — kartu ringkasan penjualan
int rataUnit = sku > 0 ? unit / sku : 0;
int sisaUnit = sku > 0 ? unit % sku : 0;
lblValRata.Text = rataUnit.ToString("N0", CULTURE_ID) + " unit (sisa "
    + sisaUnit.ToString("N0", CULTURE_ID) + ")";
```

```csharp
// Forms/UcMasterBarang.cs:466 — persentase sebaran kategori
int persen = total > 0 ? jumlah * 100 / total : 0;
```

---

## Kriteria 10 — Enum

```csharp
// Models/Enums.cs:5  KategoriBarang  (13 nilai: Laptop ... Lainnya)
// Models/Enums.cs:22 MetodePembayaran (Tunai, Transfer, QRIS, KartuDebit, KartuKredit)
// Models/Enums.cs:31 StatusTransaksi (Sukses, Batal, Pending)
// Models/Enums.cs:38 StatusGaransi   (Aktif, Kadaluarsa, Void)
// Models/Enums.cs:45 StatusStok      (Tersedia, Menipis, Habis, PreOrder)
```

Pemakaian:

```csharp
// Forms/UcMasterBarang.cs:33 — isi ComboBox dari enum
foreach (string nama in Enum.GetNames(typeof(KategoriBarang))) cmbKategori.Items.Add(nama);

// Forms/UcMasterBarang.cs:187 — index ComboBox dipetakan kembali ke enum
Kategori = (KategoriBarang)cmbKategori.SelectedIndex,

// Forms/UcTransaksi.cs:545 — agregasi omzet memakai perbandingan enum
if (t.Status == StatusTransaksi.Sukses && t.Tanggal.Date == hari.Date) omzet += t.Total;

// Forms/UcTransaksi.cs:235 — status PreOrder memicu konfirmasi
if (b.StatusStok == StatusStok.PreOrder) { ... }
```

`KategoriBarang` menjadi sumber data `ComboBox` filter kategori, `StatusStok` dihitung otomatis dari
jumlah stok, dan `StatusGaransi` ditampilkan pada struk (`Garansi s/d 11-12-2028 (Aktif)`).

---

## Bukti Tambahan (Di luar 10 kriteria)

| Aspek | Bukti |
| --- | --- |
| Desain sistem warna & font | primary `#0D47A1`, accent `#FF6F00`, background `#F5F5F5`, teks `#212121`, Segoe UI — terpusat di `Helpers/ThemeHelper.cs:13-20` |
| Shell modern | `MenuStrip` putih (teks hitam) + `Panel` sidebar 220 px + `Panel` header 60 px (judul + jam + logo UNSIA tinggi 35) + `pnlContent` `#F5F5F5` — `Forms/FormMain.Designer.cs` |
| Pusat tema | `ThemeHelper.PasangSidebar`, `PasangHeaderPutih`, `SetNavAktif`, `Warnai`, `WarnaiGrid`, `PasangIkon` dipakai FormMain, 4 UserControl, dan seluruh dialog |
| Anti-flicker | `DoubleBuffered = true` pada `FormMain.cs:23`, `UcDashboard.cs:19`, `UcTransaksi.cs:21`, `UcMasterBarang.cs:21`, `UcRiwayat.cs:12`, serta `FormSplash`, `FormAbout`, `FormPembayaran`, `FormPilihSerial`, `FormStruk` |
| Layout tanpa koordinat | Dashboard, Master Barang, Transaksi, Riwayat disusun dari `TableLayoutPanel` + `Dock`/`Anchor`; tidak ada `Location = new Point(x, y)` pada halaman tersebut |
| Ikon aplikasi | `<ApplicationIcon>Assets\app.ico</ApplicationIcon>` pada `RAF_Projects.csproj` + `ThemeHelper.PasangIkon(this)` di tiap `Form_*Load` |
| Footer seragam | `lblFooter` = `RAF Projects v1.0.0 \| © 2026 Kelompok 8` dan `lblStatusVersi` pada StatusStrip |
| Culture Indonesia | `Program.cs:18-25` mengatur `CultureInfo.GetCultureInfo("id-ID")`; `Helpers/CurrencyHelper.cs:8-11` format `Rp N0` |
| Tanpa path absolut | `Models/DataManager.cs:36-46` berbasis `AppDomain.CurrentDomain.BaseDirectory` |
| Try-catch pada IO/parse | `Forms/FormMain.cs:52-73`, `Forms/UcMasterBarang.cs:124-137`, `Forms/UcTransaksi.cs:338-349`, `Models/DataManager.cs:49-62`, `Forms/FormStruk.cs` (deteksi printer) |
| Data | 65 SKU, 119 unit, 119 nomor seri unik, 13 kategori pada `Assets/data_barang.json` |
