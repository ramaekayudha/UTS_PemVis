namespace RAF_Projects.Forms;

partial class FormPilihSerial
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.Panel pnlIsi;
    private System.Windows.Forms.Label lblNmBarang;
    private System.Windows.Forms.Label lblSpesifikasi;
    private System.Windows.Forms.Label lblHarga;
    private System.Windows.Forms.Label lblGaransi;
    private System.Windows.Forms.Label lblPetunjuk;
    private System.Windows.Forms.ListBox lstSerial;
    private System.Windows.Forms.Panel pnlTombol;
    private System.Windows.Forms.Button btnPilih;
    private System.Windows.Forms.Button btnBatal;
    private System.Windows.Forms.Label lblFooter;
    private System.Windows.Forms.Timer tmrJam;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblInstitusi = new System.Windows.Forms.Label();
        this.lblJudul = new System.Windows.Forms.Label();
        this.lblJam = new System.Windows.Forms.Label();
        this.pnlIsi = new System.Windows.Forms.Panel();
        this.lblNmBarang = new System.Windows.Forms.Label();
        this.lblSpesifikasi = new System.Windows.Forms.Label();
        this.lblHarga = new System.Windows.Forms.Label();
        this.lblGaransi = new System.Windows.Forms.Label();
        this.lblPetunjuk = new System.Windows.Forms.Label();
        this.lstSerial = new System.Windows.Forms.ListBox();
        this.pnlTombol = new System.Windows.Forms.Panel();
        this.btnPilih = new System.Windows.Forms.Button();
        this.btnBatal = new System.Windows.Forms.Button();
        this.lblFooter = new System.Windows.Forms.Label();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.pnlHeader.SuspendLayout();
        this.pnlIsi.SuspendLayout();
        this.pnlTombol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.SuspendLayout();
        //
        // pnlHeader
        //
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.pnlHeader.Controls.Add(this.picLogo);
        this.pnlHeader.Controls.Add(this.lblInstitusi);
        this.pnlHeader.Controls.Add(this.lblJudul);
        this.pnlHeader.Controls.Add(this.lblJam);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(484, 76);
        //
        // picLogo
        //
        this.picLogo.Location = new System.Drawing.Point(8, 6);
        this.picLogo.Name = "picLogo";
        this.picLogo.Size = new System.Drawing.Size(40, 40);
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogo.TabStop = false;
        //
        // lblInstitusi
        //
        this.lblInstitusi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblInstitusi.ForeColor = System.Drawing.Color.White;
        this.lblInstitusi.Location = new System.Drawing.Point(56, 7);
        this.lblInstitusi.Name = "lblInstitusi";
        this.lblInstitusi.Size = new System.Drawing.Size(260, 18);
        this.lblInstitusi.Text = "UNIVERSITAS SIBER ASIA";
        //
        // lblJudul
        //
        this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblJudul.ForeColor = System.Drawing.Color.White;
        this.lblJudul.Location = new System.Drawing.Point(56, 25);
        this.lblJudul.Name = "lblJudul";
        this.lblJudul.Size = new System.Drawing.Size(300, 22);
        this.lblJudul.Text = "Pilih Nomor Seri Unit";
        //
        // lblJam
        //
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblJam.ForeColor = System.Drawing.Color.White;
        this.lblJam.Location = new System.Drawing.Point(300, 16);
        this.lblJam.Name = "lblJam";
        this.lblJam.Size = new System.Drawing.Size(176, 20);
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblNmBarang
        //
        this.lblNmBarang.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblNmBarang.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
        this.lblNmBarang.Location = new System.Drawing.Point(12, 10);
        this.lblNmBarang.Name = "lblNmBarang";
        this.lblNmBarang.Size = new System.Drawing.Size(456, 22);
        this.lblNmBarang.Text = "Nama Barang";
        //
        // lblSpesifikasi
        //
        this.lblSpesifikasi.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblSpesifikasi.Location = new System.Drawing.Point(12, 34);
        this.lblSpesifikasi.Name = "lblSpesifikasi";
        this.lblSpesifikasi.Size = new System.Drawing.Size(456, 34);
        this.lblSpesifikasi.Text = "Spesifikasi singkat";
        //
        // lblHarga
        //
        this.lblHarga.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblHarga.ForeColor = System.Drawing.Color.FromArgb(255, 111, 0);
        this.lblHarga.Location = new System.Drawing.Point(12, 72);
        this.lblHarga.Name = "lblHarga";
        this.lblHarga.Size = new System.Drawing.Size(220, 22);
        this.lblHarga.Text = "Harga";
        //
        // lblGaransi
        //
        this.lblGaransi.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
        this.lblGaransi.Location = new System.Drawing.Point(248, 72);
        this.lblGaransi.Name = "lblGaransi";
        this.lblGaransi.Size = new System.Drawing.Size(220, 22);
        this.lblGaransi.Text = "Garansi";
        this.lblGaransi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblPetunjuk
        //
        this.lblPetunjuk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblPetunjuk.Location = new System.Drawing.Point(12, 102);
        this.lblPetunjuk.Name = "lblPetunjuk";
        this.lblPetunjuk.Size = new System.Drawing.Size(456, 20);
        this.lblPetunjuk.Text = "Pilih unit fisik yang akan dijual:";
        //
        // lstSerial
        //
        // Daftar nomor seri setinggi ~150 px dan menempel ke bawah panel isi,
        // sehingga dialog tidak lagi menyisakan area kosong yang besar.
        this.lstSerial.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.lstSerial.Font = new System.Drawing.Font("Consolas", 10F);
        this.lstSerial.FormattingEnabled = true;
        this.lstSerial.IntegralHeight = false;
        this.lstSerial.ItemHeight = 16;
        this.lstSerial.Location = new System.Drawing.Point(12, 126);
        this.lstSerial.Name = "lstSerial";
        this.lstSerial.Size = new System.Drawing.Size(456, 140);
        this.lstSerial.DoubleClick += new System.EventHandler(this.lstSerial_DoubleClick);
        //
        // pnlIsi
        //
        this.pnlIsi.Controls.Add(this.lblNmBarang);
        this.pnlIsi.Controls.Add(this.lblSpesifikasi);
        this.pnlIsi.Controls.Add(this.lblHarga);
        this.pnlIsi.Controls.Add(this.lblGaransi);
        this.pnlIsi.Controls.Add(this.lblPetunjuk);
        this.pnlIsi.Controls.Add(this.lstSerial);
        this.pnlIsi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlIsi.Location = new System.Drawing.Point(0, 52);
        this.pnlIsi.Name = "pnlIsi";
        this.pnlIsi.Padding = new System.Windows.Forms.Padding(8);
        this.pnlIsi.Size = new System.Drawing.Size(484, 274);
        //
        // btnPilih
        //
        this.btnPilih.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnPilih.ForeColor = System.Drawing.Color.White;
        this.btnPilih.Location = new System.Drawing.Point(288, 8);
        this.btnPilih.Name = "btnPilih";
        this.btnPilih.Size = new System.Drawing.Size(90, 30);
        this.btnPilih.Text = "Pilih";
        this.btnPilih.UseVisualStyleBackColor = false;
        this.btnPilih.Click += new System.EventHandler(this.btnPilih_Click);
        //
        // btnBatal
        //
        this.btnBatal.Location = new System.Drawing.Point(384, 8);
        this.btnBatal.Name = "btnBatal";
        this.btnBatal.Size = new System.Drawing.Size(84, 30);
        this.btnBatal.Text = "Batal";
        this.btnBatal.UseVisualStyleBackColor = true;
        this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
        //
        // pnlTombol
        //
        this.pnlTombol.Controls.Add(this.btnPilih);
        this.pnlTombol.Controls.Add(this.btnBatal);
        this.pnlTombol.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlTombol.Location = new System.Drawing.Point(0, 326);
        this.pnlTombol.Name = "pnlTombol";
        this.pnlTombol.Size = new System.Drawing.Size(484, 46);
        //
        // lblFooter
        //
        this.lblFooter.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblFooter.Location = new System.Drawing.Point(0, 372);
        this.lblFooter.Name = "lblFooter";
        this.lblFooter.Size = new System.Drawing.Size(484, 24);
        this.lblFooter.Text = "Footer";
        this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // tmrJam
        //
        this.tmrJam.Interval = 1000;
        this.tmrJam.Tick += new System.EventHandler(this.tmrJam_Tick);
        //
        // FormPilihSerial
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(484, 408);
        this.Controls.Add(this.pnlIsi);
        this.Controls.Add(this.pnlTombol);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormPilihSerial";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Pilih Nomor Seri Unit";
        this.Load += new System.EventHandler(this.FormPilihSerial_Load);
        this.pnlHeader.ResumeLayout(false);
        this.pnlIsi.ResumeLayout(false);
        this.pnlTombol.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.ResumeLayout(false);
    }
}
