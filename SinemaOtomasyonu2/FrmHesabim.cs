using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace SinemaOtomasyonu2
{
    public partial class FrmHesabim : Form
    {
        // Renkler
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrZemin = Color.FromArgb(245, 245, 247);
        Color clrCizgi = Color.FromArgb(230, 230, 230);
        Color clrGriIcon = Color.FromArgb(200, 200, 200);

        TextBox txtAd, txtSoyad, txtEmail, txtTelefon, txtKimlik;
        Label lblKimlikBaslik;
        ComboBox cmbUlke, cmbSehir, cmbCinsiyet;
        DateTimePicker dtpDogum;
        Panel pnlMerkezKutu;
        PictureBox pbProfilResmi;
        Button btnResimSec, btnKaydet;

        // --- ÜLKE VE ŞEHİR VERİ SETİ (10 ÜLKE + TÜRKİYE 81 İL) ---
        Dictionary<string, List<string>> ulkeSehirData = new Dictionary<string, List<string>>()
        {
            { "Türkiye", new List<string> {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Aksaray", "Amasya", "Ankara", "Antalya", "Ardahan", "Artvin", "Aydın",
                "Balıkesir", "Bartın", "Batman", "Bayburt", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa",
                "Çanakkale", "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Düzce", "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir",
                "Gaziantep", "Giresun", "Gümüşhane", "Hakkari", "Hatay", "Iğdır", "Isparta", "İstanbul", "İzmir",
                "Kahramanmaraş", "Karabük", "Karaman", "Kars", "Kastamonu", "Kayseri", "Kırıkkale", "Kırklareli", "Kırşehir", "Kilis", "Kocaeli", "Konya", "Kütahya",
                "Malatya", "Manisa", "Mardin", "Mersin", "Muğla", "Muş", "Nevşehir", "Niğde", "Ordu", "Osmaniye", "Rize",
                "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas", "Şanlıurfa", "Şırnak", "Tekirdağ", "Tokat", "Trabzon", "Tunceli",
                "Uşak", "Van", "Yalova", "Yozgat", "Zonguldak"
            }},
            { "Almanya", new List<string> { "Berlin", "Münih", "Hamburg", "Frankfurt", "Köln" } },
            { "Amerika Birleşik Devletleri", new List<string> { "New York", "Los Angeles", "Chicago", "Miami", "Washington" } },
            { "Azerbaycan", new List<string> { "Bakü", "Gence", "Sumgayıt", "Nahçıvan", "Lankaran" } },
            { "İngiltere", new List<string> { "Londra", "Manchester", "Liverpool", "Birmingham" } },
            { "Fransa", new List<string> { "Paris", "Lyon", "Marsilya", "Nice" } },
            { "İtalya", new List<string> { "Roma", "Milano", "Napoli", "Venedik" } },
            { "Rusya", new List<string> { "Moskova", "St. Petersburg", "Kazan", "Novosibirsk" } },
            { "Japonya", new List<string> { "Tokyo", "Osaka", "Kyoto", "Yokohama" } },
            { "Çin", new List<string> { "Pekin", "Şanghay", "Shenzhen", "Guangzhou" } }
        };

        public FrmHesabim()
        {
            InitializeComponentFix();
            ArayuzuOlustur();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // --- SENARYO 1: ADMİN GİRİŞİ ---
            if (FrmAnaSayfa.IsAdmin)
            {
                txtAd.Text = "Sistem";
                txtSoyad.Text = "Yöneticisi";
                txtEmail.Text = "admin@biletmatik.com";
                txtTelefon.Text = "5550000000";
                txtKimlik.Text = "00000000000";
                cmbUlke.SelectedIndex = 0;

                btnKaydet.Enabled = false;
                btnKaydet.Text = "Yönetici (Değiştirilemez)";
                btnKaydet.BackColor = Color.Gray;
                MessageBox.Show("Yönetici modundasınız. Profil bilgileri sadece gösterim amaçlıdır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            // --- SENARYO 2: NORMAL KULLANICI GİRİŞİ ---
            else if (FrmAnaSayfa.AktifKullaniciID > 0)
            {
                BilgileriYukle();
            }
            // --- SENARYO 3: GİRİŞ YAPILMAMIŞ ---
            else
            {
                MessageBox.Show("Lütfen önce giriş yapınız.");
                this.Close();
            }
        }

        private void InitializeComponentFix() { this.DoubleBuffered = true; }

        private void ArayuzuOlustur()
        {
            this.Text = "Hesabım - Bilet Matik";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = clrZemin;

            // --- SOL MENÜ ---
            Panel pnlSol = new Panel { Dock = DockStyle.Left, Width = 280, BackColor = Color.White };
            pnlSol.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrCizgi), 279, 0, 279, pnlSol.Height);
            this.Controls.Add(pnlSol);

            int menuY = 40;
            // İSTEDİĞİN YENİ MENÜ SIRALAMASI
            menuY = SolMenuButonEkle(pnlSol, "👤  Bilgilerim", menuY, true);
            menuY = SolMenuButonEkle(pnlSol, "🎫  Biletlerim", menuY, false);
            menuY = SolMenuButonEkle(pnlSol, "💳  Kredilerim", menuY, false);
            menuY = SolMenuButonEkle(pnlSol, "🛡️  Güvenlik", menuY, false);
            menuY = SolMenuButonEkle(pnlSol, "⚙️  Ayarlar", menuY, false);
            menuY = SolMenuButonEkle(pnlSol, "ℹ️  Hakkında", menuY, false);
            menuY = SolMenuButonEkle(pnlSol, "📱  Bize Ulaşın", menuY, false);

            Button btnCikis = new Button { Text = "🚪  Çıkış Yap", Size = new Size(240, 45), Location = new Point(20, this.Height - 100), FlatStyle = FlatStyle.Flat, ForeColor = Color.Red, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnCikis.Click += (s, e) => { FrmAnaSayfa.AktifKullaniciID = 0; FrmAnaSayfa.IsAdmin = false; FrmAnaSayfa ana = (FrmAnaSayfa)Application.OpenForms["FrmAnaSayfa"]; if (ana != null) { ana.ButonlariGuncelle(); ana.CikisYapildi(); } this.Close(); };
            pnlSol.Controls.Add(btnCikis);

            // --- MERKEZİ İÇERİK ---
            Panel pnlIcerikTasiyici = new Panel { Dock = DockStyle.Fill };
            this.Controls.Add(pnlIcerikTasiyici);

            Label lblBaslik = new Label { Text = "Bilgilerim", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(60, 40), AutoSize = true };
            pnlIcerikTasiyici.Controls.Add(lblBaslik);

            pnlMerkezKutu = new Panel { Size = new Size(1000, 780), BackColor = Color.White };
            pnlMerkezKutu.Location = new Point((Screen.PrimaryScreen.Bounds.Width - pnlMerkezKutu.Width - 280) / 2 + 50, 110);
            pnlIcerikTasiyici.Controls.Add(pnlMerkezKutu);

            // PROFİL RESMİ
            pbProfilResmi = new PictureBox { Size = new Size(130, 130), Location = new Point(435, 30), SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.WhiteSmoke, Cursor = Cursors.Hand };
            pbProfilResmi.Paint += (s, e) => {
                GraphicsPath p = new GraphicsPath(); p.AddEllipse(0, 0, pbProfilResmi.Width, pbProfilResmi.Height); pbProfilResmi.Region = new Region(p); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                if (pbProfilResmi.Image == null) { using (SolidBrush brush = new SolidBrush(clrGriIcon)) { e.Graphics.FillEllipse(brush, 40, 25, 50, 50); GraphicsPath sh = new GraphicsPath(); sh.AddArc(15, 80, 100, 80, 180, 180); sh.CloseFigure(); e.Graphics.FillPath(brush, sh); } }
                e.Graphics.DrawEllipse(new Pen(clrCizgi, 3), 1, 1, pbProfilResmi.Width - 3, pbProfilResmi.Height - 3);
            };
            pbProfilResmi.Click += (s, e) => ResimSec();
            pnlMerkezKutu.Controls.Add(pbProfilResmi);

            btnResimSec = new Button { Text = "+", Size = new Size(35, 35), Location = new Point(540, 125), FlatStyle = FlatStyle.Flat, BackColor = clrMor, ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand };
            btnResimSec.FlatAppearance.BorderSize = 0;
            btnResimSec.Paint += (s, e) => { GraphicsPath p = new GraphicsPath(); p.AddEllipse(0, 0, btnResimSec.Width, btnResimSec.Height); btnResimSec.Region = new Region(p); };
            btnResimSec.Click += (s, e) => ResimSec();
            pnlMerkezKutu.Controls.Add(btnResimSec);
            btnResimSec.BringToFront();

            Label lblAlt = new Label { Text = "Kişisel Bilgiler", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(40, 210), AutoSize = true };
            pnlMerkezKutu.Controls.Add(lblAlt);

            // --- FORM ELEMANLARI ---
            int startY = 250;
            txtAd = InputEkle(pnlMerkezKutu, "Ad*", 40, startY, 440);
            txtSoyad = InputEkle(pnlMerkezKutu, "Soyad*", 520, startY, 440);

            // Ülke ve Şehir
            cmbUlke = ComboEkle(pnlMerkezKutu, "Ülke", 40, startY + 80, 440);
            var siraliUlkeler = ulkeSehirData.Keys.OrderBy(u => u).ToList();
            cmbUlke.Items.AddRange(siraliUlkeler.ToArray());

            cmbSehir = ComboEkle(pnlMerkezKutu, "Şehir", 520, startY + 80, 440);

            // --- KİMLİK NO ---
            lblKimlikBaslik = new Label { Text = "T.C. Kimlik No", Location = new Point(40, startY + 160), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) };
            pnlMerkezKutu.Controls.Add(lblKimlikBaslik);
            txtKimlik = new TextBox { Location = new Point(40, startY + 185), Size = new Size(440, 35), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12), MaxLength = 11 };
            pnlMerkezKutu.Controls.Add(txtKimlik);

            // Cinsiyet
            cmbCinsiyet = ComboEkle(pnlMerkezKutu, "Cinsiyet", 520, startY + 160, 440);
            cmbCinsiyet.Items.AddRange(new string[] { "Erkek", "Kadın", "Belirtmek İstemiyorum" });

            // Doğum Tarihi
            Label lblDogum = new Label { Text = "Doğum Tarihi (gg.aa.yyyy)", Location = new Point(40, startY + 240), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) };
            dtpDogum = new DateTimePicker { Location = new Point(40, startY + 265), Size = new Size(440, 35), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 11) };
            pnlMerkezKutu.Controls.AddRange(new Control[] { lblDogum, dtpDogum });

            // İletişim Bilgileri
            Label lblIletisimBaslik = new Label { Text = "İletişim Bilgileri", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(40, startY + 320), AutoSize = true };
            pnlMerkezKutu.Controls.Add(lblIletisimBaslik);

            txtEmail = AltInputEkle(pnlMerkezKutu, "📧 E-Posta", 40, startY + 360, 440);

            // --- TELEFON KUTUSU (GÜNCELLENDİ) ---
            txtTelefon = AltInputEkle(pnlMerkezKutu, "📞 Telefon (Başında 0 olmadan)", 520, startY + 360, 440);
            txtTelefon.MaxLength = 10; // Sınır 10 hane
            // Sadece rakam girişi için KeyPress olayı
            txtTelefon.KeyPress += (s, e) => {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true; // Rakam değilse engelle
                }
            };

            // Butonlar
            btnKaydet = new Button { Text = "Kaydet", Size = new Size(180, 45), Location = new Point(780, startY + 460), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKaydet.Click += (s, e) => BilgileriGuncelle();

            Button btnKapat = new Button { Text = "Kapat", Size = new Size(180, 45), Location = new Point(580, startY + 460), BackColor = Color.White, ForeColor = clrMor, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKapat.FlatAppearance.BorderColor = clrMor;
            btnKapat.Click += (s, e) => this.Close();

            pnlMerkezKutu.Controls.AddRange(new Control[] { btnKaydet, btnKapat });

            // --- OLAYLAR ---
            cmbUlke.SelectedIndexChanged += (s, e) => {
                cmbSehir.Items.Clear();
                if (ulkeSehirData.ContainsKey(cmbUlke.Text))
                {
                    // İller veya şehirleri sıralı ekle
                    cmbSehir.Items.AddRange(ulkeSehirData[cmbUlke.Text].OrderBy(sehir => sehir).ToArray());
                    if (cmbSehir.Items.Count > 0) cmbSehir.SelectedIndex = 0;
                }

                // Kimlik etiketini güncelle
                if (cmbUlke.Text == "Türkiye") { lblKimlikBaslik.Text = "T.C. Kimlik No"; txtKimlik.MaxLength = 11; }
                else { lblKimlikBaslik.Text = "YKN / Pasaport No"; txtKimlik.MaxLength = 20; }
            };
        }

        private void BilgileriYukle()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = "SELECT * FROM Kullanicilar WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        string tamAd = dr["AdSoyad"].ToString();
                        int boslukIndex = tamAd.IndexOf(' ');
                        if (boslukIndex > 0) { txtAd.Text = tamAd.Substring(0, boslukIndex); txtSoyad.Text = tamAd.Substring(boslukIndex + 1); }
                        else { txtAd.Text = tamAd; }

                        if (dr["Email"] != DBNull.Value) txtEmail.Text = dr["Email"].ToString();
                        if (dr["Telefon"] != DBNull.Value) txtTelefon.Text = dr["Telefon"].ToString();

                        try { if (dr["Ulke"] != DBNull.Value) cmbUlke.Text = dr["Ulke"].ToString(); } catch { }
                        try { if (dr["Sehir"] != DBNull.Value) cmbSehir.Text = dr["Sehir"].ToString(); } catch { }
                        try { if (dr["Cinsiyet"] != DBNull.Value) cmbCinsiyet.SelectedItem = dr["Cinsiyet"].ToString(); } catch { }
                        try { if (dr["DogumTarihi"] != DBNull.Value) dtpDogum.Value = Convert.ToDateTime(dr["DogumTarihi"]); } catch { }

                        // Kimlik No - Güvenli Okuma
                        try
                        {
                            int colIndex = dr.GetOrdinal("KimlikNo");
                            if (!dr.IsDBNull(colIndex)) txtKimlik.Text = dr.GetString(colIndex);
                        }
                        catch { }
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı veritabanında bulunamadı! ID: " + FrmAnaSayfa.AktifKullaniciID);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void BilgileriGuncelle()
        {
            if (FrmAnaSayfa.IsAdmin) return; // Admin ise kaydetme

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = @"UPDATE Kullanicilar SET 
                                    AdSoyad=@ad, Telefon=@tel, Email=@mail, 
                                    Cinsiyet=@cins, Ulke=@ulke, Sehir=@sehir, DogumTarihi=@dt, KimlikNo=@kimlik 
                                    WHERE Id=@id";

                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    string tamIsim = txtAd.Text.Trim() + " " + txtSoyad.Text.Trim();

                    cmd.Parameters.AddWithValue("@ad", tamIsim);
                    cmd.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@mail", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@cins", cmbCinsiyet.Text);
                    cmd.Parameters.AddWithValue("@ulke", cmbUlke.Text);
                    cmd.Parameters.AddWithValue("@sehir", cmbSehir.Text);
                    cmd.Parameters.AddWithValue("@dt", dtpDogum.Value);
                    cmd.Parameters.AddWithValue("@kimlik", txtKimlik.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Bilgiler güncellendi!", "Başarılı");
                    FrmAnaSayfa.AktifKullaniciAd = tamIsim;

                    FrmAnaSayfa anaSayfa = (FrmAnaSayfa)Application.OpenForms["FrmAnaSayfa"];
                    if (anaSayfa != null) anaSayfa.ButonlariGuncelle();

                    this.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show("Kaydetme Hatası: " + ex.Message); }
        }

        private void ResimSec() { OpenFileDialog o = new OpenFileDialog(); if (o.ShowDialog() == DialogResult.OK) pbProfilResmi.Image = Image.FromFile(o.FileName); }

        private int SolMenuButonEkle(Panel p, string m, int y, bool a)
        {
            Button b = new Button { Text = "      " + m, Size = new Size(270, 50), Location = new Point(5, y), FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10, a ? FontStyle.Bold : FontStyle.Regular), ForeColor = a ? clrMor : Color.Gray, BackColor = Color.White };
            b.FlatAppearance.BorderSize = 0;
            p.Controls.Add(b);
            return y + 52;
        }

        private TextBox InputEkle(Panel p, string b, int x, int y, int w) { p.Controls.Add(new Label { Text = b, Location = new Point(x, y), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) }); TextBox t = new TextBox { Location = new Point(x, y + 25), Size = new Size(w, 35), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12) }; p.Controls.Add(t); return t; }
        private ComboBox ComboEkle(Panel p, string b, int x, int y, int w) { p.Controls.Add(new Label { Text = b, Location = new Point(x, y), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) }); ComboBox c = new ComboBox { Location = new Point(x, y + 25), Size = new Size(w, 35), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 12), FlatStyle = FlatStyle.Flat }; p.Controls.Add(c); return c; }
        private TextBox AltInputEkle(Panel p, string b, int x, int y, int w) { Panel s = new Panel { Size = new Size(w, 80), Location = new Point(x, y), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.WhiteSmoke }; s.Controls.Add(new Label { Text = b, Location = new Point(15, 10), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) }); TextBox t = new TextBox { Location = new Point(15, 35), Size = new Size(w - 30, 30), BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 11, FontStyle.Bold), BackColor = Color.WhiteSmoke }; s.Controls.Add(t); p.Controls.Add(s); return t; }
    }
}