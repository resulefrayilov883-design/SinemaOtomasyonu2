using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Linq;

namespace SinemaOtomasyonu2
{
    public class FrmDetay : Form
    {
        // Artık isimle değil, veritabanındaki benzersiz ID ile çalışıyoruz
        string secilenFilmId;
        string filmAdi, resimYolu, ozet = "", tur = "", sure = "", sehir = "", mekan = "", tarih = "";
        string secilenSaat = "";

        Color clrMor = Color.FromArgb(119, 29, 166);

        public FrmDetay(string _id) // Constructor artık ID alıyor
        {
            secilenFilmId = _id;

            this.Text = "BİLET MATİK - Detaylar";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            VerileriGetir();
            ArayuzuKur();
        }

        private void VerileriGetir()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiGetir())
            {
                // Sorguyu ID'ye göre yapıyoruz, böylece sadece seçtiğimiz İstanbul'daki seans gelir
                SqlCommand komut = new SqlCommand("SELECT * FROM Filmler WHERE Id=@id", baglanti);
                komut.Parameters.AddWithValue("@id", secilenFilmId);
                try
                {
                    SqlDataReader oku = komut.ExecuteReader();
                    if (oku.Read())
                    {
                        filmAdi = oku["Ad"].ToString();
                        resimYolu = oku["ResimYolu"].ToString();
                        ozet = oku["Ozet"].ToString();
                        tur = oku["Tur"].ToString();
                        sure = oku["Sure"].ToString();
                        sehir = oku["Sehir"].ToString();
                        mekan = oku["Mekan"].ToString();
                        tarih = Convert.ToDateTime(oku["Tarih"]).ToString("dd.MM.yyyy");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Veri hatası: " + ex.Message); }
            }
        }

        private void ArayuzuKur()
        {
            // 1. SOL TARAF - AFİŞ
            PictureBox pbResim = new PictureBox
            {
                ImageLocation = resimYolu,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(320, 460),
                Location = new Point(25, 25),
                BackColor = Color.FromArgb(245, 245, 245)
            };
            this.Controls.Add(pbResim);

            int x = 370;

            // 2. SAĞ TARAF - BİLGİLER (Artık Filtreyle Uyumlu Gelir)
            Label lblBaslik = new Label { Text = filmAdi, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = clrMor, Location = new Point(x, 25), AutoSize = true };
            this.Controls.Add(lblBaslik);

            Label lblDetay = new Label
            {
                Text = $"📍 {sehir} - {mekan}\n📅 Tarih: {tarih}\n🎭 Tür: {tur}   ⏳ Süre: {sure}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(x, 75),
                Size = new Size(450, 50)
            };
            this.Controls.Add(lblDetay);

            Label lblOzetBaslik = new Label { Text = "FİLM ÖZETİ", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(x, 135), AutoSize = true };
            this.Controls.Add(lblOzetBaslik);

            Label lblOzet = new Label
            {
                Text = ozet,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(x, 160),
                Size = new Size(430, 100),
                AutoEllipsis = true
            };
            this.Controls.Add(lblOzet);

            // 3. SEANS SEÇİM ALANI
            Label lblSeansBaslik = new Label { Text = "SEANS SEÇİNİZ", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(x, 280), AutoSize = true };
            this.Controls.Add(lblSeansBaslik);

            string[] seanslar = { "12:00", "15:15", "18:30", "21:45" };
            int seansX = x;

            foreach (string saat in seanslar)
            {
                Button btnSaat = new Button
                {
                    Text = saat,
                    Size = new Size(85, 40),
                    Location = new Point(seansX, 310),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = clrMor,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnSaat.FlatAppearance.BorderColor = clrMor;

                btnSaat.Click += (s, e) =>
                {
                    foreach (Control c in this.Controls)
                        if (c is Button && seanslar.Contains(c.Text)) { c.BackColor = Color.White; c.ForeColor = clrMor; }
                    btnSaat.BackColor = clrMor;
                    btnSaat.ForeColor = Color.White;
                    secilenSaat = saat;
                };

                this.Controls.Add(btnSaat);
                seansX += 95;
            }

            // 4. BİLET AL BUTONU
            Button btnBiletAl = new Button
            {
                Text = "KOLTUK SEÇ VE DEVAM ET",
                Size = new Size(430, 55),
                Location = new Point(x, 430),
                BackColor = clrMor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBiletAl.FlatAppearance.BorderSize = 0;
            btnBiletAl.Click += (s, e) => {
                if (string.IsNullOrEmpty(secilenSaat)) { MessageBox.Show("Lütfen bir seans seçiniz."); return; }
                if (!Oturum.GirisYapildiMi) { MessageBox.Show("Lütfen önce giriş yapınız."); return; }

                // Burası Koltuk Seçimine gidecek veriler
                MessageBox.Show($"{filmAdi} için {secilenSaat} seansına bilet alınıyor...");
            };
            this.Controls.Add(btnBiletAl);
        }
    }
}