using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SinemaOtomasyonu2
{
    public partial class FrmHesabim : Form
    {
        // Renkler
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrZemin = Color.FromArgb(245, 245, 247);
        Color clrCizgi = Color.FromArgb(230, 230, 230);

        TextBox txtAd, txtSoyad, txtEmail, txtTelefon;
        ComboBox cmbUlke, cmbSehir, cmbCinsiyet;
        DateTimePicker dtpDogum;
        Panel pnlMerkezKutu; // Ana beyaz panel

        public FrmHesabim()
        {
            ArayuzuOlustur();
            BilgileriYukle();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Hesabım - Bilet Matik";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = clrZemin;

            // --- 1. SOL MENÜ ---
            Panel pnlSol = new Panel { Dock = DockStyle.Left, Width = 280, BackColor = Color.White };
            pnlSol.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrCizgi), 279, 0, 279, pnlSol.Height);
            this.Controls.Add(pnlSol);

            int menuY = 40;
            menuY = SolMenuButonEkle(pnlSol, "👤  Bilgilerim", menuY, true);
            menuY = SolMenuButonEkle(pnlSol, "🎫  Biletlerim", menuY, false);
            menuY = SolMenuButonEkle(pnlSol, "👛  Kredilerim", menuY, false);
            menuY = SolMenuButonEkle(pnlSol, "⚙️  Ayarlarım", menuY, false);
            menuY = SolMenuButonEkle(pnlSol, "📱  Bize Ulaşın", menuY, false);

            Button btnCikis = new Button { Text = "🚪  Çıkış Yap", Size = new Size(240, 45), Location = new Point(20, this.Height - 100), FlatStyle = FlatStyle.Flat, ForeColor = Color.Gray, Font = new Font("Segoe UI", 10), TextAlign = ContentAlignment.MiddleLeft, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnCikis.Click += (s, e) => { FrmAnaSayfa.AktifKullaniciID = 0; Application.OpenForms["FrmAnaSayfa"]?.Refresh(); this.Close(); };
            pnlSol.Controls.Add(btnCikis);

            // --- 2. MERKEZİ İÇERİK ALANI (ORTALAMA BURADA YAPILIYOR) ---
            Panel pnlIcerikTasiyici = new Panel { Dock = DockStyle.Fill }; // Tüm boş alanı kaplar
            this.Controls.Add(pnlIcerikTasiyici);

            // Başlıklar (Sabit durması için taşıyıcıya ekledik)
            Label lblBaslik = new Label { Text = "Bilgilerim", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(60, 40), AutoSize = true };
            pnlIcerikTasiyici.Controls.Add(lblBaslik);

            // ANA BEYAZ KUTU (PnlMerkezKutu)
            pnlMerkezKutu = new Panel { Size = new Size(1000, 650), BackColor = Color.White };
            // Dinamik Ortalama: Form açıldığında tam merkeze oturması için:
            pnlMerkezKutu.Location = new Point((Screen.PrimaryScreen.Bounds.Width - pnlMerkezKutu.Width - 280) / 2 + 50, 110);
            pnlIcerikTasiyici.Controls.Add(pnlMerkezKutu);

            Label lblAlt = new Label { Text = "Kişisel Bilgiler", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(40, 20), AutoSize = true };
            pnlMerkezKutu.Controls.Add(lblAlt);

            // Giriş Alanları (Görseldeki gibi ferah yerleşim)
            txtAd = InputEkle(pnlMerkezKutu, "Ad*", 40, 60, 440);
            txtSoyad = InputEkle(pnlMerkezKutu, "Soyad*", 520, 60, 440);

            cmbUlke = ComboEkle(pnlMerkezKutu, "Ülke", 40, 140, 440);
            cmbUlke.Items.Add("Türkiye"); cmbUlke.SelectedIndex = 0;

            cmbSehir = ComboEkle(pnlMerkezKutu, "Şehir", 520, 140, 440);
            cmbSehir.Items.AddRange(new string[] { "Antalya", "İstanbul", "Ankara", "İzmir", "Bursa" });

            cmbCinsiyet = ComboEkle(pnlMerkezKutu, "Cinsiyet", 40, 220, 440);
            cmbCinsiyet.Items.AddRange(new string[] { "Erkek", "Kadın", "Belirtmek İstemiyorum" });

            Label lblDogum = new Label { Text = "Doğum Tarihi (gg.aa.yyyy)", Location = new Point(520, 220), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) };
            dtpDogum = new DateTimePicker { Location = new Point(520, 245), Size = new Size(440, 35), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 11) };
            pnlMerkezKutu.Controls.AddRange(new Control[] { lblDogum, dtpDogum });

            // İLETİŞİM ALANI (Kutu içinde alt bölme)
            Label lblIletisimBaslik = new Label { Text = "İletişim Bilgileri", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(40, 330), AutoSize = true };
            pnlMerkezKutu.Controls.Add(lblIletisimBaslik);

            txtEmail = AltInputEkle(pnlMerkezKutu, "📧 E-Posta", 40, 370, 440);
            txtTelefon = AltInputEkle(pnlMerkezKutu, "📞 Telefon", 520, 370, 440);

            // Kaydet ve Kapat Butonları
            Button btnKaydet = new Button { Text = "Kaydet", Size = new Size(180, 45), Location = new Point(780, 560), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKaydet.Click += (s, e) => BilgileriGuncelle();

            Button btnKapat = new Button { Text = "Kapat", Size = new Size(180, 45), Location = new Point(580, 560), BackColor = Color.White, ForeColor = clrMor, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKapat.FlatAppearance.BorderColor = clrMor;
            btnKapat.Click += (s, e) => this.Close();

            pnlMerkezKutu.Controls.AddRange(new Control[] { btnKaydet, btnKapat });
        }

        // --- SQL İŞLEMLERİ (Aynen Korundu) ---
        private void BilgileriYukle()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Kullanicilar WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        string tamAd = dr["AdSoyad"].ToString();
                        txtAd.Text = tamAd.Split(' ')[0];
                        txtSoyad.Text = tamAd.Contains(" ") ? tamAd.Substring(tamAd.IndexOf(" ") + 1) : "";
                        txtEmail.Text = dr["Email"].ToString();
                        txtTelefon.Text = dr["Telefon"].ToString();
                        if (dr["Cinsiyet"] != DBNull.Value) cmbCinsiyet.SelectedItem = dr["Cinsiyet"].ToString();
                        if (dr["Ulke"] != DBNull.Value) cmbUlke.SelectedItem = dr["Ulke"].ToString();
                        if (dr["Sehir"] != DBNull.Value) cmbSehir.SelectedItem = dr["Sehir"].ToString();
                        if (dr["DogumTarihi"] != DBNull.Value) dtpDogum.Value = Convert.ToDateTime(dr["DogumTarihi"]);
                    }
                }
            }
            catch { }
        }

        private void BilgileriGuncelle()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = @"UPDATE Kullanicilar SET AdSoyad=@ad, Email=@mail, Telefon=@tel, 
                                    Cinsiyet=@cins, Ulke=@ulke, Sehir=@sehir, DogumTarihi=@dt WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text + " " + txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@mail", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@tel", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@cins", cmbCinsiyet.SelectedItem ?? "Belirtilmemiş");
                    cmd.Parameters.AddWithValue("@ulke", cmbUlke.SelectedItem ?? "Türkiye");
                    cmd.Parameters.AddWithValue("@sehir", cmbSehir.SelectedItem ?? "Antalya");
                    cmd.Parameters.AddWithValue("@dt", dtpDogum.Value);
                    cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Profiliniz başarıyla güncellendi!", "Başarılı");
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // --- YARDIMCI TASARIM METOTLARI ---
        private int SolMenuButonEkle(Panel p, string m, int y, bool a)
        {
            Button b = new Button { Text = "      " + m, Size = new Size(270, 50), Location = new Point(5, y), FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10, a ? FontStyle.Bold : FontStyle.Regular), ForeColor = a ? clrMor : Color.Gray, BackColor = Color.White };
            b.FlatAppearance.BorderSize = 0; p.Controls.Add(b); return y + 52;
        }

        private TextBox InputEkle(Panel p, string b, int x, int y, int w)
        {
            p.Controls.Add(new Label { Text = b, Location = new Point(x, y), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) });
            TextBox t = new TextBox { Location = new Point(x, y + 25), Size = new Size(w, 35), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12) };
            p.Controls.Add(t); return t;
        }

        private ComboBox ComboEkle(Panel p, string b, int x, int y, int w)
        {
            p.Controls.Add(new Label { Text = b, Location = new Point(x, y), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) });
            ComboBox c = new ComboBox { Location = new Point(x, y + 25), Size = new Size(w, 35), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 12), FlatStyle = FlatStyle.Flat };
            p.Controls.Add(c); return c;
        }

        private TextBox AltInputEkle(Panel p, string b, int x, int y, int w)
        {
            Panel sub = new Panel { Size = new Size(w, 80), Location = new Point(x, y), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.WhiteSmoke };
            sub.Controls.Add(new Label { Text = b, Location = new Point(15, 10), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) });
            TextBox t = new TextBox { Location = new Point(15, 35), Size = new Size(w - 30, 30), BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 11, FontStyle.Bold), BackColor = Color.WhiteSmoke };
            sub.Controls.Add(t); p.Controls.Add(sub); return t;
        }
    }
}