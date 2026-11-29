#nullable enable
namespace YMH219_NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem dosyaToolStripMenuItem = null!;
        private ToolStripMenuItem yeniNotMenuItem = null!;
        private ToolStripMenuItem jsonKaydetMenuItem = null!;
        private ToolStripMenuItem jsonYukleMenuItem = null!;
        private ToolStripMenuItem txtAktarMenuItem = null!;
        private ToolStripSeparator toolStripSeparator1 = null!;
        private ToolStripMenuItem cikisMenuItem = null!;
        private ToolStripMenuItem bicimToolStripMenuItem = null!;
        private ToolStripMenuItem kalinMenuItem = null!;
        private ToolStripMenuItem italikMenuItem = null!;
        private ToolStripMenuItem altiCiziliMenuItem = null!;

        private Label lblArama = null!;
        private TextBox txtArama = null!;
        private ComboBox cmbKategoriFiltre = null!;
        private ListBox lstNotlar = null!;
        private Button btnJsonKaydet = null!;

        private Label lblBaslik = null!;
        private TextBox txtBaslik = null!;
        private Label lblKategori = null!;
        private ComboBox cmbKategori = null!;
        private Label lblTarihler = null!;
        private Label lblIcerik = null!;
        private Button btnKalin = null!;
        private Button btnItalik = null!;
        private Button btnAltiCizili = null!;
        private RichTextBox txtIcerik = null!;

        private Button btnYeni = null!;
        private Button btnEkle = null!;
        private Button btnGuncelle = null!;
        private Button btnSil = null!;
        private Button btnTxtAktar = null!;
        private Label lblDurum = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            dosyaToolStripMenuItem = new ToolStripMenuItem();
            yeniNotMenuItem = new ToolStripMenuItem();
            jsonKaydetMenuItem = new ToolStripMenuItem();
            jsonYukleMenuItem = new ToolStripMenuItem();
            txtAktarMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            cikisMenuItem = new ToolStripMenuItem();
            bicimToolStripMenuItem = new ToolStripMenuItem();
            kalinMenuItem = new ToolStripMenuItem();
            italikMenuItem = new ToolStripMenuItem();
            altiCiziliMenuItem = new ToolStripMenuItem();

            lblArama = new Label();
            txtArama = new TextBox();
            cmbKategoriFiltre = new ComboBox();
            lstNotlar = new ListBox();
            btnJsonKaydet = new Button();

            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            lblTarihler = new Label();
            lblIcerik = new Label();
            btnKalin = new Button();
            btnItalik = new Button();
            btnAltiCizili = new Button();
            txtIcerik = new RichTextBox();

            btnYeni = new Button();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTxtAktar = new Button();
            lblDurum = new Label();

            menuStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] { dosyaToolStripMenuItem, bicimToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(820, 24);
            menuStrip1.Text = "menuStrip1";

            // dosyaToolStripMenuItem
            dosyaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                yeniNotMenuItem,
                jsonKaydetMenuItem,
                jsonYukleMenuItem,
                txtAktarMenuItem,
                toolStripSeparator1,
                cikisMenuItem
            });
            dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            dosyaToolStripMenuItem.Size = new Size(51, 20);
            dosyaToolStripMenuItem.Text = "Dosya";

            yeniNotMenuItem.Name = "yeniNotMenuItem";
            yeniNotMenuItem.Size = new Size(210, 22);
            yeniNotMenuItem.Text = "Yeni Not (Alanları Temizle)";
            yeniNotMenuItem.Click += btnYeni_Click;

            jsonKaydetMenuItem.Name = "jsonKaydetMenuItem";
            jsonKaydetMenuItem.Size = new Size(210, 22);
            jsonKaydetMenuItem.Text = "JSON Olarak Kaydet";
            jsonKaydetMenuItem.Click += btnJsonKaydet_Click;

            jsonYukleMenuItem.Name = "jsonYukleMenuItem";
            jsonYukleMenuItem.Size = new Size(210, 22);
            jsonYukleMenuItem.Text = "JSON Dosyasından Yükle";
            jsonYukleMenuItem.Click += jsonYukleMenuItem_Click;

            txtAktarMenuItem.Name = "txtAktarMenuItem";
            txtAktarMenuItem.Size = new Size(210, 22);
            txtAktarMenuItem.Text = ".TXT Olarak Dışa Aktar";
            txtAktarMenuItem.Click += btnTxtAktar_Click;

            cikisMenuItem.Name = "cikisMenuItem";
            cikisMenuItem.Size = new Size(210, 22);
            cikisMenuItem.Text = "Çıkış";
            cikisMenuItem.Click += cikisMenuItem_Click;

            // bicimToolStripMenuItem
            bicimToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                kalinMenuItem,
                italikMenuItem,
                altiCiziliMenuItem
            });
            bicimToolStripMenuItem.Name = "bicimToolStripMenuItem";
            bicimToolStripMenuItem.Size = new Size(47, 20);
            bicimToolStripMenuItem.Text = "Biçim";

            kalinMenuItem.Name = "kalinMenuItem";
            kalinMenuItem.Size = new Size(165, 22);
            kalinMenuItem.Text = "Kalın (Bold)";
            kalinMenuItem.Click += btnKalin_Click;

            italikMenuItem.Name = "italikMenuItem";
            italikMenuItem.Size = new Size(165, 22);
            italikMenuItem.Text = "İtalik (Italic)";
            italikMenuItem.Click += btnItalik_Click;

            altiCiziliMenuItem.Name = "altiCiziliMenuItem";
            altiCiziliMenuItem.Size = new Size(165, 22);
            altiCiziliMenuItem.Text = "Altı Çizili (Underline)";
            altiCiziliMenuItem.Click += btnAltiCizili_Click;

            // lblArama
            lblArama.AutoSize = true;
            lblArama.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblArama.Location = new Point(16, 34);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(140, 17);
            lblArama.Text = "Notlarda Ara / Filtrele:";

            // txtArama
            txtArama.Location = new Point(16, 54);
            txtArama.Name = "txtArama";
            txtArama.PlaceholderText = "Kelime yazın...";
            txtArama.Size = new Size(165, 23);
            txtArama.TextChanged += FiltreDegisti;

            // cmbKategoriFiltre
            cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategoriFiltre.Items.AddRange(new object[] { "Tümü", "Genel", "Ders", "Proje", "Kişisel", "Önemli" });
            cmbKategoriFiltre.Location = new Point(186, 54);
            cmbKategoriFiltre.Name = "cmbKategoriFiltre";
            cmbKategoriFiltre.Size = new Size(90, 23);
            cmbKategoriFiltre.SelectedIndex = 0;
            cmbKategoriFiltre.SelectedIndexChanged += FiltreDegisti;

            // lstNotlar
            lstNotlar.FormattingEnabled = true;
            lstNotlar.ItemHeight = 15;
            lstNotlar.Location = new Point(16, 85);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(260, 370);
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

            // btnJsonKaydet
            btnJsonKaydet.Location = new Point(16, 464);
            btnJsonKaydet.Name = "btnJsonKaydet";
            btnJsonKaydet.Size = new Size(260, 32);
            btnJsonKaydet.Text = "Tümünü JSON Olarak Kaydet";
            btnJsonKaydet.Click += btnJsonKaydet_Click;

            // lblBaslik
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBaslik.Location = new Point(296, 34);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(80, 17);
            lblBaslik.Text = "Not Başlığı:";

            // txtBaslik
            txtBaslik.Location = new Point(296, 54);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(350, 23);

            // lblKategori
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKategori.Location = new Point(658, 34);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(65, 17);
            lblKategori.Text = "Kategori:";

            // cmbKategori
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Items.AddRange(new object[] { "Genel", "Ders", "Proje", "Kişisel", "Önemli" });
            cmbKategori.Location = new Point(658, 54);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(146, 23);
            cmbKategori.SelectedIndex = 0;

            // lblTarihler
            lblTarihler.AutoSize = true;
            lblTarihler.ForeColor = Color.DimGray;
            lblTarihler.Location = new Point(296, 84);
            lblTarihler.Name = "lblTarihler";
            lblTarihler.Size = new Size(210, 15);
            lblTarihler.Text = "Oluşturma: - | Son Düzenleme: -";

            // lblIcerik
            lblIcerik.AutoSize = true;
            lblIcerik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIcerik.Location = new Point(296, 112);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.Size = new Size(76, 17);
            lblIcerik.Text = "Not İçeriği:";

            // btnKalin
            btnKalin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKalin.Location = new Point(696, 106);
            btnKalin.Name = "btnKalin";
            btnKalin.Size = new Size(32, 26);
            btnKalin.Text = "B";
            btnKalin.Click += btnKalin_Click;

            // btnItalik
            btnItalik.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            btnItalik.Location = new Point(734, 106);
            btnItalik.Name = "btnItalik";
            btnItalik.Size = new Size(32, 26);
            btnItalik.Text = "I";
            btnItalik.Click += btnItalik_Click;

            // btnAltiCizili
            btnAltiCizili.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            btnAltiCizili.Location = new Point(772, 106);
            btnAltiCizili.Name = "btnAltiCizili";
            btnAltiCizili.Size = new Size(32, 26);
            btnAltiCizili.Text = "U";
            btnAltiCizili.Click += btnAltiCizili_Click;

            // txtIcerik
            txtIcerik.Font = new Font("Segoe UI", 10F);
            txtIcerik.Location = new Point(296, 136);
            txtIcerik.Name = "txtIcerik";
            txtIcerik.Size = new Size(508, 274);
            txtIcerik.Text = "";

            // btnYeni
            btnYeni.Location = new Point(296, 420);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(95, 36);
            btnYeni.Text = "Temizle";
            btnYeni.Click += btnYeni_Click;

            // btnEkle
            btnEkle.BackColor = Color.FromArgb(46, 125, 50);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(399, 420);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(95, 36);
            btnEkle.Text = "Not Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;

            // btnGuncelle
            btnGuncelle.BackColor = Color.FromArgb(2, 119, 189);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(502, 420);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(95, 36);
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;

            // btnSil
            btnSil.BackColor = Color.FromArgb(198, 40, 40);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(605, 420);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(95, 36);
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;

            // btnTxtAktar
            btnTxtAktar.Location = new Point(708, 420);
            btnTxtAktar.Name = "btnTxtAktar";
            btnTxtAktar.Size = new Size(96, 36);
            btnTxtAktar.Text = ".TXT Aktar";
            btnTxtAktar.Click += btnTxtAktar_Click;

            // lblDurum
            lblDurum.AutoSize = true;
            lblDurum.ForeColor = Color.DarkSlateGray;
            lblDurum.Location = new Point(296, 470);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(150, 15);
            lblDurum.Text = "Durum: Hazır";

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 514);
            Controls.Add(lblDurum);
            Controls.Add(btnTxtAktar);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(btnYeni);
            Controls.Add(txtIcerik);
            Controls.Add(btnAltiCizili);
            Controls.Add(btnItalik);
            Controls.Add(btnKalin);
            Controls.Add(lblIcerik);
            Controls.Add(lblTarihler);
            Controls.Add(cmbKategori);
            Controls.Add(lblKategori);
            Controls.Add(txtBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(btnJsonKaydet);
            Controls.Add(lstNotlar);
            Controls.Add(cmbKategoriFiltre);
            Controls.Add(txtArama);
            Controls.Add(lblArama);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH 219 - Not Defteri Uygulaması (Dosya İşlemleri & Serileştirme)";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}