namespace RAF_Projects.Forms;

partial class FormStruk
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.Panel pnlIsi;
    private System.Windows.Forms.RichTextBox rtbStruk;
    private System.Windows.Forms.Panel pnlTombol;
    private System.Windows.Forms.Button btnCetak;
    private System.Windows.Forms.Button btnTutup;
    private System.Windows.Forms.Label lblFooter;
    private System.Windows.Forms.Timer tmrJam;
    private System.Drawing.Printing.PrintDocument printStruk;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (printStruk != null) printStruk.Dispose();
            if (components != null) components.Dispose();
        }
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
        this.rtbStruk = new System.Windows.Forms.RichTextBox();
        this.pnlTombol = new System.Windows.Forms.Panel();
        this.btnCetak = new System.Windows.Forms.Button();
        this.btnTutup = new System.Windows.Forms.Button();
        this.lblFooter = new System.Windows.Forms.Label();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.printStruk = new System.Drawing.Printing.PrintDocument();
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
        this.lblJudul.Text = "Struk Pembayaran";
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
        // rtbStruk
        //
        this.rtbStruk.BackColor = System.Drawing.Color.White;
        this.rtbStruk.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.rtbStruk.DetectUrls = false;
        this.rtbStruk.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbStruk.Font = new System.Drawing.Font("Consolas", 9.75F);
        this.rtbStruk.Location = new System.Drawing.Point(10, 10);
        this.rtbStruk.Name = "rtbStruk";
        this.rtbStruk.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
        this.rtbStruk.ReadOnly = true;
        this.rtbStruk.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
        this.rtbStruk.Size = new System.Drawing.Size(500, 500);
        this.rtbStruk.TabIndex = 0;
        this.rtbStruk.Text = "";
        //
        // pnlIsi
        //
        this.pnlIsi.BackColor = System.Drawing.Color.White;
        this.pnlIsi.Controls.Add(this.rtbStruk);
        this.pnlIsi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlIsi.Name = "pnlIsi";
        this.pnlIsi.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
        this.pnlIsi.Size = new System.Drawing.Size(520, 520);
        //
        // btnCetak
        //
        this.btnCetak.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnCetak.ForeColor = System.Drawing.Color.White;
        this.btnCetak.Location = new System.Drawing.Point(324, 8);
        this.btnCetak.Name = "btnCetak";
        this.btnCetak.Size = new System.Drawing.Size(96, 30);
        this.btnCetak.Text = "Cetak";
        this.btnCetak.UseVisualStyleBackColor = false;
        this.btnCetak.Click += new System.EventHandler(this.btnCetak_Click);
        //
        // btnTutup
        //
        this.btnTutup.Location = new System.Drawing.Point(424, 8);
        this.btnTutup.Name = "btnTutup";
        this.btnTutup.Size = new System.Drawing.Size(84, 30);
        this.btnTutup.Text = "Tutup";
        this.btnTutup.UseVisualStyleBackColor = true;
        this.btnTutup.Click += new System.EventHandler(this.btnTutup_Click);
        //
        // pnlTombol
        //
        this.pnlTombol.Controls.Add(this.btnCetak);
        this.pnlTombol.Controls.Add(this.btnTutup);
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
        // printStruk
        //
        this.printStruk.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printStruk_PrintPage);
        //
        // FormStruk
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(520, 654);
        this.Controls.Add(this.pnlIsi);
        this.Controls.Add(this.pnlTombol);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormStruk";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Struk Penjualan";
        this.Load += new System.EventHandler(this.FormStruk_Load);
        this.pnlHeader.ResumeLayout(false);
        this.pnlIsi.ResumeLayout(false);
        this.pnlTombol.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.ResumeLayout(false);
    }
}
