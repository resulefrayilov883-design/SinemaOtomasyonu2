using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic; // List için gerekli

namespace SinemaOtomasyonu2
{
    public class FrmSeanslar : Form
    {
        private string _filmAdi;
        private FlowLayoutPanel pnlListe;

        // Filtreler
        private ComboBox cmbTarihFiltre;
        private ComboBox cmbSehirFiltre;

        public FrmSeanslar(string filmAdi)
        {
            _filmAdi = filmAdi;

            // FORM AYARLARI
            this.Text = "Seanslar - " + filmAdi;
            this.Size = new Size(1000, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

            // BAŞLIK
            Label lblBaslik = new Label { Text = _filmAdi, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(119, 29, 166), Location = new Point(20, 10), AutoSize = true };
            this.Controls.Add(lblBaslik);

            // --- FİLTRE PANELİ (YENİ EKLENDİ - HIZ İÇİN) ---
            GroupBox grpFiltre = new GroupBox { Text = "Hızlı Filtrele", Location = new Point(20, 50), Size = new Size(940, 70), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            this.Controls.Add(grpFiltre);

            Label lblTarih = new Label { Text = "Tarih:", Location = new Point(20, 30), AutoSize = true, Font = new Font("Segoe UI", 9) };
            grpFiltre.Controls.Add(lblTarih);

            cmbTarihFiltre = new ComboBox { Location = new Point(70, 27), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbTarihFiltre.SelectedIndexChanged += Filtre_Degisti;
            grpFiltre.Controls.Add(cmbTarihFiltre);

            Label lblSehir = new Label { Text = "Şehir:", Location = new Point(300, 30), AutoSize = true, Font = new Font("Segoe UI", 9) };
            grpFiltre.Controls.Add(lblSehir);

            cmbSehirFiltre = new ComboBox { Location = new Point(350, 27), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbSehirFiltre.SelectedIndexChanged += Filtre_Degisti;
            grpFiltre.Controls.Add(cmbSehirFiltre);

            Button btnTemizle = new Button { Text = "Tümünü Göster", Location = new Point(580, 25), Width = 120, Height = 30, BackColor = Color.Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnTemizle.Click += (s, e) => { cmbTarihFiltre.SelectedIndex = 0; cmbSehirFiltre.SelectedIndex = 0; }; // İlk (Tümü) seçeneğine dön
            grpFiltre.Controls.Add(btnTemizle);

            // LİSTE PANELİ
            pnlListe = new FlowLayoutPanel { Location = new Point(20, 130), Size = new Size(940, 570), AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            this.Controls.Add(pnlListe);

            // Önce filtreleri doldur, sonra listeyi çağır
            FiltreleriDoldur();
        }

        private void FiltreleriDoldur()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();

                    // 1. Tarihleri Doldur
                    cmbTarihFiltre.Items.Add("Tümü");
                    // Sadece bu filmin olduğu tarihleri çek
                    string sqlTarih = "SELECT DISTINCT s.Tarih FROM Seanslar s JOIN Filmler f ON s.FilmId=f.Id WHERE f.Ad=@ad AND s.Tarih >= GETDATE() ORDER BY s.Tarih";
                    SqlCommand cmdTarih = new SqlCommand(sqlTarih, con);
                    cmdTarih.Parameters.AddWithValue("@ad", _filmAdi);
                    SqlDataReader drTarih = cmdTarih.ExecuteReader();
                    while (drTarih.Read())
                    {
                        DateTime dt = Convert.ToDateTime(drTarih["Tarih"]);
                        cmbTarihFiltre.Items.Add(dt.ToString("dd.MM.yyyy"));
                    }
                    drTarih.Close();

                    // 2. Şehirleri Doldur
                    cmbSehirFiltre.Items.Add("Tümü");
                    string sqlSehir = "SELECT DISTINCT s.Sehir FROM Seanslar s JOIN Filmler f ON s.FilmId=f.Id WHERE f.Ad=@ad";
                    SqlCommand cmdSehir = new SqlCommand(sqlSehir, con);
                    cmdSehir.Parameters.AddWithValue("@ad", _filmAdi);
                    SqlDataReader drSehir = cmdSehir.ExecuteReader();
                    while (drSehir.Read())
                    {
                        cmbSehirFiltre.Items.Add(drSehir["Sehir"].ToString());
                    }
                    drSehir.Close();
                }

                // Varsayılan Seçimler
                cmbTarihFiltre.SelectedIndex = 0;
                cmbSehirFiltre.SelectedIndex = 0;
            }
            catch { }
        }

        private void Filtre_Degisti(object sender, EventArgs e)
        {
            // Kullanıcı filtre değiştirdiğinde listeyi yenile
            VerileriListele();
        }

        private void VerileriListele()
        {
            // Panel güncellenirken titremeyi önlemek için (SuspendLayout)
            pnlListe.SuspendLayout();
            pnlListe.Controls.Clear();

            try
            {
                using (SqlConnection b = Veritabani.BaglantiGetir())
                {
                    b.Open();

                    // TEMEL SORGU
                    string sorgu = @"SELECT TOP 100 S.Id, S.Sehir, S.Mekan, S.Tarih, S.Saat, S.SalonAdi 
                                     FROM Seanslar S
                                     INNER JOIN Filmler F ON S.FilmId = F.Id
                                     WHERE F.Ad = @ad AND S.Tarih >= @bugun ";

                    // DİNAMİK FİLTRELEME
                    if (cmbTarihFiltre.SelectedIndex > 0) // "Tümü" değilse
                        sorgu += " AND S.Tarih = '" + DateTime.Parse(cmbTarihFiltre.Text).ToString("yyyy-MM-dd") + "'";

                    if (cmbSehirFiltre.SelectedIndex > 0) // "Tümü" değilse
                        sorgu += " AND S.Sehir = '" + cmbSehirFiltre.Text + "'";

                    sorgu += " ORDER BY S.Tarih, S.Saat ASC";

                    SqlCommand k = new SqlCommand(sorgu, b);
                    k.Parameters.AddWithValue("@ad", _filmAdi);
                    k.Parameters.AddWithValue("@bugun", DateTime.Today.ToString("yyyy-MM-dd"));

                    SqlDataReader r = k.ExecuteReader();
                    bool kayitVar = false;

                    while (r.Read())
                    {
                        kayitVar = true;

                        // --- TASARIM: Her seans için bir şerit (Panel) ---
                        Panel pnlSatir = new Panel { Size = new Size(900, 90), BackColor = Color.WhiteSmoke, Margin = new Padding(0, 0, 0, 15) };
                        // Performans için border çizimini kaldırabiliriz veya basit tutarız
                        pnlSatir.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlSatir.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);

                        // 1. Tarih Kutusu (Sol)
                        DateTime dt = Convert.ToDateTime(r["Tarih"]);
                        Label lblGun = new Label { Text = dt.Day.ToString(), Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(15, 15), Size = new Size(60, 35), TextAlign = ContentAlignment.MiddleCenter };
                        Label lblAy = new Label { Text = dt.ToString("MMMM"), Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, Location = new Point(15, 50), Size = new Size(60, 20), TextAlign = ContentAlignment.MiddleCenter };
                        pnlSatir.Controls.Add(lblGun); pnlSatir.Controls.Add(lblAy);

                        // Dikey Çizgi
                        Panel pnlCizgi = new Panel { Width = 1, Height = 60, BackColor = Color.LightGray, Location = new Point(90, 15) };
                        pnlSatir.Controls.Add(pnlCizgi);

                        // 2. Şehir ve Mekan Bilgisi (Orta)
                        Label lblSehir = new Label { Text = r["Sehir"].ToString().ToUpper(), Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkSlateBlue, Location = new Point(110, 15), AutoSize = true };
                        Label lblMekan = new Label { Text = "📍 " + r["Mekan"].ToString() + "  |  Salon: " + r["SalonAdi"].ToString(), Font = new Font("Segoe UI", 11), ForeColor = Color.DimGray, Location = new Point(112, 50), AutoSize = true };
                        pnlSatir.Controls.Add(lblSehir); pnlSatir.Controls.Add(lblMekan);

                        // 3. Saat Bilgisi (Orta - Sağ)
                        Label lblSaat = new Label { Text = r["Saat"].ToString(), Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(600, 30), AutoSize = true };
                        pnlSatir.Controls.Add(lblSaat);

                        // 4. SATIN AL Butonu (En Sağ)
                        Button btnBilet = new Button { Text = "Bilet Al  >", Size = new Size(140, 50), Location = new Point(740, 20), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };

                        btnBilet.Click += (s, e) => {
                            if (FrmAnaSayfa.AktifKullaniciID == 0 && !FrmAnaSayfa.IsAdmin)
                            {
                                MessageBox.Show("Bilet almak için lütfen giriş yapınız.");
                                new FrmGiris().ShowDialog();
                                return;
                            }

                            // Sinema Perdesini (Koltuk Seçimi) Aç
                            this.Hide();
                            // Hata vermemesi için film adını constructor'a gönderiyoruz
                            FrmKoltuk koltuk = new FrmKoltuk(_filmAdi);
                            koltuk.ShowDialog();
                            this.Close();
                        };
                        pnlSatir.Controls.Add(btnBilet);

                        pnlListe.Controls.Add(pnlSatir);
                    }

                    if (!kayitVar)
                    {
                        Label lblYok = new Label { Text = "Seçilen kriterlere uygun seans bulunamadı.", AutoSize = true, ForeColor = Color.Red, Location = new Point(20, 20), Font = new Font("Segoe UI", 12) };
                        pnlListe.Controls.Add(lblYok);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seanslar listelenirken hata: " + ex.Message);
            }
            finally
            {
                // İşlem bitince çizimi devam ettir (Donmayı engeller)
                pnlListe.ResumeLayout();
            }
        }
    }
}