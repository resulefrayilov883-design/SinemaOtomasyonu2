using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;

namespace SinemaOtomasyonu2
{
    public class FrmAnaSayfa : Form
    {
        // --- KULLANICI YÖNETİMİ ---
        public static int AktifKullaniciID = 0;
        public static string AktifKullaniciAd = "";

        // --- RENKLER ---
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrZemin = Color.FromArgb(250, 250, 252);
        Color clrSearchBg = Color.FromArgb(245, 245, 247);
        Color clrGriYazi = Color.FromArgb(100, 100, 100);
        Color clrCizgi = Color.FromArgb(230, 230, 230);

        // --- PANELLER ---
        Panel pnlHeader, pnlKategoriler, pnlFiltreler, pnlBilgiBar;
        FlowLayoutPanel pnlFilmListesi, pnlVizyonVitrin;
        Panel pnlTakvimKutusu, pnlAktifCizgi;

        // --- KONTROLLER ---
        public Button btnGiris, btnHesabim;
        public ComboBox cmbDil;
        ContextMenuStrip menuHesap;

        Label lblTabSinema, lblTabTiyatro, lblTabCocuk, lblHomeBtn, lblSonucSayisi, lblTarihSecim;
        ComboBox cmbSehir, cmbMekan, cmbTur;
        TextBox txtAra;

        // --- DEĞİŞKENLER ---
        string seciliKategori = "";
        string seciliTarih = "";
        string varsayilanArama = "Ara";
        DateTime gosterilenAy = DateTime.Today;

        Dictionary<string, List<string>> sehirVeMekanlar = new Dictionary<string, List<string>>();

        public FrmAnaSayfa()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                this.Text = "BİLET MATİK";
                this.WindowState = FormWindowState.Maximized;
                this.BackColor = Color.White;
                this.Font = new Font("Segoe UI", 9f, FontStyle.Regular);

                VerileriHazirla();
                ArayuzuKur();
                AçılırMenüHazırla();

                // --- BAŞLANGIÇ AYARI ---
                ModuDegistir(true); // Vitrin Modu (Filtreler Gizli)
                VizyondakileriGetir();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // --- GÖRÜNÜM MODUNU AYARLAYAN YARDIMCI (DÜZELTİLDİ) ---
        // true = Vitrin Modu (Filtre YOK), false = Liste Modu (Filtre VAR)
        private void ModuDegistir(bool vitrinModu)
        {
            if (vitrinModu)
            {
                // VİZYON MODU: Filtreler kapalı, Vitrin açık
                pnlVizyonVitrin.Visible = true;
                pnlFiltreler.Visible = false; // FİLTRELER GİZLENSİN
                pnlFilmListesi.Visible = false;
                pnlBilgiBar.Visible = false;
                lblHomeBtn.Visible = false;
            }
            else
            {
                // LİSTE MODU: Filtreler açık, Vitrin kapalı
                pnlVizyonVitrin.Visible = false;
                pnlFiltreler.Visible = true;  // FİLTRELER GELSİN
                pnlFilmListesi.Visible = true;
                pnlBilgiBar.Visible = true;
                lblHomeBtn.Visible = true;
            }
        }

        private void VerileriHazirla()
        {
            string[] iller = {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Aksaray", "Amasya", "Ankara", "Antalya", "Ardahan", "Artvin", "Aydın",
                "Balıkesir", "Bartın", "Batman", "Bayburt", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa",
                "Çanakkale", "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Düzce", "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir",
                "Gaziantep", "Giresun", "Gümüşhane", "Hakkari", "Hatay", "Iğdır", "Isparta", "İstanbul", "İzmir",
                "Kahramanmaraş", "Karabük", "Karaman", "Kars", "Kastamonu", "Kayseri", "Kırıkkale", "Kırklareli", "Kırşehir", "Kilis", "Kocaeli", "Konya", "Kütahya",
                "Malatya", "Manisa", "Mardin", "Mersin", "Muğla", "Muş", "Nevşehir", "Niğde", "Ordu", "Osmaniye", "Rize",
                "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas", "Şanlıurfa", "Şırnak", "Tekirdağ", "Tokat", "Trabzon", "Tunceli",
                "Uşak", "Van", "Yalova", "Yozgat", "Zonguldak"
            };

            foreach (string il in iller)
            {
                List<string> mekanlar = new List<string>();
                if (il == "İstanbul") mekanlar.AddRange(new[] { "Zorlu PSM", "Kanyon Cinemaximum", "Vadistanbul Gold Class", "Kadıköy Rexx", "Atlas Sineması" });
                else if (il == "Ankara") mekanlar.AddRange(new[] { "Ankamall IMAX", "Arcadium Sinemaları", "Büyülü Fener Kızılay", "Panora AVM" });
                else if (il == "İzmir") mekanlar.AddRange(new[] { "İzmir Park", "Mavibahçe IMAX", "Karaca Sineması", "Konak Pier" });
                else if (il == "Antalya") mekanlar.AddRange(new[] { "Antalya Migros AVM", "Mall of Antalya", "Deepo Outlet Sinema", "Erasta AVM" });
                else if (il == "Bursa") mekanlar.AddRange(new[] { "Korupark Cinetech", "Zafer Plaza", "Kent Meydanı AVM" });
                else
                {
                    mekanlar.Add(il + " Park AVM Sineması");
                    mekanlar.Add(il + " Kültür Merkezi");
                    mekanlar.Add(il + " Cinemarine");
                    mekanlar.Add(il + " Belediye Tiyatrosu");
                }
                sehirVeMekanlar.Add(il, mekanlar);
            }
        }

        private void ArayuzuKur()
        {
            // HEADER
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            Panel pnlLogoIcon = new Panel { Size = new Size(24, 24), Location = new Point(30, 28), BackColor = clrMor };
            Label lblLogo = new Label { Text = "BİLET MATİK", Font = new Font("Arial", 20, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(60, 24), AutoSize = true };

            Panel pnlSearch = new Panel { Size = new Size(500, 40), Location = new Point(280, 22), BackColor = clrSearchBg };
            pnlSearch.Paint += (s, e) => { GraphicsPath p = RoundedRect(pnlSearch.ClientRectangle, 20); pnlSearch.Region = new Region(p); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; e.Graphics.DrawPath(new Pen(clrCizgi), p); };
            Label lblSearchIcon = new Label { Text = "🔍", Location = new Point(12, 10), AutoSize = true, ForeColor = Color.Gray };
            txtAra = new TextBox { BorderStyle = BorderStyle.None, BackColor = clrSearchBg, Font = new Font("Segoe UI", 11), Text = varsayilanArama, Location = new Point(40, 10), Width = 440, ForeColor = Color.Gray };
            txtAra.Enter += (s, e) => { if (txtAra.Text == varsayilanArama) { txtAra.Text = ""; txtAra.ForeColor = Color.Black; } };
            txtAra.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtAra.Text)) { txtAra.Text = varsayilanArama; txtAra.ForeColor = Color.Gray; } };
            txtAra.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) FilmleriGetir(); };
            pnlSearch.Controls.AddRange(new Control[] { lblSearchIcon, txtAra });

            btnGiris = new Button { Text = "👤  Giriş Yap", Size = new Size(140, 40), Location = new Point(pnlHeader.Width - 250, 22), Anchor = AnchorStyles.Right, FlatStyle = FlatStyle.Flat, ForeColor = clrMor, Font = new Font("Segoe UI", 9, FontStyle.Bold), BackColor = Color.White, Visible = true };
            btnGiris.FlatAppearance.BorderColor = clrMor;
            btnGiris.Paint += (s, e) => { btnGiris.Region = new Region(RoundedRect(btnGiris.ClientRectangle, 10)); };
            btnGiris.Click += (s, e) => { try { new FrmGiris().ShowDialog(); ButonlariGuncelle(); } catch { } };

            btnHesabim = new Button { Size = new Size(160, 40), Location = new Point(pnlHeader.Width - 250, 22), Anchor = AnchorStyles.Right, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(64, 64, 64), Font = new Font("Segoe UI", 10, FontStyle.Regular), BackColor = Color.WhiteSmoke, Visible = false };
            btnHesabim.Paint += (s, e) => { btnHesabim.Region = new Region(RoundedRect(btnHesabim.ClientRectangle, 20)); };
            btnHesabim.Click += (s, e) => { menuHesap.Show(btnHesabim, new Point(0, btnHesabim.Height)); };

            cmbDil = new ComboBox { Items = { "TR", "EN" }, SelectedIndex = 0, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Size = new Size(50, 30), BackColor = Color.White, Location = new Point(btnGiris.Location.X - 60, 28), Anchor = AnchorStyles.Right };
            Panel pnlSepet = new Panel { Size = new Size(40, 40), Location = new Point(pnlHeader.Width - 80, 22), BackColor = Color.FromArgb(243, 229, 245), Anchor = AnchorStyles.Right };
            pnlSepet.Paint += (s, e) => { GraphicsPath p = new GraphicsPath(); p.AddEllipse(0, 0, 40, 40); pnlSepet.Region = new Region(p); };
            pnlSepet.Controls.Add(new Label { Text = "🛒", Location = new Point(8, 8), AutoSize = true, ForeColor = clrMor, Font = new Font("Segoe UI", 12) });
            pnlHeader.Controls.AddRange(new Control[] { pnlLogoIcon, lblLogo, pnlSearch, cmbDil, btnGiris, btnHesabim, pnlSepet });

            // KATEGORİLER
            pnlKategoriler = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            pnlKategoriler.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrCizgi), 0, 59, pnlKategoriler.Width, 59);
            int ortaX = (Screen.PrimaryScreen.Bounds.Width / 2) - 250;

            // VİZYONDA (HOME) BUTONU
            lblHomeBtn = new Label { Text = "🏠 Vizyonda", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = clrMor, Location = new Point(ortaX - 120, 20), AutoSize = true, Cursor = Cursors.Hand, Visible = false };
            lblHomeBtn.Click += (s, e) => {
                // Eve dönünce her şeyi sıfırla
                seciliKategori = ""; seciliTarih = "";
                cmbSehir.SelectedIndex = 0; cmbMekan.SelectedIndex = 0; cmbMekan.Enabled = false;
                lblTabSinema.ForeColor = clrGriYazi; lblTabTiyatro.ForeColor = clrGriYazi; lblTabCocuk.ForeColor = clrGriYazi;
                pnlAktifCizgi.Visible = false;

                // MODU VİTRİNE ÇEVİR (FİLTRELER GİZLENİR)
                ModuDegistir(true);
                VizyondakileriGetir();
            };
            pnlKategoriler.Controls.Add(lblHomeBtn);

            // KATEGORİ BUTONLARI (TIKLAYINCA FİLTRELER GÖRÜNÜR)
            lblTabSinema = TabButonEkle("Sinema", "🎬", ortaX);
            lblTabTiyatro = TabButonEkle("Tiyatro", "🎭", ortaX + 150);
            lblTabCocuk = TabButonEkle("Çocuk", "👼", ortaX + 300);
            pnlAktifCizgi = new Panel { Height = 3, BackColor = clrMor, Top = 57, Visible = false };
            pnlKategoriler.Controls.AddRange(new Control[] { lblTabSinema, lblTabTiyatro, lblTabCocuk, pnlAktifCizgi });

            // FİLTRELER (BAŞLANGIÇTA GİZLİ OLACAK)
            pnlFiltreler = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(252, 252, 252), Visible = false };
            pnlFiltreler.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrCizgi), 0, 69, pnlFiltreler.Width, 69);
            int fX = 100; int gap = 220;

            cmbSehir = FiltreOgesiEkle("Şehir", fX);
            foreach (var sehir in sehirVeMekanlar.Keys) cmbSehir.Items.Add(sehir);
            SeparatorEkle(fX + 180, pnlFiltreler);

            lblTarihSecim = new Label { Text = "Tarih ▼", AutoSize = false, Size = new Size(160, 30), Location = new Point(fX + gap, 25), Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleLeft };
            lblTarihSecim.Click += (s, e) => { pnlTakvimKutusu.Visible = !pnlTakvimKutusu.Visible; if (pnlTakvimKutusu.Visible) { pnlTakvimKutusu.BringToFront(); TakvimIzgarasiniOlustur(gosterilenAy); } };
            pnlFiltreler.Controls.Add(lblTarihSecim); SeparatorEkle(fX + gap + 180, pnlFiltreler);

            cmbMekan = FiltreOgesiEkle("Mekân", fX + gap * 2);
            cmbMekan.Enabled = false;
            SeparatorEkle(fX + gap * 2 + 180, pnlFiltreler);

            cmbTur = FiltreOgesiEkle("Tür", fX + gap * 3);
            cmbTur.Items.AddRange(new string[] { "Aksiyon", "Dram", "Komedi", "Korku", "Animasyon", "Bilim Kurgu" });
            pnlFiltreler.Controls.Add(new Button { Text = "Detaylı Filtrele ⋮", AutoSize = true, Location = new Point(this.Width - 200, 20), Anchor = AnchorStyles.Right, FlatStyle = FlatStyle.Flat });

            // ŞEHİR SEÇİMİ
            cmbSehir.SelectedIndexChanged += (s, e) => {
                cmbMekan.Items.Clear(); cmbMekan.Items.Add("Mekân");
                if (cmbSehir.SelectedIndex > 0 && sehirVeMekanlar.ContainsKey(cmbSehir.Text))
                {
                    cmbMekan.Items.AddRange(sehirVeMekanlar[cmbSehir.Text].ToArray());
                    cmbMekan.Enabled = true;
                    cmbMekan.SelectedIndex = 0;
                    FilmleriGetir();
                }
                else
                {
                    cmbMekan.SelectedIndex = 0; cmbMekan.Enabled = false;
                    FilmleriGetir();
                }
            };

            // DİĞER FİLTRELER
            cmbMekan.SelectedIndexChanged += (s, e) => FilmleriGetir();
            cmbTur.SelectedIndexChanged += (s, e) => FilmleriGetir();

            // LİSTE VE VİTRİN
            pnlBilgiBar = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = clrZemin, Visible = false };
            lblSonucSayisi = new Label { Text = "Sonuçlar yükleniyor...", Location = new Point(50, 10), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) };
            pnlBilgiBar.Controls.Add(lblSonucSayisi);
            pnlFilmListesi = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = clrZemin, Padding = new Padding(60, 20, 0, 0), Visible = false };
            pnlVizyonVitrin = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White, Padding = new Padding(40, 0, 0, 0) };
            pnlTakvimKutusu = new Panel { Size = new Size(320, 320), BackColor = Color.White, Visible = false, BorderStyle = BorderStyle.FixedSingle };

            this.Controls.Add(pnlTakvimKutusu); this.Controls.Add(pnlFilmListesi); this.Controls.Add(pnlVizyonVitrin); this.Controls.Add(pnlBilgiBar); this.Controls.Add(pnlFiltreler); this.Controls.Add(pnlKategoriler); this.Controls.Add(pnlHeader);
            pnlFiltreler.Resize += (s, e) => { pnlTakvimKutusu.Location = new Point(lblTarihSecim.PointToScreen(Point.Empty).X - this.Location.X - 8, pnlHeader.Height + pnlKategoriler.Height + pnlFiltreler.Height); };
        }

        private Label TabButonEkle(string ad, string ikon, int x)
        {
            Label l = new Label { Text = ikon + " " + ad, Font = new Font("Segoe UI", 11, FontStyle.Regular), ForeColor = clrGriYazi, Location = new Point(x, 20), AutoSize = true, Cursor = Cursors.Hand };
            l.Click += (s, e) => {
                seciliKategori = ad; // Kategoriyi belirle
                TabSec(l);           // Tasarımı güncelle
                ModuDegistir(false); // VİTRİN KAPANIR, FİLTRELER AÇILIR
                FilmleriGetir();     // SQL'den bu kategorideki filmleri çek
            };
            return l;
        }

        private void FilmleriGetir()
        {
            if (pnlVizyonVitrin.Visible) return; // Vitrin modundaysak film getirme

            pnlFilmListesi.Controls.Clear();

            try
            {
                using (SqlConnection b = Veritabani.BaglantiGetir())
                {
                    // Dinamik SQL Sorgusu
                    string sorgu = "SELECT * FROM Filmler WHERE 1=1";

                    if (!string.IsNullOrEmpty(seciliKategori)) sorgu += " AND Kategori = @kat";
                    if (cmbSehir.SelectedIndex > 0) sorgu += " AND Sehir = @sehir";
                    if (cmbMekan.SelectedIndex > 0 && cmbMekan.Text != "Mekân") sorgu += " AND Mekan = @mekan";
                    if (cmbTur.SelectedIndex > 0 && cmbTur.Text != "Tür") sorgu += " AND Tur = @tur";
                    if (!string.IsNullOrEmpty(seciliTarih)) sorgu += " AND Tarih = @tarih";

                    SqlCommand k = new SqlCommand(sorgu, b);
                    if (!string.IsNullOrEmpty(seciliKategori)) k.Parameters.AddWithValue("@kat", seciliKategori);
                    if (cmbSehir.SelectedIndex > 0) k.Parameters.AddWithValue("@sehir", cmbSehir.Text);
                    if (cmbMekan.SelectedIndex > 0 && cmbMekan.Text != "Mekân") k.Parameters.AddWithValue("@mekan", cmbMekan.Text);
                    if (cmbTur.SelectedIndex > 0 && cmbTur.Text != "Tür") k.Parameters.AddWithValue("@tur", cmbTur.Text);
                    if (!string.IsNullOrEmpty(seciliTarih)) k.Parameters.AddWithValue("@tarih", DateTime.ParseExact(seciliTarih, "dd.MM.yyyy", null).ToString("yyyy-MM-dd"));

                    b.Open();
                    SqlDataReader r = k.ExecuteReader();
                    int count = 0;
                    while (r.Read())
                    {
                        count++;
                        Panel p = new Panel { Size = new Size(220, 360), Margin = new Padding(20), BackColor = Color.White };
                        PictureBox pb = new PictureBox { Dock = DockStyle.Top, Height = 280, SizeMode = PictureBoxSizeMode.StretchImage, Cursor = Cursors.Hand };
                        try { pb.ImageLocation = r["ResimYolu"].ToString(); } catch { pb.BackColor = Color.LightGray; }
                        string fId = r["Id"].ToString();
                        pb.Click += (s, e) => new FrmDetay(fId).ShowDialog();
                        Label l1 = new Label { Text = r["Ad"].ToString(), Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Bottom, Height = 40, TextAlign = ContentAlignment.MiddleCenter };
                        Label l2 = new Label { Text = r["Sehir"].ToString(), Font = new Font("Segoe UI", 8), Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Gray };
                        p.Controls.Add(pb); p.Controls.Add(l2); p.Controls.Add(l1);
                        p.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle, clrCizgi, ButtonBorderStyle.Solid);
                        pnlFilmListesi.Controls.Add(p);
                    }
                    lblSonucSayisi.Text = count + " sonuç bulundu";
                }
            }
            catch (Exception ex) { lblSonucSayisi.Text = "Veri Hatası: " + ex.Message; }
        }

        // --- DİĞER YARDIMCI METOTLAR (Standart) ---
        private void AçılırMenüHazırla() { menuHesap = new ContextMenuStrip(); menuHesap.BackColor = Color.White; menuHesap.Font = new Font("Segoe UI", 10); menuHesap.ShowImageMargin = true; ToolStripMenuItem itemBilgi = new ToolStripMenuItem("Bilgilerim"); itemBilgi.Click += (s, e) => { new FrmHesabim().ShowDialog(); ButonlariGuncelle(); }; ToolStripMenuItem itemCikis = new ToolStripMenuItem("Çıkış Yap"); itemCikis.ForeColor = Color.Red; itemCikis.Click += (s, e) => { CikisYapildi(); }; menuHesap.Items.AddRange(new ToolStripItem[] { itemBilgi, new ToolStripMenuItem("Biletlerim"), new ToolStripMenuItem("Kredilerim"), new ToolStripSeparator(), new ToolStripMenuItem("Ayarlar"), new ToolStripMenuItem("Bize Ulaşın"), new ToolStripSeparator(), itemCikis }); }
        public void ButonlariGuncelle() { if (AktifKullaniciID != 0) { btnGiris.Visible = false; btnHesabim.Visible = true; string basHarf = AktifKullaniciAd.Length > 0 ? AktifKullaniciAd.Substring(0, 1).ToLower() : "n"; btnHesabim.Text = basHarf + basHarf + "  Hesabım  ▼"; } else { btnGiris.Visible = true; btnHesabim.Visible = false; } }
        public void CikisYapildi() { AktifKullaniciID = 0; AktifKullaniciAd = ""; ButonlariGuncelle(); }
        private void VizyondakileriGetir() { pnlVizyonVitrin.Controls.Clear(); Label lblBaslik = new Label { Text = "VİZYONDAKİLER & ÖNE ÇIKANLAR", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = clrMor, AutoSize = true, Margin = new Padding(20, 5, 0, 5) }; pnlVizyonVitrin.Controls.Add(lblBaslik); pnlVizyonVitrin.SetFlowBreak(lblBaslik, true); var vizyondakiler = new List<dynamic> { new { Ad = "Mufasa", Tur = "Animasyon", Resim = "https://tr.web.img4.acsta.net/pictures/24/04/29/17/20/2766099.jpg" }, new { Ad = "Sonic 3", Tur = "Macera", Resim = "https://tr.web.img4.acsta.net/pictures/24/08/27/10/24/2967676.jpg" } }; foreach (var film in vizyondakiler) { Panel p = new Panel { Size = new Size(500, 800), Margin = new Padding(30), BackColor = Color.White }; PictureBox pb = new PictureBox { Dock = DockStyle.Top, Height = 650, SizeMode = PictureBoxSizeMode.StretchImage, Cursor = Cursors.Hand }; try { pb.LoadAsync(film.Resim); } catch { } p.Controls.Add(pb); pnlVizyonVitrin.Controls.Add(p); } }
        private GraphicsPath RoundedRect(Rectangle bounds, int radius) { int diameter = radius * 2; Size size = new Size(diameter, diameter); Rectangle arc = new Rectangle(bounds.Location, size); GraphicsPath path = new GraphicsPath(); if (radius == 0) { path.AddRectangle(bounds); return path; } path.AddArc(arc, 180, 90); arc.X = bounds.Right - diameter; path.AddArc(arc, 270, 90); arc.Y = bounds.Bottom - diameter; path.AddArc(arc, 0, 90); arc.X = bounds.Left; path.AddArc(arc, 90, 90); path.CloseFigure(); return path; }
        private void SeparatorEkle(int x, Panel parent) { Panel p = new Panel { Width = 1, Height = 30, BackColor = Color.LightGray, Location = new Point(x, 20) }; parent.Controls.Add(p); }
        private void TabSec(Label l) { lblTabSinema.ForeColor = lblTabTiyatro.ForeColor = lblTabCocuk.ForeColor = clrGriYazi; l.ForeColor = clrMor; pnlAktifCizgi.Visible = true; pnlAktifCizgi.Width = l.Width; pnlAktifCizgi.Left = l.Left; }
        private ComboBox FiltreOgesiEkle(string baslik, int x) { ComboBox cmb = new ComboBox { Text = baslik, Location = new Point(x, 25), Size = new Size(150, 30), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), DropDownStyle = ComboBoxStyle.DropDownList }; cmb.Items.Add(baslik); cmb.SelectedIndex = 0; pnlFiltreler.Controls.Add(cmb); return cmb; }
        private void TakvimIzgarasiniOlustur(DateTime ay) { pnlTakvimKutusu.Controls.Clear(); Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = clrMor }; Button btnPrev = new Button { Text = "<", Dock = DockStyle.Left, Width = 40, FlatStyle = FlatStyle.Flat, ForeColor = Color.White }; btnPrev.Click += (s, e) => { gosterilenAy = gosterilenAy.AddMonths(-1); TakvimIzgarasiniOlustur(gosterilenAy); }; Button btnNext = new Button { Text = ">", Dock = DockStyle.Right, Width = 40, FlatStyle = FlatStyle.Flat, ForeColor = Color.White }; btnNext.Click += (s, e) => { gosterilenAy = gosterilenAy.AddMonths(1); TakvimIzgarasiniOlustur(gosterilenAy); }; Label lblAy = new Label { Text = ay.ToString("MMMM yyyy"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) }; pnlTop.Controls.AddRange(new Control[] { lblAy, btnPrev, btnNext }); pnlTakvimKutusu.Controls.Add(pnlTop); FlowLayoutPanel grid = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) }; int gunSayisi = DateTime.DaysInMonth(ay.Year, ay.Month); int bosluk = ((int)new DateTime(ay.Year, ay.Month, 1).DayOfWeek == 0) ? 6 : (int)new DateTime(ay.Year, ay.Month, 1).DayOfWeek - 1; for (int i = 0; i < bosluk; i++) grid.Controls.Add(new Label { Width = 38, Height = 30 }); for (int i = 1; i <= gunSayisi; i++) { Button btn = new Button { Text = i.ToString(), Width = 38, Height = 30, FlatStyle = FlatStyle.Flat, BackColor = Color.White }; DateTime d = new DateTime(ay.Year, ay.Month, i); if (d < DateTime.Today) { btn.Enabled = false; btn.BackColor = Color.WhiteSmoke; } btn.Click += (s, e) => { seciliTarih = d.ToString("dd.MM.yyyy"); lblTarihSecim.Text = seciliTarih; pnlTakvimKutusu.Visible = false; FilmleriGetir(); }; grid.Controls.Add(btn); } pnlTakvimKutusu.Controls.Add(grid); }
    }
}