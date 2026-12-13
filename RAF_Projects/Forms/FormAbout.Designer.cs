namespace RAF_Projects.Forms;

partial class FormAbout
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogoHeader;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.Panel pnlIsi;
    private System.Windows.Forms.TableLayoutPanel tlpAbout;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblVersi;
    private System.Windows.Forms.Label lblTagline;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.GroupBox grpIdentitas;
    private System.Windows.Forms.TableLayoutPanel tlpIdentitas;
    private System.Windows.Forms.Label lblKey1;
    private System.Windows.Forms.Label lblVal1;
    private System.Windows.Forms.Label lblKey2;
    private System.Windows.Forms.Label lblVal2;
    private System.Windows.Forms.Label lblKey3;
    private System.Windows.Forms.Label lblVal3;
    private System.Windows.Forms.Label lblKey4;
    private System.Windows.Forms.Label lblVal4;
    private System.Windows.Forms.Label lblKey5;
    private System.Windows.Forms.Label lblVal5;
    private System.Windows.Forms.GroupBox grpKelompok;
    private System.Windows.Forms.DataGridView dgvAnggota;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNama;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNim;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPeran;
    private System.Windows.Forms.Panel pnlKaki;
    private System.Windows.Forms.Label lblCopyright;
    private System.Windows.Forms.PictureBox picLogoUnsia;
    private System.Windows.Forms.Panel pnlTombol;
    private System.Windows.Forms.Button btnTutup;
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
        this.picLogoHeader = new System.Windows.Forms.PictureBox();
        this.lblInstitusi = new System.Windows.Forms.Label();
        this.lblJudul = new System.Windows.Forms.Label();
        this.lblJam = new System.Windows.Forms.Label();
        this.pnlIsi = new System.Windows.Forms.Panel();
        this.tlpAbout = new System.Windows.Forms.TableLayoutPanel();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblVersi = new System.Windows.Forms.Label();
        this.lblTagline = new System.Windows.Forms.Label();
        this.lblSub = new System.Windows.Forms.Label();
        this.grpIdentitas = new System.Windows.Forms.GroupBox();
        this.tlpIdentitas = new System.Windows.Forms.TableLayoutPanel();
        this.lblKey1 = new System.Windows.Forms.Label();
        this.lblVal1 = new System.Windows.Forms.Label();
        this.lblKey2 = new System.Windows.Forms.Label();
        this.lblVal2 = new System.Windows.Forms.Label();
        this.lblKey3 = new System.Windows.Forms.Label();
        this.lblVal3 = new System.Windows.Forms.Label();
        this.lblKey4 = new System.Windows.Forms.Label();
        this.lblVal4 = new System.Windows.Forms.Label();
        this.lblKey5 = new System.Windows.Forms.Label();
        this.lblVal5 = new System.Windows.Forms.Label();
        this.grpKelompok = new System.Windows.Forms.GroupBox();
        this.dgvAnggota = new System.Windows.Forms.DataGridView();
        this.colNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colNim = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPeran = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnlKaki = new System.Windows.Forms.Panel();
        this.lblCopyright = new System.Windows.Forms.Label();
        this.picLogoUnsia = new System.Windows.Forms.PictureBox();
        this.pnlTombol = new System.Windows.Forms.Panel();
        this.btnTutup = new System.Windows.Forms.Button();
        this.lblFooter = new System.Windows.Forms.Label();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.pnlHeader.SuspendLayout();
        this.pnlIsi.SuspendLayout();
        this.tlpAbout.SuspendLayout();
        this.grpIdentitas.SuspendLayout();
        this.tlpIdentitas.SuspendLayout();
        this.grpKelompok.SuspendLayout();
        this.pnlKaki.SuspendLayout();
        this.pnlTombol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogoHeader)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvAnggota)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogoUnsia)).BeginInit();
        this.SuspendLayout();
        //
        // pnlHeader
        //
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.pnlHeader.Controls.Add(this.picLogoHeader);
        this.pnlHeader.Controls.Add(this.lblInstitusi);
        this.pnlHeader.Controls.Add(this.lblJudul);
        this.pnlHeader.Controls.Add(this.lblJam);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(620, 76);
        //
        // picLogoHeader
        //
        this.picLogoHeader.Location = new System.Drawing.Point(8, 6);
        this.picLogoHeader.Name = "picLogoHeader";
        this.picLogoHeader.Size = new System.Drawing.Size(40, 40);
        this.picLogoHeader.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogoHeader.TabStop = false;
        //
        // lblInstitusi
        //
        this.lblInstitusi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblInstitusi.ForeColor = System.Drawing.Color.White;
        this.lblInstitusi.Location = new System.Drawing.Point(56, 7);
        this.lblInstitusi.Name = "lblInstitusi";
        this.lblInstitusi.Size = new System.Drawing.Size(280, 18);
        this.lblInstitusi.Text = "UNIVERSITAS SIBER ASIA";
        //
        // lblJudul
        //
        this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblJudul.ForeColor = System.Drawing.Color.White;
        this.lblJudul.Location = new System.Drawing.Point(56, 25);
        this.lblJudul.Name = "lblJudul";
        this.lblJudul.Size = new System.Drawing.Size(280, 22);
        this.lblJudul.Text = "Tentang Aplikasi";
        //
        // lblJam
        //
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblJam.ForeColor = System.Drawing.Color.White;
        this.lblJam.Location = new System.Drawing.Point(436, 16);
        this.lblJam.Name = "lblJam";
        this.lblJam.Size = new System.Drawing.Size(172, 20);
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // picLogo
        //
        this.picLogo.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.picLogo.Name = "picLogo";
        this.picLogo.Size = new System.Drawing.Size(96, 96);
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogo.TabStop = false;
        //
        // lblVersi
        //
        this.lblVersi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblVersi.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblVersi.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblVersi.Name = "lblVersi";
        this.lblVersi.Text = "RAF Projects v1.0.0";
        this.lblVersi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // lblTagline
        //
        this.lblTagline.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
        this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
        this.lblTagline.Name = "lblTagline";
        this.lblTagline.Text = "Point of Sale Spesialis Komputer & Spesifikasi";
        this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblTagline.UseMnemonic = false;
        //
        // lblSub
        //
        this.lblSub.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblSub.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblSub.Name = "lblSub";
        this.lblSub.Text = "UTS Pemrograman Visual — Kelompok 8";
        this.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // grpIdentitas
        //
        this.grpIdentitas.Controls.Add(this.tlpIdentitas);
        this.grpIdentitas.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpIdentitas.Name = "grpIdentitas";
        this.grpIdentitas.TabIndex = 3;
        this.grpIdentitas.TabStop = false;
        this.grpIdentitas.Text = "Identitas Tugas";
        //
        // tlpIdentitas
        //
        this.tlpIdentitas.ColumnCount = 2;
        this.tlpIdentitas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
        this.tlpIdentitas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpIdentitas.Controls.Add(this.lblKey1, 0, 0);
        this.tlpIdentitas.Controls.Add(this.lblVal1, 1, 0);
        this.tlpIdentitas.Controls.Add(this.lblKey2, 0, 1);
        this.tlpIdentitas.Controls.Add(this.lblVal2, 1, 1);
        this.tlpIdentitas.Controls.Add(this.lblKey3, 0, 2);
        this.tlpIdentitas.Controls.Add(this.lblVal3, 1, 2);
        this.tlpIdentitas.Controls.Add(this.lblKey4, 0, 3);
        this.tlpIdentitas.Controls.Add(this.lblVal4, 1, 3);
        this.tlpIdentitas.Controls.Add(this.lblKey5, 0, 4);
        this.tlpIdentitas.Controls.Add(this.lblVal5, 1, 4);
        this.tlpIdentitas.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpIdentitas.Location = new System.Drawing.Point(3, 20);
        this.tlpIdentitas.Name = "tlpIdentitas";
        this.tlpIdentitas.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
        this.tlpIdentitas.RowCount = 5;
        this.tlpIdentitas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
        this.tlpIdentitas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
        this.tlpIdentitas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
        this.tlpIdentitas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
        this.tlpIdentitas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
        this.tlpIdentitas.Size = new System.Drawing.Size(582, 145);
        this.tlpIdentitas.TabIndex = 0;
        //
        // lblKey1
        //
        this.lblKey1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKey1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey1.Name = "lblKey1";
        this.lblKey1.Text = "Institusi";
        this.lblKey1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblVal1
        //
        this.lblVal1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblVal1.Name = "lblVal1";
        this.lblVal1.Text = "UNIVERSITAS SIBER ASIA (UNSIA)";
        this.lblVal1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblKey2
        //
        this.lblKey2.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKey2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey2.Name = "lblKey2";
        this.lblKey2.Text = "Mata Kuliah";
        this.lblKey2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblVal2
        //
        this.lblVal2.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblVal2.Name = "lblVal2";
        this.lblVal2.Text = "Pemrograman Visual";
        this.lblVal2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblKey3
        //
        this.lblKey3.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKey3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey3.Name = "lblKey3";
        this.lblKey3.Text = "Kelas";
        this.lblKey3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblVal3
        //
        this.lblVal3.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblVal3.Name = "lblVal3";
        this.lblVal3.Text = "IF103";
        this.lblVal3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblKey4
        //
        this.lblKey4.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKey4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey4.Name = "lblKey4";
        this.lblKey4.Text = "Program Studi";
        this.lblKey4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblVal4
        //
        this.lblVal4.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblVal4.Name = "lblVal4";
        this.lblVal4.Text = "PJJ Informatika S1";
        this.lblVal4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblKey5
        //
        this.lblKey5.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKey5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey5.Name = "lblKey5";
        this.lblKey5.Text = "Dosen";
        this.lblKey5.TextAlign = System.Drawing.ContentAlignment.TopLeft;
        //
        // lblVal5
        //
        this.lblVal5.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblVal5.Name = "lblVal5";
        this.lblVal5.Text = "Ir. Ahmad Chusyairi, M.Kom., CDS., IPM., ASEAN Eng";
        this.lblVal5.TextAlign = System.Drawing.ContentAlignment.TopLeft;
        //
        // grpKelompok
        //
        this.grpKelompok.Controls.Add(this.dgvAnggota);
        this.grpKelompok.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpKelompok.Name = "grpKelompok";
        this.grpKelompok.TabIndex = 4;
        this.grpKelompok.TabStop = false;
        this.grpKelompok.Text = "Kelompok 8";
        //
        // dgvAnggota
        //
        this.dgvAnggota.AllowUserToAddRows = false;
        this.dgvAnggota.AllowUserToDeleteRows = false;
        this.dgvAnggota.AllowUserToResizeRows = false;
        this.dgvAnggota.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvAnggota.BackgroundColor = System.Drawing.Color.White;
        this.dgvAnggota.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvAnggota.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNama, this.colNim, this.colPeran});
        this.dgvAnggota.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvAnggota.Location = new System.Drawing.Point(3, 20);
        this.dgvAnggota.Name = "dgvAnggota";
        this.dgvAnggota.ReadOnly = true;
        this.dgvAnggota.RowHeadersVisible = false;
        this.dgvAnggota.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvAnggota.Size = new System.Drawing.Size(582, 145);
        this.dgvAnggota.TabIndex = 0;
        //
        // colNama
        //
        this.colNama.HeaderText = "Nama";
        this.colNama.Name = "colNama";
        this.colNama.ReadOnly = true;
        //
        // colNim
        //
        this.colNim.HeaderText = "NIM";
        this.colNim.Name = "colNim";
        this.colNim.ReadOnly = true;
        //
        // colPeran
        //
        this.colPeran.HeaderText = "Peran";
        this.colPeran.Name = "colPeran";
        this.colPeran.ReadOnly = true;
        //
        // lblCopyright
        //
        this.lblCopyright.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblCopyright.Name = "lblCopyright";
        this.lblCopyright.Text = "© 2026 Kelompok 8 — UTS Pemrograman Visual";
        this.lblCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblCopyright.UseMnemonic = false;
        //
        // picLogoUnsia
        //
        this.picLogoUnsia.Dock = System.Windows.Forms.DockStyle.Right;
        this.picLogoUnsia.Name = "picLogoUnsia";
        this.picLogoUnsia.Size = new System.Drawing.Size(72, 48);
        this.picLogoUnsia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogoUnsia.TabStop = false;
        //
        // pnlKaki
        //
        this.pnlKaki.Controls.Add(this.lblCopyright);
        this.pnlKaki.Controls.Add(this.picLogoUnsia);
        this.pnlKaki.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlKaki.Name = "pnlKaki";
        this.pnlKaki.Size = new System.Drawing.Size(588, 48);
        this.pnlKaki.TabIndex = 5;
        //
        // tlpAbout
        //
        this.tlpAbout.ColumnCount = 1;
        this.tlpAbout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpAbout.Controls.Add(this.picLogo, 0, 0);
        this.tlpAbout.Controls.Add(this.lblVersi, 0, 1);
        this.tlpAbout.Controls.Add(this.lblTagline, 0, 2);
        this.tlpAbout.Controls.Add(this.lblSub, 0, 3);
        this.tlpAbout.Controls.Add(this.grpIdentitas, 0, 4);
        this.tlpAbout.Controls.Add(this.grpKelompok, 0, 5);
        this.tlpAbout.Controls.Add(this.pnlKaki, 0, 6);
        this.tlpAbout.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpAbout.Location = new System.Drawing.Point(0, 0);
        this.tlpAbout.Name = "tlpAbout";
        this.tlpAbout.Padding = new System.Windows.Forms.Padding(16, 8, 16, 6);
        this.tlpAbout.RowCount = 7;
        this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
        this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
        this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
        this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 175F));
        this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
        this.tlpAbout.Size = new System.Drawing.Size(620, 592);
        this.tlpAbout.TabIndex = 0;
        //
        // pnlIsi
        //
        this.pnlIsi.Controls.Add(this.tlpAbout);
        this.pnlIsi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlIsi.Name = "pnlIsi";
        this.pnlIsi.Size = new System.Drawing.Size(620, 592);
        //
        // btnTutup
        //
        this.btnTutup.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnTutup.ForeColor = System.Drawing.Color.White;
        this.btnTutup.Location = new System.Drawing.Point(524, 8);
        this.btnTutup.Name = "btnTutup";
        this.btnTutup.Size = new System.Drawing.Size(84, 30);
        this.btnTutup.Text = "Tutup";
        this.btnTutup.UseVisualStyleBackColor = false;
        this.btnTutup.Click += new System.EventHandler(this.btnTutup_Click);
        //
        // pnlTombol
        //
        this.pnlTombol.Controls.Add(this.btnTutup);
        this.pnlTombol.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlTombol.Name = "pnlTombol";
        this.pnlTombol.Size = new System.Drawing.Size(620, 46);
        //
        // lblFooter
        //
        this.lblFooter.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblFooter.Name = "lblFooter";
        this.lblFooter.Size = new System.Drawing.Size(620, 24);
        this.lblFooter.Text = "Footer";
        //
        // tmrJam
        //
        this.tmrJam.Interval = 1000;
        this.tmrJam.Tick += new System.EventHandler(this.tmrJam_Tick);
        //
        // FormAbout
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(620, 738);
        this.Controls.Add(this.pnlIsi);
        this.Controls.Add(this.pnlTombol);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormAbout";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Tentang RAF Projects";
        this.Load += new System.EventHandler(this.FormAbout_Load);
        this.pnlHeader.ResumeLayout(false);
        this.pnlIsi.ResumeLayout(false);
        this.tlpAbout.ResumeLayout(false);
        this.grpIdentitas.ResumeLayout(false);
        this.tlpIdentitas.ResumeLayout(false);
        this.grpKelompok.ResumeLayout(false);
        this.pnlKaki.ResumeLayout(false);
        this.pnlTombol.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogoHeader)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvAnggota)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogoUnsia)).EndInit();
        this.ResumeLayout(false);
    }
}
