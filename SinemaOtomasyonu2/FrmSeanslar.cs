using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SinemaOtomasyonu2
{
    public class FrmSeanslar : Form
    {
        private string _filmAdi;
        private FlowLayoutPanel pnlListe;

        public FrmSeanslar(string filmAdi)
        {
            _filmAdi = filmAdi;

            this.Text = "Seanslar - " + filmAdi;
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

            // BAŞLIK
            Label lblBaslik = new Label { Text = _filmAdi + " - Gösterim Programı", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(119, 29, 166), Location = new Point(20, 20), AutoSize = true };
            this.Controls.Add(lblBaslik);

            Label lblBilgi = new Label { Text = "Aşağıdaki listeden size uygun tarih ve mekanı seçip biletinizi alabilirsiniz.", Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, Location = new Point(22, 60), AutoSize = true };
            this.Controls.Add(lblBilgi);

            // LİSTE PANELİ
            pnlListe = new FlowLayoutPanel { Location = new Point(20, 100), Size = new Size(840, 450), AutoScroll = true };
            this.Controls.Add(pnlListe);

            VerileriListele();
        }

        private void VerileriListele()
        {
            try
            {
                using (SqlConnection b = Veritabani.BaglantiGetir())
                {
                    b.Open();

                    // --- DÜZELTME BURADA ---
                    // "Ad = @ad" diyerek isme göre arıyoruz.
                    // Tarih filtresi de ekledik (Bugün ve sonrası)
                    string sorgu = "SELECT * FROM Filmler WHERE Ad = @ad AND Tarih >= @bugun ORDER BY Tarih ASC";

                    SqlCommand k = new SqlCommand(sorgu, b);
                    k.Parameters.AddWithValue("@ad", _filmAdi);
                    k.Parameters.AddWithValue("@bugun", DateTime.Today);

                    SqlDataReader r = k.ExecuteReader();
                    bool kayitVar = false;

                    while (r.Read())
                    {
                        kayitVar = true;

                        // Her seans için bir şerit (Panel) oluştur
                        Panel pnlSatir = new Panel { Size = new Size(810, 80), BackColor = Color.WhiteSmoke, Margin = new Padding(0, 0, 0, 10) };
                        pnlSatir.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlSatir.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);

                        // 1. Tarih Kutusu (Sol)
                        DateTime dt = Convert.ToDateTime(r["Tarih"]);
                        Label lblGun = new Label { Text = dt.Day.ToString(), Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(10, 15), Size = new Size(50, 30), TextAlign = ContentAlignment.MiddleCenter };
                        Label lblAy = new Label { Text = dt.ToString("MMMM"), Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, Location = new Point(10, 45), Size = new Size(50, 20), TextAlign = ContentAlignment.MiddleCenter };
                        pnlSatir.Controls.Add(lblGun); pnlSatir.Controls.Add(lblAy);

                        // 2. Şehir ve Mekan Bilgisi (Orta)
                        Label lblSehir = new Label { Text = r["Sehir"].ToString().ToUpper(), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.DarkSlateBlue, Location = new Point(80, 15), AutoSize = true };

                        // Saati veritabanında varsa çek, yoksa varsayılan yaz
                        string saat = "20:00";
                        // if(r["Saat"] != DBNull.Value) saat = r["Saat"].ToString(); // Eğer Saat sütunun varsa bunu aç

                        Label lblMekan = new Label { Text = "📍 " + r["Mekan"].ToString() + "  |  🕒 " + saat, Font = new Font("Segoe UI", 10), ForeColor = Color.DimGray, Location = new Point(80, 45), AutoSize = true };

                        pnlSatir.Controls.Add(lblSehir); pnlSatir.Controls.Add(lblMekan);

                        // 3. Butonlar (Sağ)

                        // Sepet İkonu
                        Button btnSepet = new Button { Text = "🛒", Size = new Size(50, 50), Location = new Point(650, 15), FlatStyle = FlatStyle.Flat, BackColor = Color.Orange, ForeColor = Color.White, Font = new Font("Segoe UI", 14) };
                        btnSepet.Click += (s, e) => {
                            if (FrmAnaSayfa.AktifKullaniciID == 0) MessageBox.Show("Sepete eklemek için lütfen giriş yapınız.");
                            else MessageBox.Show("Bu seans sepete eklendi!");
                        };
                        pnlSatir.Controls.Add(btnSepet);

                        // Bilet Al Butonu
                        Button btnBilet = new Button { Text = "Bilet Al  🎟", Size = new Size(100, 50), Location = new Point(705, 15), FlatStyle = FlatStyle.Flat, BackColor = Color.SeaGreen, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
                        btnBilet.Click += (s, e) => {
                            if (FrmAnaSayfa.AktifKullaniciID == 0)
                            {
                                MessageBox.Show("Bilet almak için lütfen giriş yapınız.");
                                new FrmGiris().ShowDialog();
                                return;
                            }

                            // Seçilen bu özel seans için koltuk ekranını aç
                            this.Hide();
                            FrmKoltuk koltuk = new FrmKoltuk();
                            koltuk.FilmAdi = _filmAdi;
                            // İleride buraya Tarih/Saat bilgisini de aktarabilirsin: koltuk.Tarih = ...
                            koltuk.ShowDialog();
                            this.Close(); // İşlem bitince listeyi kapat
                        };
                        pnlSatir.Controls.Add(btnBilet);

                        pnlListe.Controls.Add(pnlSatir);
                    }

                    if (!kayitVar)
                    {
                        Label lblYok = new Label { Text = "Bu film için planlanmış bir seans bulunamadı.", AutoSize = true, ForeColor = Color.Red, Location = new Point(20, 20) };
                        pnlListe.Controls.Add(lblYok);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seanslar listelenirken hata: " + ex.Message);
            }
        }
    }
}