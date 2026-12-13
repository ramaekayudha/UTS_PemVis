namespace RAF_Projects.Forms;

partial class UcDashboard
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TableLayoutPanel tlpDash;
    private System.Windows.Forms.Label lblSambutan;
    private System.Windows.Forms.Label lblSubSambutan;
    private System.Windows.Forms.GroupBox grpRingkasan;
    private System.Windows.Forms.TableLayoutPanel tlpRingkasan;
    private System.Windows.Forms.Label lblTagSku;
    private System.Windows.Forms.Label lblValSku;
    private System.Windows.Forms.Label lblTagUnit;
    private System.Windows.Forms.Label lblValUnit;
    private System.Windows.Forms.Label lblTagRata;
    private System.Windows.Forms.Label lblValRata;
    private System.Windows.Forms.Label lblTagTersedia;
    private System.Windows.Forms.Label lblValTersedia;
    private System.Windows.Forms.Label lblTagMenipis;
    private System.Windows.Forms.Label lblValMenipis;
    private System.Windows.Forms.Label lblTagHabis;
    private System.Windows.Forms.Label lblValHabis;
    private System.Windows.Forms.Label lblPemisih;
    private System.Windows.Forms.Label lblTagTransaksi;
    private System.Windows.Forms.Label lblValTransaksi;
    private System.Windows.Forms.Label lblTagOmzet;
    private System.Windows.Forms.Label lblValOmzet;
    private System.Windows.Forms.Label lblTagTotal;
    private System.Windows.Forms.Label lblValTotal;
    private System.Windows.Forms.GroupBox grpIndikator;
    private System.Windows.Forms.TableLayoutPanel tlpIndikator;
    private System.Windows.Forms.Label lblJudulSku;
    private System.Windows.Forms.ProgressBar prgSku;
    private System.Windows.Forms.Label lblPersenSku;
    private System.Windows.Forms.Label lblJudulSerial;
    private System.Windows.Forms.ProgressBar prgSerial;
    private System.Windows.Forms.Label lblPersenSerial;
    private System.Windows.Forms.Label lblCatatan;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.tlpDash = new System.Windows.Forms.TableLayoutPanel();
        this.lblSambutan = new System.Windows.Forms.Label();
        this.lblSubSambutan = new System.Windows.Forms.Label();
        this.grpRingkasan = new System.Windows.Forms.GroupBox();
        this.tlpRingkasan = new System.Windows.Forms.TableLayoutPanel();
        this.lblTagSku = new System.Windows.Forms.Label();
        this.lblValSku = new System.Windows.Forms.Label();
        this.lblTagUnit = new System.Windows.Forms.Label();
        this.lblValUnit = new System.Windows.Forms.Label();
        this.lblTagRata = new System.Windows.Forms.Label();
        this.lblValRata = new System.Windows.Forms.Label();
        this.lblTagTersedia = new System.Windows.Forms.Label();
        this.lblValTersedia = new System.Windows.Forms.Label();
        this.lblTagMenipis = new System.Windows.Forms.Label();
        this.lblValMenipis = new System.Windows.Forms.Label();
        this.lblTagHabis = new System.Windows.Forms.Label();
        this.lblValHabis = new System.Windows.Forms.Label();
        this.lblPemisih = new System.Windows.Forms.Label();
        this.lblTagTransaksi = new System.Windows.Forms.Label();
        this.lblValTransaksi = new System.Windows.Forms.Label();
        this.lblTagOmzet = new System.Windows.Forms.Label();
        this.lblValOmzet = new System.Windows.Forms.Label();
        this.lblTagTotal = new System.Windows.Forms.Label();
        this.lblValTotal = new System.Windows.Forms.Label();
        this.grpIndikator = new System.Windows.Forms.GroupBox();
        this.tlpIndikator = new System.Windows.Forms.TableLayoutPanel();
        this.lblJudulSku = new System.Windows.Forms.Label();
        this.prgSku = new System.Windows.Forms.ProgressBar();
        this.lblPersenSku = new System.Windows.Forms.Label();
        this.lblJudulSerial = new System.Windows.Forms.Label();
        this.prgSerial = new System.Windows.Forms.ProgressBar();
        this.lblPersenSerial = new System.Windows.Forms.Label();
        this.lblCatatan = new System.Windows.Forms.Label();
        this.tlpDash.SuspendLayout();
        this.grpRingkasan.SuspendLayout();
        this.tlpRingkasan.SuspendLayout();
        this.grpIndikator.SuspendLayout();
        this.tlpIndikator.SuspendLayout();
        this.SuspendLayout();
        //
        // tlpDash
        //
        this.tlpDash.ColumnCount = 2;
        this.tlpDash.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpDash.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpDash.Controls.Add(this.lblSambutan, 0, 0);
        this.tlpDash.Controls.Add(this.lblSubSambutan, 0, 1);
        this.tlpDash.Controls.Add(this.grpRingkasan, 0, 2);
        this.tlpDash.Controls.Add(this.grpIndikator, 1, 2);
        this.tlpDash.Controls.Add(this.lblCatatan, 0, 3);
        this.tlpDash.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpDash.Name = "tlpDash";
        this.tlpDash.RowCount = 4;
        // Baris kartu memakai Absolute yang dihitung ulang di UcDashboard.RingkasKartu(),
        // sehingga isi kartu selalu menempel dan tidak ada ruang kosong di bawah data.
        // Baris terakhir memakai AutoSize agar catatan tidak terdorong ke bawah halaman.
        this.tlpDash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tlpDash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpDash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 360F));
        this.tlpDash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        //
        // lblSambutan
        //
        this.lblSambutan.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblSambutan.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
        this.lblSambutan.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblSambutan.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
        this.lblSambutan.Name = "lblSambutan";
        this.lblSambutan.Text = "Selamat datang, Admin";
        this.lblSambutan.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        this.tlpDash.SetColumnSpan(this.lblSambutan, 2);
        //
        // lblSubSambutan
        //
        this.lblSubSambutan.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblSubSambutan.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblSubSambutan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 6);
        this.lblSubSambutan.Name = "lblSubSambutan";
        this.lblSubSambutan.Text = "Ringkasan operasional toko hari ini";
        this.lblSubSambutan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.tlpDash.SetColumnSpan(this.lblSubSambutan, 2);
        //
        // grpRingkasan
        //
        this.grpRingkasan.Controls.Add(this.tlpRingkasan);
        this.grpRingkasan.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpRingkasan.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.grpRingkasan.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
        this.grpRingkasan.Name = "grpRingkasan";
        this.grpRingkasan.Padding = new System.Windows.Forms.Padding(14, 6, 14, 12);
        this.grpRingkasan.TabStop = false;
        this.grpRingkasan.Text = "Ringkasan Penjualan";
        //
        // tlpRingkasan
        //
        this.tlpRingkasan.AutoSize = true;
        this.tlpRingkasan.ColumnCount = 2;
        this.tlpRingkasan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
        this.tlpRingkasan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRingkasan.Controls.Add(this.lblTagSku, 0, 0);
        this.tlpRingkasan.Controls.Add(this.lblValSku, 1, 0);
        this.tlpRingkasan.Controls.Add(this.lblTagUnit, 0, 1);
        this.tlpRingkasan.Controls.Add(this.lblValUnit, 1, 1);
        this.tlpRingkasan.Controls.Add(this.lblTagRata, 0, 2);
        this.tlpRingkasan.Controls.Add(this.lblValRata, 1, 2);
        this.tlpRingkasan.Controls.Add(this.lblTagTersedia, 0, 3);
        this.tlpRingkasan.Controls.Add(this.lblValTersedia, 1, 3);
        this.tlpRingkasan.Controls.Add(this.lblTagMenipis, 0, 4);
        this.tlpRingkasan.Controls.Add(this.lblValMenipis, 1, 4);
        this.tlpRingkasan.Controls.Add(this.lblTagHabis, 0, 5);
        this.tlpRingkasan.Controls.Add(this.lblValHabis, 1, 5);
        this.tlpRingkasan.Controls.Add(this.lblPemisih, 0, 6);
        this.tlpRingkasan.Controls.Add(this.lblTagTransaksi, 0, 7);
        this.tlpRingkasan.Controls.Add(this.lblValTransaksi, 1, 7);
        this.tlpRingkasan.Controls.Add(this.lblTagOmzet, 0, 8);
        this.tlpRingkasan.Controls.Add(this.lblValOmzet, 1, 8);
        this.tlpRingkasan.Controls.Add(this.lblTagTotal, 0, 9);
        this.tlpRingkasan.Controls.Add(this.lblValTotal, 1, 9);
        this.tlpRingkasan.Dock = System.Windows.Forms.DockStyle.Top;
        this.tlpRingkasan.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.tlpRingkasan.Name = "tlpRingkasan";
        this.tlpRingkasan.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
        this.tlpRingkasan.RowCount = 10;
        for (int i = 0; i <= 9; i++)
        {
            this.tlpRingkasan.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        }
        //
        // lblTagSku
        //
        this.lblTagSku.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagSku.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagSku.Name = "lblTagSku";
        this.lblTagSku.Text = "Total SKU";
        this.lblTagSku.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValSku
        //
        this.lblValSku.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValSku.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblValSku.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblValSku.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValSku.Name = "lblValSku";
        this.lblValSku.Text = "0";
        this.lblValSku.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTagUnit
        //
        this.lblTagUnit.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagUnit.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagUnit.Name = "lblTagUnit";
        this.lblTagUnit.Text = "Total unit fisik";
        this.lblTagUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValUnit
        //
        this.lblValUnit.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValUnit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblValUnit.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblValUnit.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValUnit.Name = "lblValUnit";
        this.lblValUnit.Text = "0";
        this.lblValUnit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTagRata
        //
        this.lblTagRata.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagRata.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagRata.Name = "lblTagRata";
        this.lblTagRata.Text = "Rata-rata unit per SKU";
        this.lblTagRata.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValRata
        //
        this.lblValRata.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValRata.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblValRata.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblValRata.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValRata.Name = "lblValRata";
        this.lblValRata.Text = "0";
        this.lblValRata.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTagTersedia
        //
        this.lblTagTersedia.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagTersedia.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagTersedia.Name = "lblTagTersedia";
        this.lblTagTersedia.Text = "SKU tersedia";
        this.lblTagTersedia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValTersedia
        //
        this.lblValTersedia.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValTersedia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblValTersedia.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblValTersedia.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValTersedia.Name = "lblValTersedia";
        this.lblValTersedia.Text = "0";
        this.lblValTersedia.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTagMenipis
        //
        this.lblTagMenipis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagMenipis.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagMenipis.Name = "lblTagMenipis";
        this.lblTagMenipis.Text = "SKU menipis (<= 2)";
        this.lblTagMenipis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValMenipis
        //
        this.lblValMenipis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValMenipis.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblValMenipis.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValMenipis.Name = "lblValMenipis";
        this.lblValMenipis.Text = "0";
        this.lblValMenipis.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTagHabis
        //
        this.lblTagHabis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagHabis.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagHabis.Name = "lblTagHabis";
        this.lblTagHabis.Text = "SKU habis";
        this.lblTagHabis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValHabis
        //
        this.lblValHabis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValHabis.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblValHabis.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValHabis.Name = "lblValHabis";
        this.lblValHabis.Text = "0";
        this.lblValHabis.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblPemisih
        //
        this.lblPemisih.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.lblPemisih.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblPemisih.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.lblPemisih.Name = "lblPemisih";
        this.lblPemisih.Size = new System.Drawing.Size(300, 1);
        this.tlpRingkasan.SetColumnSpan(this.lblPemisih, 2);
        //
        // lblTagTransaksi
        //
        this.lblTagTransaksi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagTransaksi.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagTransaksi.Name = "lblTagTransaksi";
        this.lblTagTransaksi.Text = "Transaksi hari ini";
        this.lblTagTransaksi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValTransaksi
        //
        this.lblValTransaksi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValTransaksi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblValTransaksi.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblValTransaksi.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValTransaksi.Name = "lblValTransaksi";
        this.lblValTransaksi.Text = "0";
        this.lblValTransaksi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTagOmzet
        //
        this.lblTagOmzet.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagOmzet.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagOmzet.Name = "lblTagOmzet";
        this.lblTagOmzet.Text = "Omzet hari ini";
        this.lblTagOmzet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValOmzet
        //
        this.lblValOmzet.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValOmzet.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblValOmzet.ForeColor = System.Drawing.Color.FromArgb(255, 111, 0);
        this.lblValOmzet.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValOmzet.Name = "lblValOmzet";
        this.lblValOmzet.Text = "Rp 0";
        this.lblValOmzet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTagTotal
        //
        this.lblTagTotal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagTotal.Margin = new System.Windows.Forms.Padding(3, 5, 12, 5);
        this.lblTagTotal.Name = "lblTagTotal";
        this.lblTagTotal.Text = "Total transaksi tercatat";
        this.lblTagTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblValTotal
        //
        this.lblValTotal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblValTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblValTotal.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblValTotal.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
        this.lblValTotal.Name = "lblValTotal";
        this.lblValTotal.Text = "0";
        this.lblValTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // grpIndikator
        //
        this.grpIndikator.Controls.Add(this.tlpIndikator);
        this.grpIndikator.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpIndikator.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.grpIndikator.Margin = new System.Windows.Forms.Padding(10, 4, 0, 0);
        this.grpIndikator.Name = "grpIndikator";
        this.grpIndikator.Padding = new System.Windows.Forms.Padding(14, 6, 14, 12);
        this.grpIndikator.TabStop = false;
        this.grpIndikator.Text = "Indikator Katalog";
        //
        // tlpIndikator
        //
        this.tlpIndikator.AutoSize = true;
        this.tlpIndikator.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.tlpIndikator.ColumnCount = 1;
        this.tlpIndikator.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpIndikator.Controls.Add(this.lblJudulSku, 0, 0);
        this.tlpIndikator.Controls.Add(this.prgSku, 0, 1);
        this.tlpIndikator.Controls.Add(this.lblPersenSku, 0, 2);
        this.tlpIndikator.Controls.Add(this.lblJudulSerial, 0, 3);
        this.tlpIndikator.Controls.Add(this.prgSerial, 0, 4);
        this.tlpIndikator.Controls.Add(this.lblPersenSerial, 0, 5);
        this.tlpIndikator.Dock = System.Windows.Forms.DockStyle.Top;
        this.tlpIndikator.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.tlpIndikator.Name = "tlpIndikator";
        this.tlpIndikator.RowCount = 6;
        this.tlpIndikator.Size = new System.Drawing.Size(300, 176);
        this.tlpIndikator.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpIndikator.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
        this.tlpIndikator.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpIndikator.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpIndikator.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
        this.tlpIndikator.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        //
        // lblJudulSku
        //
        this.lblJudulSku.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblJudulSku.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblJudulSku.Margin = new System.Windows.Forms.Padding(3, 4, 3, 2);
        this.lblJudulSku.Name = "lblJudulSku";
        this.lblJudulSku.Text = "SKU dengan stok tersedia";
        this.lblJudulSku.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // prgSku
        //
        this.prgSku.BackColor = System.Drawing.Color.White;
        this.prgSku.Dock = System.Windows.Forms.DockStyle.Fill;
        this.prgSku.ForeColor = System.Drawing.Color.SeaGreen;
        this.prgSku.Margin = new System.Windows.Forms.Padding(0);
        this.prgSku.Maximum = 100;
        this.prgSku.Name = "prgSku";
        this.prgSku.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
        //
        // lblPersenSku
        //
        this.lblPersenSku.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblPersenSku.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblPersenSku.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblPersenSku.Margin = new System.Windows.Forms.Padding(3, 3, 3, 12);
        this.lblPersenSku.Name = "lblPersenSku";
        this.lblPersenSku.Text = "0%";
        this.lblPersenSku.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblJudulSerial
        //
        this.lblJudulSerial.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblJudulSerial.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblJudulSerial.Margin = new System.Windows.Forms.Padding(3, 4, 3, 2);
        this.lblJudulSerial.Name = "lblJudulSerial";
        this.lblJudulSerial.Text = "Stok sinkron dengan nomor seri";
        this.lblJudulSerial.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // prgSerial
        //
        this.prgSerial.BackColor = System.Drawing.Color.White;
        this.prgSerial.Dock = System.Windows.Forms.DockStyle.Fill;
        this.prgSerial.ForeColor = System.Drawing.Color.SeaGreen;
        this.prgSerial.Margin = new System.Windows.Forms.Padding(0);
        this.prgSerial.Maximum = 100;
        this.prgSerial.Name = "prgSerial";
        this.prgSerial.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
        //
        // lblPersenSerial
        //
        this.lblPersenSerial.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblPersenSerial.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblPersenSerial.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblPersenSerial.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
        this.lblPersenSerial.Name = "lblPersenSerial";
        this.lblPersenSerial.Text = "0%";
        this.lblPersenSerial.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblCatatan
        //
        this.lblCatatan.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblCatatan.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
        this.lblCatatan.Name = "lblCatatan";
        this.lblCatatan.Size = new System.Drawing.Size(1595, 20);
        this.lblCatatan.Text = "Catatan bisnis";
        this.lblCatatan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.tlpDash.SetColumnSpan(this.lblCatatan, 2);
        //
        // UcDashboard
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.Controls.Add(this.tlpDash);
        this.Name = "UcDashboard";
        this.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
        this.Load += new System.EventHandler(this.UcDashboard_Load);
        this.grpRingkasan.ResumeLayout(false);
        this.tlpRingkasan.ResumeLayout(false);
        this.grpIndikator.ResumeLayout(false);
        this.tlpIndikator.ResumeLayout(false);
        this.tlpDash.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
