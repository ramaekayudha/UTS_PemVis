namespace RAF_Projects.Forms;

partial class FormPembayaran
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.Panel pnlIsi;
    private System.Windows.Forms.Label lblTotalTag;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Label lblBayarTag;
    private System.Windows.Forms.NumericUpDown numBayar;
    private System.Windows.Forms.Button btnUangPas;
    private System.Windows.Forms.Label lblKembalianTag;
    private System.Windows.Forms.Label lblKembalian;
    private System.Windows.Forms.Label lblMetodeTag;
    private System.Windows.Forms.ComboBox cmbMetode;
    private System.Windows.Forms.Label lblRefTag;
    private System.Windows.Forms.MaskedTextBox mtbReferensi;
    private System.Windows.Forms.Label lblCatatanTag;
    private System.Windows.Forms.TextBox txtCatatan;
    private System.Windows.Forms.Label lblPetunjuk;
    private System.Windows.Forms.Panel pnlTombol;
    private System.Windows.Forms.Button btnOK;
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
        this.lblTotalTag = new System.Windows.Forms.Label();
        this.lblTotal = new System.Windows.Forms.Label();
        this.lblBayarTag = new System.Windows.Forms.Label();
        this.numBayar = new System.Windows.Forms.NumericUpDown();
        this.btnUangPas = new System.Windows.Forms.Button();
        this.lblKembalianTag = new System.Windows.Forms.Label();
        this.lblKembalian = new System.Windows.Forms.Label();
        this.lblMetodeTag = new System.Windows.Forms.Label();
        this.cmbMetode = new System.Windows.Forms.ComboBox();
        this.lblRefTag = new System.Windows.Forms.Label();
        this.mtbReferensi = new System.Windows.Forms.MaskedTextBox();
        this.lblCatatanTag = new System.Windows.Forms.Label();
        this.txtCatatan = new System.Windows.Forms.TextBox();
        this.lblPetunjuk = new System.Windows.Forms.Label();
        this.pnlTombol = new System.Windows.Forms.Panel();
        this.btnOK = new System.Windows.Forms.Button();
        this.btnBatal = new System.Windows.Forms.Button();
        this.lblFooter = new System.Windows.Forms.Label();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.pnlHeader.SuspendLayout();
        this.pnlIsi.SuspendLayout();
        this.pnlTombol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBayar)).BeginInit();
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
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(520, 76);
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
        this.lblJudul.Size = new System.Drawing.Size(280, 22);
        this.lblJudul.Text = "Pembayaran Transaksi";
        //
        // lblJam
        //
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblJam.ForeColor = System.Drawing.Color.White;
        this.lblJam.Location = new System.Drawing.Point(340, 16);
        this.lblJam.Name = "lblJam";
        this.lblJam.Size = new System.Drawing.Size(172, 20);
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTotalTag
        //
        this.lblTotalTag.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblTotalTag.Location = new System.Drawing.Point(12, 14);
        this.lblTotalTag.Name = "lblTotalTag";
        this.lblTotalTag.Size = new System.Drawing.Size(150, 24);
        this.lblTotalTag.Text = "Total Tagihan";
        //
        // lblTotal
        //
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(255, 111, 0);
        this.lblTotal.Location = new System.Drawing.Point(168, 10);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Size = new System.Drawing.Size(340, 30);
        this.lblTotal.Text = "Rp 0";
        this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblBayarTag
        //
        this.lblBayarTag.Location = new System.Drawing.Point(12, 60);
        this.lblBayarTag.Name = "lblBayarTag";
        this.lblBayarTag.Size = new System.Drawing.Size(150, 22);
        this.lblBayarTag.Text = "Jumlah Bayar";
        //
        // numBayar
        //
        this.numBayar.Location = new System.Drawing.Point(168, 57);
        this.numBayar.Maximum = new decimal(new int[] { 200000000, 0, 0, 0 });
        this.numBayar.Name = "numBayar";
        this.numBayar.Size = new System.Drawing.Size(180, 25);
        this.numBayar.TabIndex = 0;
        this.numBayar.ThousandsSeparator = true;
        this.numBayar.ValueChanged += new System.EventHandler(this.numBayar_ValueChanged);
        //
        // btnUangPas
        //
        this.btnUangPas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnUangPas.FlatAppearance.BorderSize = 1;
        this.btnUangPas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnUangPas.Location = new System.Drawing.Point(356, 56);
        this.btnUangPas.Name = "btnUangPas";
        this.btnUangPas.Size = new System.Drawing.Size(152, 27);
        this.btnUangPas.Text = "Uang Pas";
        this.btnUangPas.UseVisualStyleBackColor = false;
        this.btnUangPas.Click += new System.EventHandler(this.btnUangPas_Click);
        //
        // lblKembalianTag
        //
        this.lblKembalianTag.Location = new System.Drawing.Point(12, 100);
        this.lblKembalianTag.Name = "lblKembalianTag";
        this.lblKembalianTag.Size = new System.Drawing.Size(150, 22);
        this.lblKembalianTag.Text = "Kembalian";
        //
        // lblKembalian
        //
        this.lblKembalian.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblKembalian.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblKembalian.Location = new System.Drawing.Point(168, 98);
        this.lblKembalian.Name = "lblKembalian";
        this.lblKembalian.Size = new System.Drawing.Size(340, 24);
        this.lblKembalian.Text = "Rp 0";
        this.lblKembalian.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblMetodeTag
        //
        this.lblMetodeTag.Location = new System.Drawing.Point(12, 142);
        this.lblMetodeTag.Name = "lblMetodeTag";
        this.lblMetodeTag.Size = new System.Drawing.Size(150, 22);
        this.lblMetodeTag.Text = "Metode Bayar";
        //
        // cmbMetode
        //
        this.cmbMetode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbMetode.Location = new System.Drawing.Point(168, 139);
        this.cmbMetode.Name = "cmbMetode";
        this.cmbMetode.Size = new System.Drawing.Size(180, 25);
        this.cmbMetode.TabIndex = 1;
        this.cmbMetode.SelectedIndexChanged += new System.EventHandler(this.cmbMetode_SelectedIndexChanged);
        //
        // lblRefTag
        //
        this.lblRefTag.Location = new System.Drawing.Point(12, 180);
        this.lblRefTag.Name = "lblRefTag";
        this.lblRefTag.Size = new System.Drawing.Size(150, 22);
        this.lblRefTag.Text = "No. Referensi";
        //
        // mtbReferensi
        //
        this.mtbReferensi.Location = new System.Drawing.Point(168, 177);
        this.mtbReferensi.Mask = "000000000000";
        this.mtbReferensi.Name = "mtbReferensi";
        this.mtbReferensi.Size = new System.Drawing.Size(180, 25);
        this.mtbReferensi.TabIndex = 2;
        //
        // lblCatatanTag
        //
        this.lblCatatanTag.Location = new System.Drawing.Point(12, 213);
        this.lblCatatanTag.Name = "lblCatatanTag";
        this.lblCatatanTag.Size = new System.Drawing.Size(150, 22);
        this.lblCatatanTag.Text = "Catatan";
        //
        // txtCatatan
        //
        this.txtCatatan.Location = new System.Drawing.Point(168, 215);
        this.txtCatatan.Multiline = true;
        this.txtCatatan.Name = "txtCatatan";
        this.txtCatatan.Size = new System.Drawing.Size(340, 56);
        this.txtCatatan.TabIndex = 3;
        //
        // lblPetunjuk
        //
        // Catatan pembayaran dikunci di dasar panel agar tidak menggantung
        // di tengah form.
        this.lblPetunjuk.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblPetunjuk.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblPetunjuk.Location = new System.Drawing.Point(12, 280);
        this.lblPetunjuk.Name = "lblPetunjuk";
        this.lblPetunjuk.Padding = new System.Windows.Forms.Padding(12, 8, 12, 6);
        this.lblPetunjuk.Size = new System.Drawing.Size(520, 44);
        this.lblPetunjuk.Text = "Metode non-tunai otomatis memakai nominal pas dan wajib mengisi nomor referensi.";
        //
        // pnlIsi
        //
        this.pnlIsi.Controls.Add(this.lblTotalTag);
        this.pnlIsi.Controls.Add(this.lblTotal);
        this.pnlIsi.Controls.Add(this.lblBayarTag);
        this.pnlIsi.Controls.Add(this.numBayar);
        this.pnlIsi.Controls.Add(this.btnUangPas);
        this.pnlIsi.Controls.Add(this.lblKembalianTag);
        this.pnlIsi.Controls.Add(this.lblKembalian);
        this.pnlIsi.Controls.Add(this.lblMetodeTag);
        this.pnlIsi.Controls.Add(this.cmbMetode);
        this.pnlIsi.Controls.Add(this.lblRefTag);
        this.pnlIsi.Controls.Add(this.mtbReferensi);
        this.pnlIsi.Controls.Add(this.lblCatatanTag);
        this.pnlIsi.Controls.Add(this.txtCatatan);
        this.pnlIsi.Controls.Add(this.lblPetunjuk);
        this.pnlIsi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlIsi.Name = "pnlIsi";
        this.pnlIsi.Size = new System.Drawing.Size(520, 330);
        //
        // btnOK
        //
        this.btnOK.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnOK.ForeColor = System.Drawing.Color.White;
        this.btnOK.Location = new System.Drawing.Point(324, 8);
        this.btnOK.Name = "btnOK";
        this.btnOK.Size = new System.Drawing.Size(96, 30);
        this.btnOK.Text = "Bayar (OK)";
        this.btnOK.UseVisualStyleBackColor = false;
        this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
        //
        // btnBatal
        //
        this.btnBatal.Location = new System.Drawing.Point(424, 8);
        this.btnBatal.Name = "btnBatal";
        this.btnBatal.Size = new System.Drawing.Size(84, 30);
        this.btnBatal.Text = "Batal";
        this.btnBatal.UseVisualStyleBackColor = true;
        this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
        //
        // pnlTombol
        //
        this.pnlTombol.Controls.Add(this.btnOK);
        this.pnlTombol.Controls.Add(this.btnBatal);
        this.pnlTombol.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlTombol.Name = "pnlTombol";
        this.pnlTombol.Size = new System.Drawing.Size(520, 46);
        //
        // lblFooter
        //
        this.lblFooter.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblFooter.Name = "lblFooter";
        this.lblFooter.Size = new System.Drawing.Size(520, 24);
        this.lblFooter.Text = "Footer";
        //
        // tmrJam
        //
        this.tmrJam.Interval = 1000;
        this.tmrJam.Tick += new System.EventHandler(this.tmrJam_Tick);
        //
        // FormPembayaran
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(520, 464);
        this.Controls.Add(this.pnlIsi);
        this.Controls.Add(this.pnlTombol);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormPembayaran";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Pembayaran";
        this.Load += new System.EventHandler(this.FormPembayaran_Load);
        this.pnlHeader.ResumeLayout(false);
        this.pnlIsi.ResumeLayout(false);
        this.pnlIsi.PerformLayout();
        this.pnlTombol.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBayar)).EndInit();
        this.ResumeLayout(false);
    }
}
