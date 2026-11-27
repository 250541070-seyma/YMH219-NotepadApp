using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> tumNotlar = new List<Not>();
        private readonly string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notlar.json");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            NotlariYukle();
            ListeyiGuncelle();
        }

        // JSON Serileştirme ile Kaydetme
        private void NotlariKaydet(bool mesajGoster = false)
        {
            try
            {
                var secenekler = new JsonSerializerOptions { WriteIndented = true };
                string jsonVeri = JsonSerializer.Serialize(tumNotlar, secenekler);
                File.WriteAllText(dosyaYolu, jsonVeri);

                lblDurum.Text = $"Durum: Kaydedildi ({DateTime.Now:HH:mm:ss}) | Toplam {tumNotlar.Count} not";
                if (mesajGoster)
                {
                    MessageBox.Show("Tüm notlar JSON formatında başarıyla kaydedildi.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken hata oluştu:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // StreamReader ve JSON Deserialization ile Otomatik Yükleme + Hata Yönetimi
        private void NotlariYukle()
        {
            try
            {
                if (!File.Exists(dosyaYolu))
                {
                    tumNotlar = new List<Not>();
                    lblDurum.Text = "Durum: Kayıtlı dosya bulunamadı, yeni defter başlatıldı.";
                    return;
                }

                string jsonVeri;
                using (StreamReader sr = new StreamReader(dosyaYolu))
                {
                    jsonVeri = sr.ReadToEnd();
                }

                if (string.IsNullOrWhiteSpace(jsonVeri))
                {
                    tumNotlar = new List<Not>();
                    return;
                }

                tumNotlar = JsonSerializer.Deserialize<List<Not>>(jsonVeri) ?? new List<Not>();
                lblDurum.Text = $"Durum: {tumNotlar.Count} not otomatik olarak yüklendi.";
            }
            catch (JsonException)
            {
                MessageBox.Show("Kayıtlı JSON dosyası bozuk olduğu için boş liste ile başlandı.", "Bozuk Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tumNotlar = new List<Not>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya okunurken hata oluştu:\n{ex.Message}", "Okuma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tumNotlar = new List<Not>();
            }
        }

        // Arama ve Kategori Filtresine Göre Listeyi Yenileme
        private void ListeyiGuncelle()
        {
            string aranan = txtArama.Text.Trim().ToLower();
            string seciliKategori = cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";

            lstNotlar.Items.Clear();

            var filtrelenmis = tumNotlar
                .Where(n => (seciliKategori == "Tümü" || n.Kategori == seciliKategori) &&
                            (string.IsNullOrEmpty(aranan) ||
                             n.Baslik.ToLower().Contains(aranan) ||
                             n.Icerik.ToLower().Contains(aranan)))
                .OrderByDescending(n => n.DuzenlemeTarihi)
                .ToList();

            foreach (var not in filtrelenmis)
            {
                lstNotlar.Items.Add(not);
            }
        }

        private void AlanlariTemizle()
        {
            txtBaslik.Clear();
            txtIcerik.Clear();
            cmbKategori.SelectedIndex = 0;
            lblTarihler.Text = "Oluşturma: - | Son Düzenleme: -";
            lstNotlar.ClearSelected();
            txtBaslik.Focus();
        }

        private void btnYeni_Click(object? sender, EventArgs e)
        {
            AlanlariTemizle();
            lblDurum.Text = "Durum: Yeni not girişi için alanlar temizlendi.";
        }

        private void btnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Lütfen not için bir başlık giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            Not yeniNot = new Not
            {
                Baslik = txtBaslik.Text.Trim(),
                Icerik = txtIcerik.Text,
                Kategori = cmbKategori.SelectedItem?.ToString() ?? "Genel",
                OlusturmaTarihi = DateTime.Now,
                DuzenlemeTarihi = DateTime.Now
            };

            tumNotlar.Add(yeniNot);
            NotlariKaydet(); // Otomatik kaydet
            ListeyiGuncelle();
            AlanlariTemizle();
        }

        private void btnGuncelle_Click(object? sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not seciliNot)
            {
                MessageBox.Show("Güncellemek için listeden bir not seçmelisiniz.", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Not başlığı boş bırakılamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            seciliNot.Baslik = txtBaslik.Text.Trim();
            seciliNot.Icerik = txtIcerik.Text;
            seciliNot.Kategori = cmbKategori.SelectedItem?.ToString() ?? "Genel";
            seciliNot.DuzenlemeTarihi = DateTime.Now;

            NotlariKaydet(); // Otomatik kaydet
            ListeyiGuncelle();
            lblTarihler.Text = $"Oluşturma: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son Düzenleme: {seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not seciliNot)
            {
                MessageBox.Show("Silmek için listeden bir not seçmelisiniz.", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show($"'{seciliNot.Baslik}' başlıklı notu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                tumNotlar.Remove(seciliNot);
                NotlariKaydet(); // Otomatik kaydet
                ListeyiGuncelle();
                AlanlariTemizle();
            }
        }

        private void btnJsonKaydet_Click(object? sender, EventArgs e)
        {
            NotlariKaydet(mesajGoster: true);
        }

        private void jsonYukleMenuItem_Click(object? sender, EventArgs e)
        {
            NotlariYukle();
            ListeyiGuncelle();
        }

        // StreamWriter ile Düz Metin (.txt) Dışa Aktarma
        private void btnTxtAktar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(txtIcerik.Text))
            {
                MessageBox.Show("Dışa aktarılacak geçerli bir not içeriği bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"{txtBaslik.Text.Trim()}.txt",
                Title = "Notu Düz Metin (.txt) Olarak Dışa Aktar"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine($"Başlık   : {txtBaslik.Text.Trim()}");
                        sw.WriteLine($"Kategori : {cmbKategori.SelectedItem}");
                        sw.WriteLine($"Tarih    : {DateTime.Now:dd.MM.yyyy HH:mm}");
                        sw.WriteLine(new string('-', 45));
                        sw.WriteLine(txtIcerik.Text);
                    }

                    lblDurum.Text = "Durum: Not .txt dosyası olarak dışa aktarıldı.";
                    MessageBox.Show("Not başarıyla düz metin (.txt) olarak kaydedildi.", "Dışa Aktarma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dosya yazılırken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // RichTextBox Basit Biçimlendirme (Kalın / İtalik / Altı Çizili)
        private void YaziStiliDegistir(FontStyle stil)
        {
            Font mevcutFont = txtIcerik.SelectionFont ?? txtIcerik.Font;
            FontStyle yeniStil = mevcutFont.Style ^ stil;
            txtIcerik.SelectionFont = new Font(mevcutFont.FontFamily, mevcutFont.Size, yeniStil);
            txtIcerik.Focus();
        }

        private void btnKalin_Click(object? sender, EventArgs e) => YaziStiliDegistir(FontStyle.Bold);
        private void btnItalik_Click(object? sender, EventArgs e) => YaziStiliDegistir(FontStyle.Italic);
        private void btnAltiCizili_Click(object? sender, EventArgs e) => YaziStiliDegistir(FontStyle.Underline);

        private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not seciliNot)
            {
                txtBaslik.Text = seciliNot.Baslik;
                txtIcerik.Text = seciliNot.Icerik;
                cmbKategori.SelectedItem = cmbKategori.Items.Contains(seciliNot.Kategori) ? seciliNot.Kategori : "Genel";
                lblTarihler.Text = $"Oluşturma: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son Düzenleme: {seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            }
        }

        private void FiltreDegisti(object? sender, EventArgs e)
        {
            ListeyiGuncelle();
        }

        private void cikisMenuItem_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}