using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SinemaOtomasyonu2
{
    public partial class FrmDetay : Form
    {
        private string _filmAdi;

        // UI Nesneleri
        Panel pnlContainer;
        PictureBox pbResim;
        Label lblAd, lblTurSure, lblPuan, lblYonetmen, lblOyuncular, lblOzetBaslik, lblOzet, lblFiyat;
        Button btnSepeteEkle, btnSatinAl, btnSeanslar, btnKapat;

        // Renkler
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrTuruncu = Color.FromArgb(255, 152, 0);
        Color clrKirmizi = Color.FromArgb(220, 53, 69);
        Color clrMavi = Color.FromArgb(0, 123, 255);
        Color clrGri = Color.FromArgb(64, 64, 64);
        Color clrZemin = Color.WhiteSmoke;

        public FrmDetay(string filmAdi)
        {
            _filmAdi = filmAdi;
            // InitializeComponentFix(); // Gerekirse eklenir
            this.Text = "Film Detayı";
            this.BackColor = clrZemin;
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            ArayuzuOlustur();
            FilmBilgileriniGetir();
        }

        private void ArayuzuOlustur()
        {
            // KAPATMA BUTONU
            btnKapat = new Button { Text = "X", Size = new Size(40, 40), Location = new Point(Screen.PrimaryScreen.Bounds.Width - 50, 10), FlatStyle = FlatStyle.Flat, ForeColor = Color.Black, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKapat.Click += (s, e) => this.Close();
            this.Controls.Add(btnKapat);

            // ORTA KUTU
            pnlContainer = new Panel { Size = new Size(1100, 750), BackColor = Color.White, Padding = new Padding(20) };
            pnlContainer.Location = new Point((Screen.PrimaryScreen.Bounds.Width - pnlContainer.Width) / 2, (Screen.PrimaryScreen.Bounds.Height - pnlContainer.Height) / 2);
            pnlContainer.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlContainer.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
            this.Controls.Add(pnlContainer);

            // RESİM
            pbResim = new PictureBox { Size = new Size(400, 600), Location = new Point(30, 50), SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.LightGray };
            pnlContainer.Controls.Add(pbResim);

            int textX = 460;
            lblAd = new Label { Text = _filmAdi, Location = new Point(textX, 40), AutoSize = true, MaximumSize = new Size(600, 0), Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = clrMor };
            pnlContainer.Controls.Add(lblAd);

            lblTurSure = new Label { Text = "Tür | Süre", Location = new Point(textX, 100), AutoSize = true, Font = new Font("Segoe UI", 12), ForeColor = clrGri };
            pnlContainer.Controls.Add(lblTurSure);

            lblYonetmen = new Label { Text = "Yönetmen: -", Location = new Point(textX, 135), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            pnlContainer.Controls.Add(lblYonetmen);

            lblOyuncular = new Label { Text = "Oyuncular: -", Location = new Point(textX, 165), AutoSize = true, MaximumSize = new Size(600, 0), Font = new Font("Segoe UI", 11, FontStyle.Italic), ForeColor = Color.DimGray };
            pnlContainer.Controls.Add(lblOyuncular);

            lblPuan = new Label { Text = "IMDb: -", Location = new Point(textX, 200), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = clrTuruncu };
            pnlContainer.Controls.Add(lblPuan);

            lblOzetBaslik = new Label { Text = "ÖZET", Location = new Point(textX, 240), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold | FontStyle.Underline), ForeColor = Color.Black };
            pnlContainer.Controls.Add(lblOzetBaslik);

            lblOzet = new Label { Text = "Yükleniyor...", Location = new Point(textX, 265), Size = new Size(600, 160), Font = new Font("Segoe UI", 11), ForeColor = Color.FromArgb(40, 40, 40), AutoEllipsis = true };
            pnlContainer.Controls.Add(lblOzet);

            lblFiyat = new Label { Text = "Bilet: 150 TL", Location = new Point(textX, 450), AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.Green };
            pnlContainer.Controls.Add(lblFiyat);

            // BUTONLAR
            btnSepeteEkle = new Button { Text = "🛒 Sepete Ekle", Size = new Size(200, 55), Location = new Point(textX, 510), FlatStyle = FlatStyle.Flat, BackColor = clrTuruncu, ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSepeteEkle.Click += BtnSepeteEkle_Click;
            pnlContainer.Controls.Add(btnSepeteEkle);

            btnSatinAl = new Button { Text = "🎟 Hızlı Bilet Al", Size = new Size(200, 55), Location = new Point(textX + 220, 510), FlatStyle = FlatStyle.Flat, BackColor = clrKirmizi, ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSatinAl.Click += BtnSatinAl_Click;
            pnlContainer.Controls.Add(btnSatinAl);

            btnSeanslar = new Button { Text = "📅  Tüm Seanslar & Mekanlar", Size = new Size(420, 45), Location = new Point(textX, 580), FlatStyle = FlatStyle.Flat, BackColor = clrMavi, ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSeanslar.Click += BtnSeanslar_Click;
            pnlContainer.Controls.Add(btnSeanslar);
        }

        private void FilmBilgileriniGetir()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiGetir())
                {
                    baglanti.Open();
                    string sorgu = "SELECT TOP 1 * FROM Filmler WHERE Ad = @ad";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@ad", _filmAdi);

                    SqlDataReader r = komut.ExecuteReader();
                    if (r.Read())
                    {
                        lblAd.Text = r["Ad"].ToString();

                        string tur = "Sinema";
                        string sure = "120 dk";
                        string yonetmen = r["Yonetmen"] != DBNull.Value ? r["Yonetmen"].ToString() : "Bilinmiyor";
                        string oyuncular = r["Oyuncular"] != DBNull.Value ? r["Oyuncular"].ToString() : "-";
                        string ozet = r["Ozet"] != DBNull.Value ? r["Ozet"].ToString() : "Özet bulunamadı.";
                        string puan = r["Puan"] != DBNull.Value ? r["Puan"].ToString() : "7.0";

                        try { if (r["Tur"] != DBNull.Value) tur = r["Tur"].ToString(); } catch { }
                        try { if (r["Sure"] != DBNull.Value) sure = r["Sure"].ToString(); } catch { }

                        // Fiyat (Veritabanında varsa)
                        try
                        {
                            if (r.GetSchemaTable().Select("ColumnName='Fiyat'").Length > 0 && r["Fiyat"] != DBNull.Value)
                                lblFiyat.Text = "Bilet: " + r["Fiyat"].ToString() + " TL";
                        }
                        catch { }

                        lblTurSure.Text = $"{tur}  |  {sure}";
                        lblYonetmen.Text = $"Yönetmen: {yonetmen}";
                        lblOyuncular.Text = $"Oyuncular: {oyuncular}";
                        lblOzet.Text = ozet;
                        lblPuan.Text = $"IMDb: {puan}";

                        try { pbResim.LoadAsync(r["ResimYolu"].ToString()); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // --- GÜNCELLENEN KISIM: SEPETE EKLEME ---
        private void BtnSepeteEkle_Click(object sender, EventArgs e)
        {
            // Giriş Yapılmamışsa Uyarı
            if (FrmAnaSayfa.AktifKullaniciID == 0 && !FrmAnaSayfa.IsAdmin)
            {
                MessageBox.Show("Sepeti kullanmak için giriş yapmalısınız.");
                new FrmGiris().ShowDialog();
                return;
            }

            // Sepet Sınıfına Ekle
            // lblFiyat.Text örneğin "Bilet: 150 TL" şeklinde, olduğu gibi gönderiyoruz, Sepet formunda temizleriz.
            Sepet.Ekle(_filmAdi, lblFiyat.Text);

            DialogResult cvp = MessageBox.Show("Film sepete eklendi! Sepete gitmek ister misiniz?", "Başarılı", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (cvp == DialogResult.Yes)
            {
                new FrmSepet().ShowDialog();
            }
        }

        private void BtnSatinAl_Click(object sender, EventArgs e)
        {
            // Giriş Yapılmamışsa
            if (FrmAnaSayfa.AktifKullaniciID == 0 && !FrmAnaSayfa.IsAdmin)
            {
                MessageBox.Show("Lütfen önce giriş yapınız.");
                new FrmGiris().ShowDialog();
                return;
            }

            // --- DEĞİŞİKLİK BURADA: ADMİN İSE KONTROLÜ GEÇ ---
            if (!FrmAnaSayfa.IsAdmin)
            {
                // Normal kullanıcı ise profili kontrol et
                if (!ProfilTamMi(FrmAnaSayfa.AktifKullaniciID))
                {
                    // Profil eksikse Hesabım sayfasını aç
                    new FrmHesabim().ShowDialog();
                    return;
                }
            }
            // ------------------------------------------------

            // Her şey tamamsa veya Admin ise Koltuk Sayfasına git
            this.Hide();
            FrmKoltuk koltukFormu = new FrmKoltuk();
            koltukFormu.FilmAdi = lblAd.Text;
            koltukFormu.ShowDialog();
            this.Show();
        }

        private void BtnSeanslar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_filmAdi))
                new FrmSeanslar(_filmAdi).ShowDialog();
        }

        private bool ProfilTamMi(int id)
        {
            bool tamMi = false;
            string eksikMesaji = "";

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiGetir())
                {
                    baglanti.Open();
                    string sorgu = "SELECT Cinsiyet, DogumTarihi FROM Kullanicilar WHERE Id = @id";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@id", id);

                    SqlDataReader r = komut.ExecuteReader();
                    if (r.Read())
                    {
                        string cinsiyet = r["Cinsiyet"] != DBNull.Value ? r["Cinsiyet"].ToString() : "";
                        string dogum = r["DogumTarihi"] != DBNull.Value ? r["DogumTarihi"].ToString() : "";

                        if (string.IsNullOrEmpty(cinsiyet)) eksikMesaji += "- Cinsiyet\n";
                        if (string.IsNullOrEmpty(dogum)) eksikMesaji += "- Doğum Tarihi\n";

                        if (eksikMesaji == "") tamMi = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                return false;
            }

            if (!tamMi)
            {
                MessageBox.Show("Bilet alabilmek için lütfen şu bilgilerinizi tamamlayınız:\n\n" + eksikMesaji, "Eksik Profil Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return tamMi;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (pnlContainer != null)
                pnlContainer.Location = new Point((this.Width - pnlContainer.Width) / 2, (this.Height - pnlContainer.Height) / 2);
        }
    }
}