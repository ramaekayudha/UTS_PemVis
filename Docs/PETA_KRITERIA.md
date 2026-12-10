# Peta Kriteria UTS — SpecPOS v1.0.0

Dokumen ini memetakan **10 kriteria penilaian UTS Pemrograman Visual** ke bukti nyata di dalam kode.
Semua referensi format `file:baris` merujuk pada file di folder `SpecPOS/`.

**Ringkasan pencapaian**

| Kriteria | Status | Bukti singkat |
| --- | --- | --- |
| 1. Kontrol standar | ✅ | 13 jenis kontrol wajib dipakai |
| 2. Kontrol container | ✅ | GroupBox, Panel, TabControl, SplitContainer, FlowLayoutPanel |
| 3. ≥ 15 event handler | ✅ | 78 metode handler, 80 baris wiring |
| 4. MessageBox 4 jenis | ✅ | Information, Warning, Error, YesNo/Question |
| 5. ≥ 5 form | ✅ | 9 form |
| 6. Custom dialog `ShowDialog()` | ✅ | 4 dialog modal + `DialogResult` + properti publik |
| 7. Field / lokal / parameter | ✅ | digunakan di seluruh form |
| 8. Konstanta `const` | ✅ | 5 konstanta wajib di `DataManager` |
| 9. Aritmetika `+ - * / %` | ✅ | perhitungan POS |
| 10. ≥ 3 enum | ✅ | 5 enum |

---

## Kriteria 1 — Penggunaan Kontrol Standar (13 jenis)

| Kontrol | Dipakai di form | Contoh variabel & referensi |
| --- | --- | --- |
| `Label` | semua 9 form | `lblJudul`, `lblTotal`, `lblJam` — `Forms/FormAbout.Designer.cs:51` |
| `TextBox` | MasterBarang, Pembayaran, Transaksi | `txtCari`, `txtKode` — `Forms/FormMasterBarang.Designer.cs:78` |
| `ComboBox` | MasterBarang, Pembayaran, Transaksi | `cmbKategori` — `Forms/FormMasterBarang.Designer.cs:82` |
| `RadioButton` | Transaksi | `rdoTunai`, `rdoTransfer`, `rdoQRIS`, `rdoKartuDebit`, `rdoKartuKredit` — `Forms/FormTransaksi.Designer.cs:99` |
| `CheckBox` | MasterBarang, Riwayat, Transaksi | `chkSinkron` — `Forms/FormMasterBarang.Designer.cs:100` |
| `NumericUpDown` | MasterBarang, Pembayaran, Transaksi | `numStok` — `Forms/FormMasterBarang.Designer.cs:86` |
| `MaskedTextBox` | Pembayaran | `mtbReferensi` — `Forms/FormPembayaran.Designer.cs:58` |
| `DataGridView` | About, MasterBarang, Riwayat, Transaksi | `dgvBarang`, `dgvKeranjang`, `dgvRiwayat` — `Forms/FormAbout.Designer.cs:72` |
| `PictureBox` | semua 9 form | `picLogo`, `picLogoUnsia` — `Forms/FormAbout.Designer.cs:50` |
| `ProgressBar` | Main, Splash | `prgSku`, `prgSerial`, `prgLoad` — `Forms/FormMain.Designer.cs:103` |
| `Timer` | semua 9 form | `tmrJam` (clock realtime), `tmrSplash` — `Forms/FormAbout.Designer.cs:80` |
| `DateTimePicker` | Riwayat | `dtpDari`, `dtpSampai` — `Forms/FormRiwayat.Designer.cs:51` |
| `ListBox` | Main, MasterBarang, PilihSerial | `lstRingkasan`, `lstSerial` — `Forms/FormMain.Designer.cs:100` |

Kontrol tambahan di luar daftar wajib: `RichTextBox` (`Forms/FormStruk.Designer.cs:40`),
`ContextMenuStrip` (`Forms/FormRiwayat.Designer.cs:65`), `MenuStrip`/`ToolStrip`/`StatusStrip`
(`Forms/FormMain.Designer.cs:65, 82, 88`), `PrintDocument` (`Forms/FormStruk.Designer.cs:19, 46`).

---

## Kriteria 2 — Kontrol Container

| Container | Lokasi | Fungsi |
| --- | --- | --- |
| `GroupBox` | `FormMain.grpRingkasan`, `grpIndikator`; `FormMasterBarang.grpData`, `grpSerial`, `grpAksi`; `FormTransaksi.grpMetode`, `grpBayar`; `FormAbout.grpIdentitas`, `grpKelompok` | mengelompokkan field |
| `Panel` | `pnlHeader` di 8 form (header logo + judul + jam), `pnlIsi`, `pnlTombol`, `pnlFilter`, `pnlInfo` | region layout |
| `TabControl` | `FormMain.tabMain` — `Forms/FormMain.Designer.cs:97` | tab Dashboard / Master Barang / Transaksi / Riwayat |
| `SplitContainer` | `FormMasterBarang.splitMaster`, `FormTransaksi.splitTerjual` — `Forms/FormMasterBarang.Designer.cs:75` | pemecah daftar ↔ detail |
| `FlowLayoutPanel` | `FormTransaksi.flpMetode`, `flpBayar`; `FormMasterBarang.flpAksi` — `Forms/FormMasterBarang.Designer.cs:104` | baris tombol/field yang wrap otomatis |

Contoh penataan layout dinamis (break baris pada FlowLayoutPanel):

```csharp
// Forms/FormTransaksi.Designer.cs
this.flpBayar.SetFlowBreak(this.numDiskon, true);
this.flpBayar.SetFlowBreak(this.lblTotal, true);
```

---

## Kriteria 3 — Event Handler (≥ 15)

**Total: 78 metode handler event, 80 baris wiring `+= new ...EventHandler`**
(dihitung dengan `grep -c 'private void [A-Za-z0-9_]*(object '` pada `Forms/*.cs`).

| Form | Jumlah | Contoh handler (file:baris) |
| --- | --- | --- |
| `FormSplash` | 2 | `FormSplash_Load` (`FormSplash.cs:17`), `tmrSplash_Tick` (`FormSplash.cs:26`) |
| `FormMain` | 20 | `FormMain_Load` (`FormMain.cs:22`), `tmrJam_Tick` (`FormMain.cs:117`), `tabMain_SelectedIndexChanged` (`FormMain.cs:176`), `mnuTentang_Click` (`FormMain.cs:263`), `FormMain_FormClosing` (`FormMain.cs:295`) |
| `FormMasterBarang` | 13 | `btnSimpan_Click` (`FormMasterBarang.cs:134`), `dgvBarang_CellClick` (`:322`), `txtCari_KeyDown` (`:312`), `numStok_ValueChanged` (`:408`), `chkSinkron_CheckedChanged` (`:400`) |
| `FormTransaksi` | 13 | `dgvProduk_CellDoubleClick` (`FormTransaksi.cs:104`), `btnBayar_Click` (`:236`), `numDiskon_ValueChanged` (`:353`), `rdoMetode_CheckedChanged` (`:359`), `txtCariProduk_KeyDown` (`:384`) |
| `FormPembayaran` | 7 | `btnOK_Click` (`FormPembayaran.cs:82`), `btnUangPas_Click` (`:65`), `numBayar_ValueChanged` (`:50`), `cmbMetode_SelectedIndexChanged` (`:71`) |
| `FormRiwayat` | 10 | `dgvRiwayat_CellDoubleClick` (`FormRiwayat.cs:127`), `dtpDari_ValueChanged` (`:113`), `mnuLihatStruk_Click` (`:135`), `chkSukses_CheckedChanged` (`:107`) |
| `FormStruk` | 5 | `btnCetak_Click` (`FormStruk.cs:123`), `printStruk_PrintPage` (`:164`), `btnTutup_Click` (`:182`) |
| `FormPilihSerial` | 5 | `btnPilih_Click` (`FormPilihSerial.cs:48`), `lstSerial_DoubleClick` (`:63`), `btnBatal_Click` (`:69`) |
| `FormAbout` | 3 | `FormAbout_Load` (`FormAbout.cs:14`), `tmrJam_Tick` (`:32`), `btnTutup_Click` (`:38`) |

Jenis event yang dimanfaatkan: `Click`, `DoubleClick`, `Load`, `Tick`, `ValueChanged`,
`SelectedIndexChanged`, `CheckedChanged`, `KeyDown`, `FormClosing`, `PrintPage`.

---

## Kriteria 4 — MessageBox dalam Alur Nyata

| Jenis | Contoh pemicu | Referensi |
| --- | --- | --- |
| **Error** | file `data_barang.json` tidak ditemukan / gagal parse saat `FormMain` load | `Forms/FormMain.cs:47`, `Forms/FormMain.cs:60` |
| **Warning** | stok habis, serial belum dipilih, nominal bayar kurang, tidak ada printer | `Forms/FormMain.cs:68`, `Forms/FormPembayaran.cs:87,98,106`, `Forms/FormStruk.cs:129` |
| **Information** | transaksi berhasil, data tersimpan, laporan ditampilkan | `Forms/FormTransaksi.cs:256,293,302`, `Forms/FormMain.cs:198` |
| **YesNo (Question)** | konfirmasi keluar aplikasi, konfirmasi hapus item keranjang | `Forms/FormMain.cs:188,301`, `Forms/FormTransaksi.cs:124,309` |

Contoh (konfirmasi logout pada `FormMain`):

```csharp
// Forms/FormMain.cs:186-188
DialogResult jawab = MessageBox.Show(
    "Akhiri sesi Admin dan kosongkan transaksi berjalan?",
    "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
```

Total **52 pemanggilan `MessageBox.Show`** tersebar di 8 form
(ikon: Warning 28, Information 13, Error 8, Question 3 — tombol: OK 45, YesNo 7).

---

## Kriteria 5 — Jumlah Form (≥ 5, dibuat 9)

| # | Form | File | Mode tampil |
| --- | --- | --- | --- |
| 1 | Splash | `Forms/FormSplash.cs` + `.Designer.cs` + `.resx` | startup, auto-close |
| 2 | Utama | `Forms/FormMain.cs` | `WindowState = Maximized`, `FormBorderStyle.Sizable` |
| 3 | Master Barang | `Forms/FormMasterBarang.cs` | child form di `tabMain` |
| 4 | Transaksi | `Forms/FormTransaksi.cs` | child form di `tabMain` |
| 5 | Pembayaran | `Forms/FormPembayaran.cs` | dialog modal |
| 6 | Struk | `Forms/FormStruk.cs` | dialog modal |
| 7 | Riwayat | `Forms/FormRiwayat.cs` | child form di `tabMain` |
| 8 | Tentang | `Forms/FormAbout.cs` | dialog modal |
| 9 | Pilih Serial | `Forms/FormPilihSerial.cs` | dialog modal |

Anak form disematkan ke `TabPage` dengan:

```csharp
// Forms/FormMain.cs — Sematkan()
anak.TopLevel = false;
anak.FormBorderStyle = FormBorderStyle.None;
anak.Dock = DockStyle.Fill;
halaman.Controls.Add(anak);
anak.Show();
```

---

## Kriteria 6 — Custom Dialog (`ShowDialog()` + `DialogResult` + Properti Publik)

| Dialog | Dipanggil dari | Properti hasil | Penanganan `DialogResult` |
| --- | --- | --- | --- |
| `FormPilihSerial` | `Forms/FormTransaksi.cs:132` | `SelectedSerial`, `SelectedQty` | `if (pilih.ShowDialog(this) != DialogResult.OK) return;` |
| `FormPembayaran` | `Forms/FormTransaksi.cs:253` | `Kembalian`, `TotalBayar`, `Metode`, `Referensi` | `if (dlg.ShowDialog(this) != DialogResult.OK)` |
| `FormStruk` | `Forms/FormTransaksi.cs:282`, `Forms/FormRiwayat.cs:152` | — (tampil & cetak) | mode modal |
| `FormAbout` | `Forms/FormMain.cs:266` | — (informasi) | mode modal |

Contoh dialog menolak menutup saat validasi gagal (`DialogResult.None`) lalu mengembalikan hasil:

```csharp
// Forms/FormPembayaran.cs:84-89 dan :127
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
// Forms/FormTransaksi.cs:12-14
private List<Barang> _daftarBarang = new();
private List<TransaksiItem> _keranjang = new();
private decimal _totalTerakhir = 0m;

// Forms/FormPembayaran.cs:10
private readonly decimal _total;

// Forms/FormMain.cs:11-14
private FormTransaksi _formTransaksi;
private FormMasterBarang _formMaster;
private FormRiwayat _formRiwayat;
private bool _bolehTutup = false;
```

**Variabel lokal**

```csharp
// Forms/FormTransaksi.cs:89-94
decimal subtotal = 0m;
decimal diskon = subtotal * numDiskon.Value / 100m;
decimal pajak  = subtotal * (decimal)DataManager.PPN;
decimal total  = subtotal - diskon + pajak;
```

**Parameter (termasuk `params` dan default value)**

```csharp
// Helpers/Validator.cs:10, :28
public static bool IsEmpty(params TextBox[] textBoxes)
public static bool IsUniqueKode(List<Barang> list, string kode, string excludeKode = null)

// Forms/FormPembayaran.cs:19
public FormPembayaran(decimal total)
```

---

## Kriteria 8 — Konstanta (`const`)

```csharp
// Models/DataManager.cs:11-15
public const double PPN = 0.11;
public const double DISKON_MAKS = 0.25;
public const string NAMA_TOKO = "SpecPOS";
public const string VERSI = "1.0.0";
public const string ALAMAT_TOKO = "Jl. Raya Toko Komputer No. 88, Jakarta";
```

Pemakaian di UI:

```csharp
// Forms/FormTransaksi.cs:36-37
numDiskon.Maximum = (decimal)(DataManager.DISKON_MAKS * 100);
lblPpnTag.Text = "PPN " + ((int)(DataManager.PPN * 100)).ToString() + "%";
```

Konstanta `NAMA_TOKO`, `VERSI`, `ALAMAT_TOKO` dipakai pada header struk (`Forms/FormStruk.cs`)
dan footer `FormAbout`.

---

## Kriteria 9 — Operator Aritmetika

| Operator | Baris kode | Konteks bisnis |
| --- | --- | --- |
| `+` | `Forms/FormTransaksi.cs:90` — `subtotal += item.Harga;` | menjumlah harga item keranjang |
| `-` | `Forms/FormPembayaran.cs:58` — `decimal kembalian = numBayar.Value - _total;` | menghitung uang kembalian |
| `*` | `Forms/FormTransaksi.cs:92` — `subtotal * numDiskon.Value / 100m` | nilai diskon |
| `/` | `Forms/FormMain.cs:147` — `int rataUnit = sku > 0 ? unit / sku : 0;` | rata-rata unit per SKU |
| `%` | `Forms/FormMain.cs:148` — `int sisaUnit = sku > 0 ? unit % sku : 0;` | sisa unit pembagian |
| `+ - *` gabungan | `Forms/FormTransaksi.cs:94` — `subtotal - diskon + pajak` | total tagihan |

```csharp
// Forms/FormMain.cs:146-149 — dashboard ringkasan
int sku = ..., unit = ...;
int rataUnit = sku > 0 ? unit / sku : 0;
int sisaUnit = sku > 0 ? unit % sku : 0;
lstRingkasan.Items.Add("Rata-rata unit per SKU: " + rataUnit + " (sisa " + sisaUnit + " unit)");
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
// Forms/FormPembayaran.cs:36 — isi ComboBox dari enum
foreach (string nama in Enum.GetNames(typeof(MetodePembayaran))) cmbMetode.Items.Add(nama);

// Forms/FormPembayaran.cs:92 — index ComboBox dipetakan kembali ke enum
MetodePembayaran metode = (MetodePembayaran)cmbMetode.SelectedIndex;

// Forms/FormTransaksi.cs:416 — agregasi omzet memakai perbandingan enum
if (t.Status == StatusTransaksi.Sukses && t.Tanggal.Date == hari.Date) omzet += t.Total;
```

`KategoriBarang` menjadi sumber data `ComboBox` filter kategori, `StatusStok` dihitung otomatis dari
jumlah stok, dan `StatusGaransi` ditampilkan pada struk (`Garansi s/d 11-12-2028 (Aktif)`).

---

## Bukti Tambahan (Di luar 10 kriteria)

| Aspek | Bukti |
| --- | --- |
| Desain sistem warna & font | primary `#0D47A1`, accent `#FF6F00`, background `#F5F5F5`, Segoe UI — konstan di seluruh `.Designer.cs` |
| Header seragam | `pnlHeader` + `picLogo` (logo_unsia.png, tinggi 40) + `lblInstitusi` + `lblJudul` + `lblJam` realtime (Timer 1 detik) |
| Footer seragam | `lblFooter` = `SpecPOS v1.0.0 \| © 2026 Kelompok 8` |
| Culture Indonesia | `Program.cs:18-25` mengatur `CultureInfo.GetCultureInfo("id-ID")`; `Helpers/CurrencyHelper.cs:8-11` format `Rp N0` |
| Tanpa path absolut | `Models/DataManager.cs:36-46` berbasis `AppDomain.CurrentDomain.BaseDirectory` |
| Try-catch pada IO/parse | `Forms/FormMain.cs:52-62`, `Models/DataManager.cs:48-58`, `Forms/FormStruk.cs` (deteksi printer) |
| Data | 65 SKU, 119 unit, 119 nomor seri unik, 13 kategori pada `Assets/data_barang.json` |
