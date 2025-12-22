using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SinemaOtomasyonu2
{
    public partial class FrmBiletlerim : Form
    {
        FlowLayoutPanel pnlListe;
        Panel pnlMerkez; // İçeriği ortalamak için taşıyıcı panel

        // Tasarım Renkleri
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrZemin = Color.FromArgb(245, 245, 247);
        Color clrKirmizi = Color.FromArgb(220, 53, 69);

        public FrmBiletlerim()
        {
            this.Text = "Biletlerim";

            // --- 1. TAM EKRAN AYARLARI ---
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrZemin;

            ArayuzuKur();
            BiletleriGetir();
        }

        private void ArayuzuKur()
        {
            // --- KAPATMA BUTONU (SAĞ ÜST KÖŞE) ---
            Button btnKapat = new Button
            {
                Text = "X",
                Size = new Size(50, 50),
                Location = new Point(Screen.PrimaryScreen.Bounds.Width - 60, 20),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.DarkGray,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatAppearance.MouseOverBackColor = clrKirmizi;

            // --- DÜZELTİLEN KISIM: MouseOverForeColor YOKTUR, EVENT İLE YAPILIR ---
            btnKapat.MouseEnter += (s, e) => { btnKapat.ForeColor = Color.White; };
            btnKapat.MouseLeave += (s, e) => { btnKapat.ForeColor = Color.DarkGray; };
            // ---------------------------------------------------------------------

            btnKapat.Click += (s, e) => this.Close();
            this.Controls.Add(btnKapat);

            // --- MERKEZ PANEL (İÇERİĞİ ORTALAMAK İÇİN) ---
            pnlMerkez = new Panel
            {
                Size = new Size(1000, Screen.PrimaryScreen.Bounds.Height),
                BackColor = clrZemin
            };
            // Ekranın tam ortasına yerleştiriyoruz
            pnlMerkez.Location = new Point((Screen.PrimaryScreen.Bounds.Width - pnlMerkez.Width) / 2, 0);
            this.Controls.Add(pnlMerkez);

            // --- BAŞLIK ---
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = clrZemin };
            Label lblBaslik = new Label { Text = "BİLETLERİM", Location = new Point(0, 40), Font = new Font("Segoe UI", 24, FontStyle.Bold), AutoSize = true, ForeColor = clrMor };
            pnlHeader.Controls.Add(lblBaslik);
            pnlMerkez.Controls.Add(pnlHeader);

            // --- LİSTE PANELİ ---
            pnlListe = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 50) // Alttan biraz boşluk
            };
            pnlMerkez.Controls.Add(pnlListe);
            pnlListe.BringToFront();
        }

        private void BiletleriGetir()
        {
            pnlListe.Controls.Clear();

            // Eğer giriş yoksa boş döner
            if (FrmAnaSayfa.AktifKullaniciID == 0) return;

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    // Biletler tablosu ile Filmler tablosunu birleştiriyoruz
                    string sql = @"
                        SELECT B.*, F.ResimYolu, F.Tur 
                        FROM Biletler B
                        LEFT JOIN Filmler F ON B.FilmAdi = F.Ad
                        WHERE B.KullaniciId = @uid 
                        ORDER BY B.Id DESC";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@uid", FrmAnaSayfa.AktifKullaniciID);
                    SqlDataReader dr = cmd.ExecuteReader();

                    bool kayitVar = false;
                    while (dr.Read())
                    {
                        kayitVar = true;
                        KartOlustur(dr);
                    }

                    if (!kayitVar)
                    {
                        Label lblBos = new Label { Text = "Henüz satın aldığınız bir bilet bulunmamaktadır.", AutoSize = true, Font = new Font("Segoe UI", 14), ForeColor = Color.Gray, Margin = new Padding(20) };
                        pnlListe.Controls.Add(lblBos);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Biletler yüklenirken hata oluştu: " + ex.Message); }
        }

        private void KartOlustur(SqlDataReader dr)
        {
            // Verileri Oku
            int biletId = Convert.ToInt32(dr["Id"]);
            string filmAdi = dr["FilmAdi"].ToString();
            string tarih = dr["Tarih"] != DBNull.Value ? dr["Tarih"].ToString() : "Tarih Yok";
            string saat = dr["Saat"] != DBNull.Value ? dr["Saat"].ToString() : "";
            string mekan = dr["Mekan"] != DBNull.Value ? dr["Mekan"].ToString() : "";
            string salon = dr["Salon"] != DBNull.Value ? dr["Salon"].ToString() : "";
            string koltuk = dr["KoltukNo"].ToString();
            string yolcu = dr["AdSoyad"].ToString();
            string fiyat = dr["Fiyat"] != DBNull.Value ? dr["Fiyat"].ToString() : "0";

            string tur = dr["Tur"] != DBNull.Value ? dr["Tur"].ToString() : "Sinema";
            string resimYolu = dr["ResimYolu"] != DBNull.Value ? dr["ResimYolu"].ToString() : "";

            // --- ANA KART PANELİ ---
            Panel pnlKart = new Panel { Size = new Size(960, 200), BackColor = Color.White, Margin = new Padding(0, 0, 0, 30) };
            pnlKart.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlKart.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);

            // 1. SOL TARAFTA FİLM RESMİ
            PictureBox pb = new PictureBox { Size = new Size(130, 180), Location = new Point(10, 10), SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.WhiteSmoke };
            try { if (File.Exists(resimYolu)) pb.Image = Image.FromFile(resimYolu); } catch { }
            pnlKart.Controls.Add(pb);

            // 2. ORTA KISIM (DETAYLAR)
            // Film Adı
            Label lblFilm = new Label { Text = filmAdi, Location = new Point(160, 15), AutoSize = true, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = clrMor };

            // Tür | Tarih | Saat
            Label lblDetay = new Label { Text = $"{tur}  •  {tarih}  •  {saat}", Location = new Point(160, 55), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.Black };

            // Mekan ve Salon
            Label lblYer = new Label { Text = $"📍 {mekan} - {salon}", Location = new Point(160, 90), AutoSize = true, Font = new Font("Segoe UI", 11), ForeColor = Color.Gray };

            // Koltuk No
            Label lblKoltuk = new Label { Text = $"Koltuk: {koltuk}", Location = new Point(160, 125), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkSlateBlue };

            // Yolcu Adı
            Label lblYolcu = new Label { Text = $"Yolcu: {yolcu}", Location = new Point(160, 160), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = Color.DimGray };

            pnlKart.Controls.Add(lblFilm);
            pnlKart.Controls.Add(lblDetay);
            pnlKart.Controls.Add(lblYer);
            pnlKart.Controls.Add(lblKoltuk);
            pnlKart.Controls.Add(lblYolcu);

            // 3. SAĞ TARAF (BİLET İKONU VE İŞLEMLER)

            // Dikey Ayırıcı Çizgi
            Panel pnlCizgi = new Panel { Size = new Size(1, 160), Location = new Point(800, 20), BackColor = Color.LightGray };
            pnlKart.Controls.Add(pnlCizgi);

            // Bilet İkonu
            Label lblBiletIcon = new Label { Text = "🎫", Font = new Font("Segoe UI Emoji", 45), Location = new Point(830, 15), AutoSize = true };
            pnlKart.Controls.Add(lblBiletIcon);

            // Fiyat
            Label lblFiyatEtiket = new Label { Text = fiyat + " TL", Location = new Point(840, 95), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.Green };
            pnlKart.Controls.Add(lblFiyatEtiket);

            // İptal Butonu
            Button btnIptal = new Button { Text = "İptal Et", Size = new Size(110, 40), Location = new Point(825, 140), BackColor = clrKirmizi, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnIptal.Click += (s, e) => {
                DialogResult cvp = MessageBox.Show($"'{filmAdi}' filmi için {koltuk} numaralı bileti iptal etmek istediğinize emin misiniz?", "Bilet İptali", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cvp == DialogResult.Yes)
                {
                    BiletIptalEt(biletId);
                }
            };
            pnlKart.Controls.Add(btnIptal);

            pnlListe.Controls.Add(pnlKart);
        }

        private void BiletIptalEt(int id)
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Biletler WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Bilet başarıyla iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BiletleriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İptal işlemi sırasında hata: " + ex.Message);
            }
        }

        // Ekran boyutu değişirse ortalamayı koru
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (pnlMerkez != null)
                pnlMerkez.Location = new Point((this.Width - pnlMerkez.Width) / 2, 0);
        }
    }
}