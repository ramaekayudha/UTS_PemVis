using RAF_Projects.Helpers;
using RAF_Projects.Models;

namespace RAF_Projects.Forms;

// CRUD barang + manajemen nomor seri unit fisik (Kriteria 2, 3, 4, 7).
public partial class UcMasterBarang : UserControl
{
    private const int STOK_MENIPIS = 2;

    private List<Barang> _daftarBarang = new();
    private bool _sedangEdit = false;
    private string _kodeDiedit = string.Empty;

    // Notifikasi ke FormMain agar dashboard ikut diperbarui.
    public event EventHandler DataBerubah;

    public UcMasterBarang()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    // Load: siapkan combo dari enum dan tampilkan seluruh barang.
    private void UcMasterBarang_Load(object sender, EventArgs e)
    {
        ThemeHelper.Warnai(this);
        lblFooter.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " | © 2026 Kelompok 8";

        _daftarBarang = DataManager.DaftarBarang;

        cmbKategori.Items.Clear();
        foreach (string nama in Enum.GetNames(typeof(KategoriBarang))) cmbKategori.Items.Add(nama);
        cmbKategori.SelectedIndex = 0;

        cmbStatusStok.Items.Clear();
        foreach (string nama in Enum.GetNames(typeof(StatusStok))) cmbStatusStok.Items.Add(nama);
        cmbStatusStok.SelectedIndex = 0;

        MuatGrid(_daftarBarang);
        RingkasPanelData();
    }

    // Tinggi group "Data Barang" diringkas mengikuti isi tabel input, sehingga
    // tidak ada ruang kosong di bawah kotak Deskripsi dan panel kiri tetap
    // menempel ke atas.
    private void RingkasPanelData()
    {
        int lebar = Math.Max(tlpData.Width, 240);
        int tinggiTabel = tlpData.GetPreferredSize(new Size(lebar, 0)).Height;
        int overhead = grpData.Height - grpData.DisplayRectangle.Height;

        if (overhead > 0) grpData.Height = tinggiTabel + overhead;
    }

    // Isi DataGridView dari daftar barang beserta ringkasannya.
    private void MuatGrid(List<Barang> sumber)
    {
        dgvBarang.Rows.Clear();

        int totalUnit = 0;
        int menipis = 0;

        foreach (Barang b in sumber)
        {
            int idx = dgvBarang.Rows.Add(
                b.Kode, b.Nama, b.Kategori.ToString(), b.Spesifikasi,
                CurrencyHelper.ToAngka(b.Harga), b.Stok.ToString(),
                b.GaransiBulan.ToString() + " bln", b.StatusStok.ToString());
            dgvBarang.Rows[idx].Tag = b;

            totalUnit += b.Stok;
            if (b.Stok > 0 && b.Stok <= STOK_MENIPIS) menipis++;
        }

        lblJumlah.Text = "Menampilkan " + sumber.Count.ToString() + " SKU | "
            + totalUnit.ToString() + " unit fisik | "
            + menipis.ToString() + " SKU menipis (<= " + STOK_MENIPIS.ToString() + " unit)";
    }

    // Muat ulang grid dari master data (dipakai FormMain setelah transaksi).
    public void Segarkan()
    {
        _daftarBarang = DataManager.DaftarBarang;
        MuatGrid(_daftarBarang);
    }

    // Kosongkan form dan kembali ke mode tambah barang baru.
    private void BersihkanForm()
    {
        txtKode.Clear();
        txtKode.ReadOnly = false;
        txtNama.Clear();
        txtSpesifikasi.Clear();
        txtDeskripsi.Clear();
        txtSerial.Clear();
        numHarga.Value = 0m;
        numStok.Value = 0m;
        numGaransi.Value = 12m;
        cmbKategori.SelectedIndex = 0;
        cmbStatusStok.SelectedIndex = 0;
        lstSerial.Items.Clear();
        dgvBarang.ClearSelection();
        _sedangEdit = false;
        _kodeDiedit = string.Empty;
    }

    // Ambil objek Barang dari baris grid terpilih.
    private Barang BarangTerpilih()
    {
        if (dgvBarang.CurrentRow == null) return null;
        return dgvBarang.CurrentRow.Tag as Barang;
    }

    // Hitung status stok otomatis: 0 = Habis, <= 2 = Menipis, sisanya Tersedia.
    private StatusStok HitungStatus(int stok)
    {
        if (stok <= 0) return StatusStok.Habis;
        if (stok <= STOK_MENIPIS) return StatusStok.Menipis;
        return StatusStok.Tersedia;
    }

    // Tulis master data ke file JSON, kembalikan false bila gagal.
    private bool SimpanJson()
    {
        try
        {
            DataManager.SaveBarang(DataManager.GetDataBarangPath(), _daftarBarang);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Data berhasil diubah di memori, tetapi gagal disimpan ke file:\n"
                + ex.Message, "Gagal menyimpan file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    // Simpan: validasi input lalu tambahkan barang baru ke master data.
    private void btnSimpan_Click(object sender, EventArgs e)
    {
        if (Validator.IsEmpty(txtKode, txtNama, txtSpesifikasi, txtDeskripsi))
        {
            MessageBox.Show("Kode, nama, spesifikasi, dan deskripsi wajib diisi.",
                "Input belum lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (numHarga.Value <= 0m)
        {
            MessageBox.Show("Harga jual harus lebih besar dari Rp 0.",
                "Harga tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string kode = txtKode.Text.Trim().ToUpper();
        if (!Validator.IsUniqueKode(_daftarBarang, kode))
        {
            MessageBox.Show("Kode " + kode + " sudah dipakai barang lain.",
                "Kode duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        List<string> serial = AmbilSerialDariList();
        if (serial.Count == 0)
        {
            DialogResult yakin = MessageBox.Show(
                "Barang ini belum punya nomor seri unit fisik. Lanjutkan simpan?",
                "Tanpa nomor seri", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (yakin != DialogResult.Yes) return;
        }

        int stok = chkSinkron.Checked ? serial.Count : (int)numStok.Value;
        if (!chkSinkron.Checked && stok != serial.Count)
        {
            DialogResult yakin = MessageBox.Show(
                "Stok (" + stok.ToString() + ") berbeda dari jumlah nomor seri ("
                + serial.Count.ToString() + "). Tetap lanjutkan?",
                "Data tidak sinkron", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (yakin != DialogResult.Yes) return;
        }

        Barang b = new()
        {
            Kode = kode,
            Nama = txtNama.Text.Trim(),
            Kategori = (KategoriBarang)cmbKategori.SelectedIndex,
            Spesifikasi = txtSpesifikasi.Text.Trim(),
            Harga = numHarga.Value,
            Stok = stok,
            GaransiBulan = (int)numGaransi.Value,
            SerialNumbers = serial,
            StatusStok = chkSinkron.Checked
                ? HitungStatus(stok)
                : (StatusStok)cmbStatusStok.SelectedIndex,
            Deskripsi = txtDeskripsi.Text.Trim()
        };

        _daftarBarang.Add(b);
        if (!SimpanJson()) return;

        MuatGrid(_daftarBarang);
        BersihkanForm();
        DataBerubah?.Invoke(this, EventArgs.Empty);
        MessageBox.Show("Barang " + b.Kode + " — " + b.Nama + " berhasil ditambahkan.",
            "Simpan barang", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Edit: perbarui barang yang sedang dibuka di form.
    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (!_sedangEdit)
        {
            MessageBox.Show("Pilih dahulu baris barang pada tabel, lalu klik Simpan untuk "
                + "menambah baru. Gunakan tombol ini untuk menyimpan hasil koreksi.",
                "Tidak ada data yang diedit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Barang lama = DataManager.CariBarang(_kodeDiedit);
        if (lama == null)
        {
            MessageBox.Show("Barang dengan kode " + _kodeDiedit + " tidak ditemukan.",
                "Data hilang", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (Validator.IsEmpty(txtNama, txtSpesifikasi))
        {
            MessageBox.Show("Nama dan spesifikasi tidak boleh kosong.",
                "Input belum lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (numHarga.Value <= 0m)
        {
            MessageBox.Show("Harga jual harus lebih besar dari Rp 0.",
                "Harga tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        List<string> serial = AmbilSerialDariList();
        int stok = chkSinkron.Checked ? serial.Count : (int)numStok.Value;

        lama.Nama = txtNama.Text.Trim();
        lama.Kategori = (KategoriBarang)cmbKategori.SelectedIndex;
        lama.Spesifikasi = txtSpesifikasi.Text.Trim();
        lama.Harga = numHarga.Value;
        lama.Stok = stok;
        lama.GaransiBulan = (int)numGaransi.Value;
        lama.SerialNumbers = serial;
        lama.StatusStok = chkSinkron.Checked
            ? HitungStatus(stok)
            : (StatusStok)cmbStatusStok.SelectedIndex;
        lama.Deskripsi = txtDeskripsi.Text.Trim();

        if (!SimpanJson()) return;

        MuatGrid(_daftarBarang);
        PilihBaris(lama.Kode);
        DataBerubah?.Invoke(this, EventArgs.Empty);
        MessageBox.Show("Perubahan barang " + lama.Kode + " tersimpan.",
            "Update barang", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Hapus: konfirmasi YesNo lalu buang barang dari master data.
    private void btnHapus_Click(object sender, EventArgs e)
    {
        Barang b = _sedangEdit ? DataManager.CariBarang(_kodeDiedit) : BarangTerpilih();
        if (b == null)
        {
            MessageBox.Show("Pilih dahulu barang yang akan dihapus pada tabel.",
                "Belum ada pilihan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult yakin = MessageBox.Show(
            "Hapus barang " + b.Kode + " — " + b.Nama + "?\n"
            + b.Stok + " unit fisik ikut hilang dari katalog.",
            "Konfirmasi hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (yakin != DialogResult.Yes) return;

        _daftarBarang.Remove(b);
        if (!SimpanJson()) return;

        MuatGrid(_daftarBarang);
        BersihkanForm();
        DataBerubah?.Invoke(this, EventArgs.Empty);
        MessageBox.Show("Barang " + b.Kode + " dihapus dari katalog.",
            "Hapus barang", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Batal: bersihkan form dan kembali ke mode tambah.
    private void btnBatal_Click(object sender, EventArgs e)
    {
        BersihkanForm();
        txtCari.Clear();
        MuatGrid(_daftarBarang);
    }

    // Cari: saring tabel berdasarkan kode atau nama (case-insensitive).
    private void btnCari_Click(object sender, EventArgs e)
    {
        string kunci = txtCari.Text.Trim();
        if (kunci.Length == 0)
        {
            MuatGrid(_daftarBarang);
            return;
        }

        List<Barang> hasil = _daftarBarang
            .Where(b => b.Kode.IndexOf(kunci, StringComparison.OrdinalIgnoreCase) >= 0
                     || b.Nama.IndexOf(kunci, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();

        MuatGrid(hasil);
        if (hasil.Count == 0)
        {
            MessageBox.Show("Barang dengan kata kunci \"" + kunci + "\" tidak ditemukan.",
                "Hasil kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Enter pada kolom cari menjalankan tombol Cari.
    private void txtCari_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnCari_Click(sender, e);
        }
    }

    // CellClick: salin data baris ke form dan masuk mode edit.
    private void dgvBarang_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        Barang b = dgvBarang.Rows[e.RowIndex].Tag as Barang;
        if (b == null) return;

        _sedangEdit = true;
        _kodeDiedit = b.Kode;

        txtKode.Text = b.Kode;
        txtKode.ReadOnly = true;
        txtNama.Text = b.Nama;
        cmbKategori.SelectedIndex = (int)b.Kategori;
        txtSpesifikasi.Text = b.Spesifikasi;
        numHarga.Value = Math.Min(b.Harga, numHarga.Maximum);
        numStok.Value = Math.Min(b.Stok, numStok.Maximum);
        numGaransi.Value = Math.Min(b.GaransiBulan, numGaransi.Maximum);
        cmbStatusStok.SelectedIndex = (int)b.StatusStok;
        txtDeskripsi.Text = b.Deskripsi;

        lstSerial.Items.Clear();
        foreach (string sn in b.SerialNumbers) lstSerial.Items.Add(sn);
    }

    // Tambah SN: validasi format, keunikan, lalu masukkan ke ListBox.
    private void btnTambahSerial_Click(object sender, EventArgs e)
    {
        string sn = txtSerial.Text.Trim().ToUpper();
        if (sn.Length < 4)
        {
            MessageBox.Show("Nomor seri minimal 4 karakter tanpa spasi.",
                "Nomor seri pendek", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        foreach (object item in lstSerial.Items)
        {
            if (string.Equals(item.ToString(), sn, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Nomor seri " + sn + " sudah ada pada daftar ini.",
                    "Nomor seri duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        string kodeSementara = _sedangEdit ? _kodeDiedit : txtKode.Text.Trim().ToUpper();
        if (!Validator.IsUniqueSerial(_daftarBarang, sn, kodeSementara))
        {
            MessageBox.Show("Nomor seri " + sn + " sudah dipakai barang lain.",
                "Nomor seri duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        lstSerial.Items.Add(sn);
        txtSerial.Clear();
        txtSerial.Focus();
    }

    // Hapus SN: buang nomor seri terpilih dari ListBox.
    private void btnHapusSerial_Click(object sender, EventArgs e)
    {
        if (lstSerial.SelectedIndex < 0)
        {
            MessageBox.Show("Pilih dahulu nomor seri yang akan dihapus.",
                "Belum ada pilihan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string sn = lstSerial.SelectedItem.ToString();
        lstSerial.Items.RemoveAt(lstSerial.SelectedIndex);
        if (chkSinkron.Checked) numStok.Value = Math.Min(lstSerial.Items.Count, numStok.Maximum);
        MessageBox.Show("Nomor seri " + sn + " dihapus dari daftar. Klik tombol Edit untuk "
            + "menyimpan perubahan.", "Hapus nomor seri",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // CheckBox sinkron: jumlah SN menjadi patokan stok dan status.
    private void chkSinkron_CheckedChanged(object sender, EventArgs e)
    {
        if (!chkSinkron.Checked) return;
        numStok.Value = Math.Min(lstSerial.Items.Count, numStok.Maximum);
        cmbStatusStok.SelectedIndex = (int)HitungStatus(lstSerial.Items.Count);
    }

    // NumericUpDown stok: status ikut berubah bila mode sinkron aktif.
    private void numStok_ValueChanged(object sender, EventArgs e)
    {
        if (chkSinkron.Checked) cmbStatusStok.SelectedIndex = (int)HitungStatus((int)numStok.Value);
    }

    // Kumpulkan nomor seri dari ListBox menjadi List<string>.
    private List<string> AmbilSerialDariList()
    {
        List<string> serial = new();
        foreach (object item in lstSerial.Items) serial.Add(item.ToString());
        return serial;
    }

    // Pilih baris tabel berdasarkan kode barang.
    private void PilihBaris(string kode)
    {
        foreach (DataGridViewRow row in dgvBarang.Rows)
        {
            Barang b = row.Tag as Barang;
            if (b != null && b.Kode == kode)
            {
                dgvBarang.CurrentCell = row.Cells[0];
                return;
            }
        }
    }

    // Statistik kategori: dipakai menu Master > Kategori pada FormMain.
    public void TampilkanStatistikKategori()
    {
        List<string> baris = new();
        int total = _daftarBarang.Count;

        foreach (KategoriBarang kat in Enum.GetValues(typeof(KategoriBarang)))
        {
            int jumlah = 0;
            int unit = 0;
            foreach (Barang b in _daftarBarang)
            {
                if (b.Kategori != kat) continue;
                jumlah++;
                unit += b.Stok;
            }

            if (jumlah == 0) continue;
            int persen = total > 0 ? jumlah * 100 / total : 0;
            baris.Add(kat.ToString().PadRight(12) + jumlah.ToString().PadLeft(3)
                + " SKU | " + unit.ToString().PadLeft(3) + " unit | " + persen.ToString() + "%");
        }

        MessageBox.Show(string.Join(Environment.NewLine, baris)
            + Environment.NewLine + "----------------------"
            + Environment.NewLine + "Total: " + total + " SKU",
            "Sebaran kategori barang", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
