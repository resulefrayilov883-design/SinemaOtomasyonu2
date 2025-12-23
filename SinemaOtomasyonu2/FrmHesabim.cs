using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;

namespace SinemaOtomasyonu2
{
    public partial class FrmHesabim : Form
    {
        // Renkler
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrZemin = Color.FromArgb(245, 245, 247);
        Color clrCizgi = Color.FromArgb(230, 230, 230);
        Color clrAktifMenu = Color.FromArgb(240, 230, 255);

        // UI Kontrolleri
        Panel pnlSolMenu;
        Panel pnlSagIcerik;
        Button aktifButon = null;

        // Bilgilerim Sayfası Kontrolleri
        TextBox txtAd, txtSoyad, txtEmail, txtTelefon, txtKimlik;
        Label lblKimlikBaslik;
        ComboBox cmbUlke, cmbSehir, cmbCinsiyet;
        DateTimePicker dtpDogum;
        Button btnKaydet;

        // Aktif panel referansı
        Panel aktifIcerikPaneli = null;

        // Ayarlar İçin Kontroller (Karanlık Mod ve Dil)
        CheckBox chkKaranlik;
        ComboBox cmbDilAyari;

        // Veri Seti
        Dictionary<string, List<string>> ulkeSehirData = new Dictionary<string, List<string>>()
        {
            { "Türkiye", new List<string> { "Adana", "Ankara", "Antalya", "Bursa", "İstanbul", "İzmir", "Konya", "Samsun", "Trabzon", "Diyarbakır", "Gaziantep", "Şanlıurfa" } }, // Kısaltıldı, seninkiler duruyor
            { "Almanya", new List<string> { "Berlin", "Münih", "Hamburg", "Frankfurt", "Köln" } },
            { "Amerika Birleşik Devletleri", new List<string> { "New York", "Los Angeles", "Chicago", "Houston", "Miami" } },
            { "Azerbaycan", new List<string> { "Bakü", "Gence", "Sumgayıt", "Nahçıvan" } },
            { "İngiltere", new List<string> { "Londra", "Manchester", "Liverpool", "Birmingham" } },
            { "Fransa", new List<string> { "Paris", "Lyon", "Marsilya", "Nice" } },
            { "Rusya", new List<string> { "Moskova", "Saint Petersburg", "Kazan" } },
            { "İtalya", new List<string> { "Roma", "Milano", "Venedik", "Napoli" } },
            { "İspanya", new List<string> { "Madrid", "Barselona", "Valensiya" } },
            { "Japonya", new List<string> { "Tokyo", "Osaka", "Kyoto" } }
        };

        public FrmHesabim(string acilacakSayfa = "Bilgilerim")
        {
            InitializeComponentFix();
            ArayuzuOlustur();

            // Açılışta Tema Rengini Kontrol Et ve Uygula
            TemaAyarlari.FormuBoyama(this);

            if (acilacakSayfa == "Biletlerim") Sayfa_Biletlerim();
            else if (acilacakSayfa == "Guvenlik") Sayfa_Guvenlik();
            else if (acilacakSayfa == "Ayarlar") Sayfa_Ayarlar();
            else if (acilacakSayfa == "Hakkinda") Sayfa_Hakkinda();
            else if (acilacakSayfa == "Iletisim") Sayfa_Iletisim();
            else Sayfa_Bilgilerim();
        }

        private void InitializeComponentFix() { this.DoubleBuffered = true; }

        private void ArayuzuOlustur()
        {
            this.Text = "Hesabım - Bilet Matik";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = clrZemin;

            // --- 1. SOL MENÜ PANELİ ---
            pnlSolMenu = new Panel { Dock = DockStyle.Left, Width = 280, BackColor = Color.White };
            pnlSolMenu.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrCizgi), 279, 0, 279, pnlSolMenu.Height);
            this.Controls.Add(pnlSolMenu);

            // --- X BUTONU ---
            Button btnKapat = new Button
            {
                Text = "X",
                Size = new Size(50, 50),
                Location = new Point(Screen.PrimaryScreen.Bounds.Width - 60, 10),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();
            this.Controls.Add(btnKapat); btnKapat.BringToFront();

            // Profil Başlığı
            Label lblUser = new Label { Text = "👤 " + FrmAnaSayfa.AktifKullaniciAd, AutoSize = false, Size = new Size(280, 60), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = clrMor, Top = 50 };
            pnlSolMenu.Controls.Add(lblUser);

            // Menü Butonları
            int y = 140;
            y = MenuButonEkle("Bilgilerim", "👤", y, Sayfa_Bilgilerim);
            y = MenuButonEkle("Biletlerim", "🎫", y, Sayfa_Biletlerim);
            y = MenuButonEkle("Güvenlik", "🛡️", y, Sayfa_Guvenlik);
            y = MenuButonEkle("Ayarlar", "⚙️", y, Sayfa_Ayarlar);
            y = MenuButonEkle("Hakkında", "ℹ️", y, Sayfa_Hakkinda);
            y = MenuButonEkle("Bize Ulaşın", "📱", y, Sayfa_Iletisim);

            // Çıkış Butonu
            Button btnCikis = new Button { Text = "🚪  Çıkış Yap", Size = new Size(240, 45), Location = new Point(20, Screen.PrimaryScreen.Bounds.Height - 100), FlatStyle = FlatStyle.Flat, ForeColor = Color.Red, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnCikis.FlatAppearance.BorderSize = 0; btnCikis.Padding = new Padding(40, 0, 0, 0);
            btnCikis.Click += (s, e) => { FrmAnaSayfa.AktifKullaniciID = 0; FrmAnaSayfa.IsAdmin = false; FrmAnaSayfa ana = (FrmAnaSayfa)Application.OpenForms["FrmAnaSayfa"]; if (ana != null) { ana.ButonlariGuncelle(); ana.CikisYapildi(); } this.Close(); };
            pnlSolMenu.Controls.Add(btnCikis);

            // --- 2. SAĞ İÇERİK PANELİ ---
            pnlSagIcerik = new Panel { Dock = DockStyle.Fill, BackColor = clrZemin, Padding = new Padding(20) };
            this.Controls.Add(pnlSagIcerik);
        }

        private int MenuButonEkle(string baslik, string ikon, int y, Action tiklamaOlayi)
        {
            Button btn = new Button { Text = "      " + ikon + "    " + baslik, Size = new Size(260, 50), Location = new Point(10, y), FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10, FontStyle.Regular), ForeColor = Color.DimGray, BackColor = Color.White, Cursor = Cursors.Hand, Padding = new Padding(45, 0, 0, 0), Tag = baslik };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => {
                if (aktifButon != null) { aktifButon.BackColor = Color.White; aktifButon.ForeColor = Color.DimGray; aktifButon.Font = new Font("Segoe UI", 10, FontStyle.Regular); }
                aktifButon = btn; aktifButon.BackColor = clrAktifMenu; aktifButon.ForeColor = clrMor; aktifButon.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                pnlSagIcerik.Controls.Clear(); tiklamaOlayi.Invoke();

                // İçerik paneli değişince temanın o panele de uygulandığından emin ol
                TemaAyarlari.TemayiUygula();
            };
            pnlSolMenu.Controls.Add(btn);
            return y + 55;
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); if (pnlSagIcerik != null && aktifIcerikPaneli != null) { aktifIcerikPaneli.Location = new Point((pnlSagIcerik.Width - aktifIcerikPaneli.Width) / 2, 80); } }

        // ====================================================================================
        // --- 1. SAYFA: BİLGİLERİM ---
        // ====================================================================================
        private void Sayfa_Bilgilerim()
        {
            BaslikEkle("Kişisel Bilgilerim");
            Panel pnlKutu = new Panel { Size = new Size(1000, 600), BackColor = Color.White };
            pnlKutu.Location = new Point((pnlSagIcerik.Width - pnlKutu.Width) / 2, 80);
            pnlSagIcerik.Controls.Add(pnlKutu); aktifIcerikPaneli = pnlKutu;

            int startY = 60;
            txtAd = InputEkle(pnlKutu, "Ad*", 40, startY, 440);
            txtSoyad = InputEkle(pnlKutu, "Soyad*", 520, startY, 440);

            cmbUlke = ComboEkle(pnlKutu, "Ülke", 40, startY + 80, 440);
            cmbUlke.Items.AddRange(ulkeSehirData.Keys.ToArray());
            cmbUlke.SelectedIndexChanged += (s, e) => {
                cmbSehir.Items.Clear();
                if (ulkeSehirData.ContainsKey(cmbUlke.Text)) cmbSehir.Items.AddRange(ulkeSehirData[cmbUlke.Text].ToArray());
                if (cmbUlke.Text == "Türkiye") lblKimlikBaslik.Text = "T.C. Kimlik No"; else lblKimlikBaslik.Text = "Pasaport No / YKN";
            };

            cmbSehir = ComboEkle(pnlKutu, "Şehir", 520, startY + 80, 440);

            lblKimlikBaslik = new Label { Text = "T.C. Kimlik No", Location = new Point(40, startY + 160), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) };
            pnlKutu.Controls.Add(lblKimlikBaslik);
            txtKimlik = new TextBox { Location = new Point(40, startY + 185), Size = new Size(440, 35), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12), MaxLength = 20 };
            pnlKutu.Controls.Add(txtKimlik);

            cmbCinsiyet = ComboEkle(pnlKutu, "Cinsiyet", 520, startY + 160, 440);
            cmbCinsiyet.Items.AddRange(new string[] { "Erkek", "Kadın", "Belirtmek İstemiyorum" });

            pnlKutu.Controls.Add(new Label { Text = "Doğum Tarihi", Location = new Point(40, startY + 240), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) });
            dtpDogum = new DateTimePicker { Location = new Point(40, startY + 265), Size = new Size(440, 35), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 11) };
            pnlKutu.Controls.Add(dtpDogum);

            txtEmail = AltInputEkle(pnlKutu, "📧 E-Posta", 40, startY + 320, 440);
            txtTelefon = AltInputEkle(pnlKutu, "📞 Telefon", 520, startY + 320, 440);

            btnKaydet = new Button { Text = "Değişiklikleri Kaydet", Size = new Size(200, 45), Location = new Point(400, startY + 420), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKaydet.Click += (s, e) => BilgileriGuncelle();
            pnlKutu.Controls.Add(btnKaydet);

            BilgileriYukle();
        }

        // ====================================================================================
        // --- 2. SAYFA: BİLETLERİM ---
        // ====================================================================================
        private void Sayfa_Biletlerim()
        {
            BaslikEkle("Satın Aldığım Biletler");
            FrmBiletlerim frm = new FrmBiletlerim(); frm.TopLevel = false; frm.FormBorderStyle = FormBorderStyle.None; frm.Dock = DockStyle.Fill;
            Panel pnlTasiyici = new Panel { Size = new Size(pnlSagIcerik.Width - 100, pnlSagIcerik.Height - 100) };
            pnlTasiyici.Location = new Point((pnlSagIcerik.Width - pnlTasiyici.Width) / 2, 80);
            pnlTasiyici.Controls.Add(frm); pnlSagIcerik.Controls.Add(pnlTasiyici); aktifIcerikPaneli = pnlTasiyici;
            frm.Show();
        }

        // ====================================================================================
        // --- 3. SAYFA: GÜVENLİK ---
        // ====================================================================================
        private void Sayfa_Guvenlik()
        {
            BaslikEkle("Güvenlik ve Şifre");
            Panel pnlKutu = new Panel { Size = new Size(600, 450), BackColor = Color.White };
            pnlKutu.Location = new Point((pnlSagIcerik.Width - pnlKutu.Width) / 2, 100);
            pnlKutu.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlKutu.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
            pnlSagIcerik.Controls.Add(pnlKutu); aktifIcerikPaneli = pnlKutu;

            pnlKutu.Controls.Add(new Label { Text = "Hesap güvenliğiniz için bilgilerinizi güncelleyin.", Location = new Point(40, 30), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 10) });
            TextBox txtYeniAd = InputEkle(pnlKutu, "Yeni Kullanıcı Adı", 40, 80, 520); txtYeniAd.Text = FrmAnaSayfa.AktifKullaniciAd;
            TextBox txtEskiSifre = InputEkle(pnlKutu, "Mevcut Şifre", 40, 160, 520); txtEskiSifre.UseSystemPasswordChar = true;
            TextBox txtYeniSifre = InputEkle(pnlKutu, "Yeni Şifre", 40, 240, 520); txtYeniSifre.UseSystemPasswordChar = true;

            Button btnGuncelle = new Button { Text = "Güvenlik Bilgilerini Güncelle", Size = new Size(250, 45), Location = new Point(175, 340), BackColor = Color.OrangeRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGuncelle.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtYeniSifre.Text)) { MessageBox.Show("Yeni şifre boş olamaz."); return; }
                try { using (SqlConnection con = Veritabani.BaglantiGetir()) { con.Open(); SqlCommand cmd = new SqlCommand("UPDATE Kullanicilar SET AdSoyad=@ad, Sifre=@sifre WHERE Id=@id", con); cmd.Parameters.AddWithValue("@ad", txtYeniAd.Text); cmd.Parameters.AddWithValue("@sifre", txtYeniSifre.Text); cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID); cmd.ExecuteNonQuery(); MessageBox.Show("Güvenlik bilgileri güncellendi! Lütfen tekrar giriş yapın."); this.Close(); } } catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            };
            pnlKutu.Controls.Add(btnGuncelle);
        }

        // ====================================================================================
        // --- 4. SAYFA: AYARLAR (KARANLIK MOD & DİL) ---
        // ====================================================================================
        private void Sayfa_Ayarlar()
        {
            BaslikEkle("Uygulama Ayarları");
            Panel pnl = new Panel { Size = new Size(600, 500), BackColor = Color.White };
            pnl.Location = new Point((pnlSagIcerik.Width - pnl.Width) / 2, 100);
            pnlSagIcerik.Controls.Add(pnl); aktifIcerikPaneli = pnl;

            int y = 30;
            pnl.Controls.Add(new Label { Text = "Görünüm", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(30, y), AutoSize = true });
            y += 35;

            // --- KARANLIK MOD KONTROLÜ ---
            chkKaranlik = new CheckBox { Text = "Karanlık Mod (Dark Mode)", Location = new Point(30, y), Size = new Size(300, 30), Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            chkKaranlik.Checked = TemaAyarlari.KaranlikMod; // Mevcut durumu yükle

            chkKaranlik.CheckedChanged += (s, e) => {
                TemaAyarlari.KaranlikMod = chkKaranlik.Checked; // Durumu güncelle
                TemaAyarlari.TemayiUygula(); // TÜM AÇIK FORMLARA UYGULA!
            };
            pnl.Controls.Add(chkKaranlik);

            y += 90;
            pnl.Controls.Add(new Label { Text = "Dil / Language", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(30, y), AutoSize = true });
            y += 35;

            // --- DİL KONTROLÜ ---
            cmbDilAyari = new ComboBox { Location = new Point(30, y), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbDilAyari.Items.AddRange(new string[] { "TR - Türkçe", "EN - English", "AZ - Azərbaycanca", "RUS - Русский", "AR - العربية" });
            cmbDilAyari.SelectedIndex = 0;

            cmbDilAyari.SelectedIndexChanged += (s, e) => {
                string[] tr = { "Bilgilerim", "Biletlerim", "Güvenlik", "Ayarlar", "Hakkında", "Bize Ulaşın" };
                string[] en = { "My Info", "My Tickets", "Security", "Settings", "About", "Contact Us" };
                string[] az = { "Məlumatlarım", "Biletlərim", "Təhlükəsizlik", "Tənzimləmələr", "Haqqında", "Bizimlə Əlaqə" };
                string[] rus = { "Инфо", "Билеты", "Безопасность", "Настройки", "О нас", "Контакты" };
                string[] ar = { "معلوماتي", "تذاكري", "أمان", "إعدادات", "حول", "اتصل بنا" };

                string[] seciliDil = tr;
                if (cmbDilAyari.SelectedIndex == 1) seciliDil = en;
                else if (cmbDilAyari.SelectedIndex == 2) seciliDil = az;
                else if (cmbDilAyari.SelectedIndex == 3) seciliDil = rus;
                else if (cmbDilAyari.SelectedIndex == 4) seciliDil = ar;

                int i = 0;
                foreach (Control c in pnlSolMenu.Controls)
                {
                    if (c is Button && c.Text.Contains("      "))
                    {
                        string eskiText = c.Text;
                        string ikon = eskiText.Substring(0, eskiText.LastIndexOf("    "));
                        if (i < seciliDil.Length) c.Text = ikon + "    " + seciliDil[i];
                        i++;
                    }
                }
            };
            pnl.Controls.Add(cmbDilAyari);
        }

        // ====================================================================================
        // --- 5. SAYFA: İLETİŞİM & HAKKINDA ---
        // ====================================================================================
        private void Sayfa_Iletisim()
        {
            BaslikEkle("Bize Ulaşın");
            Panel pnl = new Panel { Size = new Size(800, 400), BackColor = Color.White };
            pnl.Location = new Point((pnlSagIcerik.Width - pnl.Width) / 2, 100);
            pnlSagIcerik.Controls.Add(pnl); aktifIcerikPaneli = pnl;

            Label lbl = new Label { Text = "Sorularınız, önerileriniz veya destek için aşağıdaki kanallardan bize ulaşabilirsiniz.", Location = new Point(30, 30), AutoSize = true, Font = new Font("Segoe UI", 11) };
            pnl.Controls.Add(lbl);

            int btnY = 100;
            ButonLinkOlustur(pnl, "📸  Instagram'da Takip Et", Color.Purple, "https://www.instagram.com/", 30, btnY);
            ButonLinkOlustur(pnl, "🐦  X (Twitter)'da Takip Et", Color.Black, "https://twitter.com/", 300, btnY);
            ButonLinkOlustur(pnl, "✉️  E-Posta Gönder", Color.Orange, "mailto:resulefe@gmail.com", 570, btnY);

            Label lblNot = new Label { Text = "E-Posta Adresi: resulefe@gmail.com\nTelefon: +90 850 123 45 67\nAdres: Teknoloji Vadisi, No: 1, İstanbul", Location = new Point(30, 200), AutoSize = true, Font = new Font("Segoe UI", 11), ForeColor = Color.DarkSlateGray };
            pnl.Controls.Add(lblNot);
        }

        private void Sayfa_Hakkinda()
        {
            BaslikEkle("Hakkımızda");
            Panel pnl = new Panel { Size = new Size(800, 400), BackColor = Color.White };
            pnl.Location = new Point((pnlSagIcerik.Width - pnl.Width) / 2, 100);
            pnlSagIcerik.Controls.Add(pnl); aktifIcerikPaneli = pnl;

            string metin = "BİLET MATİK SİNEMA OTOMASYONU v1.0\n\nKuruluş Amacı:\nSinema ve sanat severlerin bilet alma süreçlerini en aza indirgemek.\n\nVizyonumuz:\nTürkiye'nin en kullanıcı dostu biletleme platformu olmak.\n\nGeliştirici:\nResul Efe\n\nTüm Hakları Saklıdır © 2025";
            Label lblYazi = new Label { Text = metin, Location = new Point(40, 40), Size = new Size(700, 300), Font = new Font("Segoe UI", 12), ForeColor = Color.FromArgb(64, 64, 64) };
            pnl.Controls.Add(lblYazi);
        }

        // --- YARDIMCI METOTLAR ---
        private void BaslikEkle(string baslik) { Label lbl = new Label { Text = baslik, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = clrMor, Location = new Point(60, 20), AutoSize = true }; pnlSagIcerik.Controls.Add(lbl); }
        private TextBox InputEkle(Panel p, string baslik, int x, int y, int w) { p.Controls.Add(new Label { Text = baslik, Location = new Point(x, y), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) }); TextBox t = new TextBox { Location = new Point(x, y + 25), Size = new Size(w, 35), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11) }; p.Controls.Add(t); return t; }
        private ComboBox ComboEkle(Panel p, string baslik, int x, int y, int w) { p.Controls.Add(new Label { Text = baslik, Location = new Point(x, y), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) }); ComboBox c = new ComboBox { Location = new Point(x, y + 25), Size = new Size(w, 35), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11), FlatStyle = FlatStyle.Flat }; p.Controls.Add(c); return c; }
        private TextBox AltInputEkle(Panel p, string b, int x, int y, int w) { Panel s = new Panel { Size = new Size(w, 80), Location = new Point(x, y), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.WhiteSmoke }; s.Controls.Add(new Label { Text = b, Location = new Point(15, 10), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) }); TextBox t = new TextBox { Location = new Point(15, 35), Size = new Size(w - 30, 30), BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 11, FontStyle.Bold), BackColor = Color.WhiteSmoke }; s.Controls.Add(t); p.Controls.Add(s); return t; }
        private void ButonLinkOlustur(Panel p, string text, Color renk, string link, int x, int y) { Button btn = new Button { Text = text, Location = new Point(x, y), Size = new Size(250, 60), BackColor = renk, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand }; btn.Click += (s, e) => { try { Process.Start(new ProcessStartInfo { FileName = link, UseShellExecute = true }); } catch { MessageBox.Show("Bağlantı açılamadı."); } }; p.Controls.Add(btn); }

        private void BilgileriYukle()
        {
            if (FrmAnaSayfa.IsAdmin) { txtAd.Text = "Admin"; return; }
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
                        int boslukIndex = tamAd.IndexOf(' ');
                        if (boslukIndex > 0) { txtAd.Text = tamAd.Substring(0, boslukIndex); txtSoyad.Text = tamAd.Substring(boslukIndex + 1); } else { txtAd.Text = tamAd; }
                        txtEmail.Text = dr["Email"].ToString();
                        txtTelefon.Text = dr["Telefon"].ToString();
                        if (dr["KimlikNo"] != DBNull.Value) txtKimlik.Text = dr["KimlikNo"].ToString();
                        if (dr["Ulke"] != DBNull.Value) cmbUlke.Text = dr["Ulke"].ToString();
                        if (dr["Sehir"] != DBNull.Value) cmbSehir.Text = dr["Sehir"].ToString();
                        if (dr["Cinsiyet"] != DBNull.Value) { string cinsiyet = dr["Cinsiyet"].ToString().Trim(); if (cmbCinsiyet.Items.Contains(cinsiyet)) cmbCinsiyet.SelectedItem = cinsiyet; else cmbCinsiyet.Text = cinsiyet; }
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
                    SqlCommand cmd = new SqlCommand("UPDATE Kullanicilar SET AdSoyad=@ad, Telefon=@tel, Email=@mail, Ulke=@ulke, Sehir=@sehir, KimlikNo=@kimlik, Cinsiyet=@cins, DogumTarihi=@dt WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text + " " + txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@tel", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@mail", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@ulke", cmbUlke.Text);
                    cmd.Parameters.AddWithValue("@sehir", cmbSehir.Text);
                    cmd.Parameters.AddWithValue("@kimlik", txtKimlik.Text);
                    cmd.Parameters.AddWithValue("@cins", cmbCinsiyet.Text.Trim());
                    cmd.Parameters.AddWithValue("@dt", dtpDogum.Value);
                    cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Bilgileriniz kaydedildi.");
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }
    }

    // --- ORTAK TEMA YÖNETİCİSİ SINIFI ---
    // Bu sınıf tüm formların rengini değiştirmek için kullanılır.
    public static class TemaAyarlari
    {
        public static bool KaranlikMod = false;

        public static void TemayiUygula()
        {
            foreach (Form frm in Application.OpenForms)
            {
                FormuBoyama(frm);
            }
        }

        public static void FormuBoyama(Form frm)
        {
            Color arkaPlan = KaranlikMod ? Color.FromArgb(30, 30, 30) : Color.FromArgb(245, 245, 247);
            Color yaziRengi = KaranlikMod ? Color.White : Color.Black;
            Color panelRenk = KaranlikMod ? Color.FromArgb(45, 45, 45) : Color.White;
            Color kutuRenk = KaranlikMod ? Color.FromArgb(60, 60, 60) : Color.White;

            frm.BackColor = arkaPlan;
            frm.ForeColor = yaziRengi;

            foreach (Control c in frm.Controls)
            {
                Renklendir(c, yaziRengi, panelRenk, kutuRenk);
            }
        }

        private static void Renklendir(Control c, Color yazi, Color pnl, Color kutu)
        {
            if (c is Label || c is CheckBox) c.ForeColor = yazi;

            // Sol Menü Paneli gibi özel panelleri ayırt etmek gerekebilir
            // Burada basitçe tüm panelleri boyuyoruz, özelleştirilebilir.
            if (c is Panel || c is TabControl || c is TabPage) c.BackColor = pnl;

            if (c is TextBox || c is ComboBox || c is ListBox)
            {
                c.BackColor = kutu;
                c.ForeColor = yazi;
            }

            if (c.HasChildren)
            {
                foreach (Control child in c.Controls)
                {
                    Renklendir(child, yazi, pnl, kutu);
                }
            }
        }
    }
}