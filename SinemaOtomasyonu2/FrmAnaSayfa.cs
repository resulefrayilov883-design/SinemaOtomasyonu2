using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.IO;

namespace SinemaOtomasyonu2
{
    public class FrmAnaSayfa : Form
    {
        // --- KULLANICI YÖNETİMİ ---
        public static int AktifKullaniciID = 0;
        public static string AktifKullaniciAd = "";

        // Admin Kontrol Değişkeni
        public static bool IsAdmin = false;

        // --- RENKLER ---
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrZemin = Color.FromArgb(250, 250, 252);
        Color clrSearchBg = Color.FromArgb(245, 245, 247);
        Color clrGriYazi = Color.FromArgb(100, 100, 100);
        Color clrCizgi = Color.FromArgb(230, 230, 230);

        // --- PANELLER ---
        Panel pnlHeader, pnlKategoriler, pnlFiltreler, pnlBilgiBar;
        FlowLayoutPanel pnlFilmListesi;
        Panel pnlVizyonVitrin;
        Panel pnlTakvimKutusu, pnlAktifCizgi;

        // --- KONTROLLER ---
        public Button btnGiris, btnHesabim;
        public Button btnAdminPanel;
        public Button btnTestUser;
        public ComboBox cmbDil;
        public ContextMenuStrip menuHesap;

        Label lblTabSinema, lblTabTiyatro, lblTabCocuk, lblHomeBtn, lblSonucSayisi, lblTarihSecim;
        ComboBox cmbSehir, cmbMekan, cmbTur, cmbSirala;
        TextBox txtAra;

        // --- MOUSE TAKİBİ ---
        PictureBox aktifPb = null;

        // --- SLIDER İÇİN GEREKLİ DEĞİŞKENLER ---
        Timer tmrSlider;
        List<dynamic> sliderFilmleri = new List<dynamic>();
        int sliderIndex = 0;
        PictureBox pbSliderMain;
        Label lblSliderBaslik;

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
                SliderVerileriniHazirla();
                ArayuzuKur();
                AçılırMenüHazırla();

                ModuDegistir(true);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void SliderVerileriniHazirla()
        {
            sliderFilmleri.Clear();
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    // DEĞİŞİKLİK 1: Sadece Vitrin olarak işaretlenenleri ve Banner bilgisini çekiyoruz
                    string sorgu = "SELECT Ad, ResimYolu, BannerResim FROM Filmler WHERE Vitrin = 'True' ORDER BY Id DESC";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        // Banner bilgisini de listeye ekliyoruz
                        sliderFilmleri.Add(new
                        {
                            Ad = dr["Ad"].ToString(),
                            Resim = dr["ResimYolu"].ToString(),
                            Banner = dr["BannerResim"].ToString() // Banner eklendi
                        });
                    }
                }
            }
            catch { }

            if (sliderFilmleri.Count == 0)
            {
                sliderFilmleri.Add(new { Ad = "Vizyonda Film Yok", Resim = "", Banner = "" });
            }

            tmrSlider = new Timer();
            tmrSlider.Interval = 3000;
            tmrSlider.Tick += (s, e) => {
                sliderIndex++;
                if (sliderIndex >= sliderFilmleri.Count) sliderIndex = 0;
                SliderGuncelle();
            };
        }

        private void SliderGuncelle()
        {
            if (pbSliderMain != null && sliderFilmleri.Count > 0)
            {
                // DEĞİŞİKLİK 2: Banner ve Resim kontrolü
                string normalResim = sliderFilmleri[sliderIndex].Resim;
                string bannerResim = sliderFilmleri[sliderIndex].Banner;
                string ad = sliderFilmleri[sliderIndex].Ad;

                // Eğer banner varsa onu kullan, yoksa normal afişi kullan
                string gosterilecekResim = !string.IsNullOrEmpty(bannerResim) ? bannerResim : normalResim;

                try
                {
                    if (File.Exists(gosterilecekResim))
                        pbSliderMain.Image = Image.FromFile(gosterilecekResim);
                    else if (gosterilecekResim.StartsWith("http"))
                        pbSliderMain.LoadAsync(gosterilecekResim);
                    else
                        pbSliderMain.BackColor = Color.Black;

                    // DEĞİŞİKLİK 3: Resim bozulmasın diye ayar
                    if (!string.IsNullOrEmpty(bannerResim))
                    {
                        // Banner ise yay
                        pbSliderMain.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    else
                    {
                        // Dikey afiş ise orantılı sığdır (Bozulmaz)
                        pbSliderMain.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
                catch { }

                lblSliderBaslik.Text = ad;
                pbSliderMain.Tag = ad;
            }
        }

        private void ModuDegistir(bool vitrinModu)
        {
            if (vitrinModu)
            {
                pnlVizyonVitrin.Visible = true;
                pnlFiltreler.Visible = false;
                pnlFilmListesi.Visible = false;
                pnlBilgiBar.Visible = false;
                lblHomeBtn.Visible = false;

                VizyondakileriGetir();
                if (tmrSlider != null) tmrSlider.Start();
            }
            else
            {
                pnlVizyonVitrin.Visible = false;
                pnlFiltreler.Visible = true;
                pnlFilmListesi.Visible = true;
                pnlBilgiBar.Visible = true;
                lblHomeBtn.Visible = true;

                if (tmrSlider != null) tmrSlider.Stop();
                FilmleriGetir();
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
                else
                {
                    mekanlar.Add(il + " Park AVM Sineması");
                    mekanlar.Add(il + " Kültür Merkezi");
                    mekanlar.Add(il + " Cinemarine");
                }
                sehirVeMekanlar.Add(il, mekanlar);
            }
        }

        private void ArayuzuKur()
        {
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };

            // --- LOGO ---
            Panel pnlLogoContainer = new Panel { Size = new Size(300, 60), Location = new Point(30, 15), BackColor = Color.Transparent };
            PictureBox pbLogoIcon = new PictureBox { Size = new Size(50, 50), Location = new Point(0, 5) };
            pbLogoIcon.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush brush = new LinearGradientBrush(pbLogoIcon.ClientRectangle, Color.FromArgb(142, 45, 226), Color.FromArgb(74, 0, 224), 45F)) { e.Graphics.FillRectangle(brush, 0, 0, 50, 50); }
                using (Pen pen = new Pen(Color.White, 4)) { e.Graphics.DrawArc(pen, 10, 10, 30, 30, 45, 270); }
                using (SolidBrush brush = new SolidBrush(Color.White)) { e.Graphics.FillRectangle(brush, 20, 20, 20, 14); }
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(142, 45, 226))) { e.Graphics.FillRectangle(brush, 22, 22, 2, 2); e.Graphics.FillRectangle(brush, 22, 30, 2, 2); e.Graphics.FillRectangle(brush, 36, 22, 2, 2); e.Graphics.FillRectangle(brush, 36, 30, 2, 2); }
            };
            pnlLogoContainer.Controls.Add(pbLogoIcon);
            Label lblLogoText = new Label { Text = "BİLET MATİK", Font = new Font("Arial", 22, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(60, 12), AutoSize = true };
            pnlLogoContainer.Controls.Add(lblLogoText);
            pnlHeader.Controls.Add(pnlLogoContainer);

            // --- ARAMA ---
            Panel pnlSearch = new Panel { Size = new Size(500, 40), Location = new Point(350, 22), BackColor = clrSearchBg };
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

            // --- 3. DİL SEÇENEKLERİ ---
            cmbDil = new ComboBox { Items = { "TR", "EN", "AZ", "RUS", "AR" }, SelectedIndex = 0, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Size = new Size(60, 30), BackColor = Color.White, Location = new Point(btnGiris.Location.X - 70, 28), Anchor = AnchorStyles.Right };
            cmbDil.SelectedIndexChanged += DilDegistir;

            btnAdminPanel = new Button { Text = "ADMİN PANEL", Size = new Size(120, 30), Location = new Point(cmbDil.Left - 130, 28), Anchor = AnchorStyles.Right, BackColor = Color.Red, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Visible = false };
            btnAdminPanel.Click += (s, e) => { new FrmAdmin().ShowDialog(); ButonlariGuncelle(); FilmleriGetir(); };

            btnTestUser = new Button { Text = "KULLANICI HESABI 🔄", Size = new Size(150, 30), Location = new Point(btnAdminPanel.Left - 160, 28), Anchor = AnchorStyles.Right, BackColor = Color.DodgerBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Visible = false };
            btnTestUser.Click += BtnTestUser_Click;

            Panel pnlSepet = new Panel { Size = new Size(40, 40), Location = new Point(pnlHeader.Width - 80, 22), BackColor = Color.FromArgb(243, 229, 245), Anchor = AnchorStyles.Right };
            pnlSepet.Paint += (s, e) => { GraphicsPath p = new GraphicsPath(); p.AddEllipse(0, 0, 40, 40); pnlSepet.Region = new Region(p); };

            Label lblSepetIkon = new Label { Text = "🛒", Location = new Point(8, 8), AutoSize = true, ForeColor = clrMor, Font = new Font("Segoe UI", 12) };
            pnlSepet.Controls.Add(lblSepetIkon);

            EventHandler sepetAc = (s, e) => {
                if (AktifKullaniciID != 0 || IsAdmin)
                {
                    new FrmSepet().ShowDialog();
                }
                else
                {
                    MessageBox.Show("Sepetinizi görmek için lütfen giriş yapınız.");
                    new FrmGiris().ShowDialog();
                }
            };

            pnlSepet.Click += sepetAc;
            lblSepetIkon.Click += sepetAc;
            pnlSepet.Cursor = Cursors.Hand;
            lblSepetIkon.Cursor = Cursors.Hand;

            pnlHeader.Controls.AddRange(new Control[] { pnlSearch, cmbDil, btnAdminPanel, btnTestUser, btnGiris, btnHesabim, pnlSepet });

            pnlKategoriler = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            pnlKategoriler.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrCizgi), 0, 59, pnlKategoriler.Width, 59);
            int ortaX = (Screen.PrimaryScreen.Bounds.Width / 2) - 250;

            lblHomeBtn = new Label { Text = "🏠 Vizyonda", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = clrMor, Location = new Point(ortaX - 120, 20), AutoSize = true, Cursor = Cursors.Hand, Visible = false };
            lblHomeBtn.Click += (s, e) => {
                seciliKategori = ""; seciliTarih = "";
                cmbSehir.SelectedIndex = 0; cmbMekan.SelectedIndex = 0; cmbMekan.Enabled = false;
                cmbSirala.SelectedIndex = 0;
                lblTabSinema.ForeColor = clrGriYazi; lblTabTiyatro.ForeColor = clrGriYazi; lblTabCocuk.ForeColor = clrGriYazi;
                pnlAktifCizgi.Visible = false;
                ModuDegistir(true);
            };
            pnlKategoriler.Controls.Add(lblHomeBtn);

            lblTabSinema = TabButonEkle("Sinema", "🎬", ortaX);
            lblTabTiyatro = TabButonEkle("Tiyatro", "🎭", ortaX + 150);
            lblTabCocuk = TabButonEkle("Çocuk", "👼", ortaX + 300);
            pnlAktifCizgi = new Panel { Height = 3, BackColor = clrMor, Top = 57, Visible = false };
            pnlKategoriler.Controls.AddRange(new Control[] { lblTabSinema, lblTabTiyatro, lblTabCocuk, pnlAktifCizgi });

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

            // --- 5. SIRALA (Detaylı Filtre Yerine) ---
            cmbSirala = new ComboBox { Text = "Sırala", Location = new Point(this.Width - 200, 25), Size = new Size(150, 30), Anchor = AnchorStyles.Right, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSirala.Items.AddRange(new string[] { "Varsayılan", "A-Z (Alfabetik)", "Z-A (Ters)", "IMDb Puanı (Yüksekten Düşüğe)" });
            cmbSirala.SelectedIndex = 0;
            cmbSirala.SelectedIndexChanged += (s, e) => FilmleriGetir();
            pnlFiltreler.Controls.Add(cmbSirala);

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
            cmbMekan.SelectedIndexChanged += (s, e) => FilmleriGetir();
            cmbTur.SelectedIndexChanged += (s, e) => FilmleriGetir();

            pnlBilgiBar = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = clrZemin, Visible = false };
            lblSonucSayisi = new Label { Text = "Sonuçlar yükleniyor...", Location = new Point(50, 10), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) };
            pnlBilgiBar.Controls.Add(lblSonucSayisi);
            pnlFilmListesi = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = clrZemin, Padding = new Padding(60, 20, 0, 0), Visible = false };

            pnlVizyonVitrin = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };

            pnlTakvimKutusu = new Panel { Size = new Size(320, 320), BackColor = Color.White, Visible = false, BorderStyle = BorderStyle.FixedSingle };

            this.Controls.Add(pnlTakvimKutusu); this.Controls.Add(pnlFilmListesi); this.Controls.Add(pnlVizyonVitrin); this.Controls.Add(pnlBilgiBar); this.Controls.Add(pnlFiltreler); this.Controls.Add(pnlKategoriler); this.Controls.Add(pnlHeader);
            pnlFiltreler.Resize += (s, e) => { pnlTakvimKutusu.Location = new Point(lblTarihSecim.PointToScreen(Point.Empty).X - this.Location.X - 8, pnlHeader.Height + pnlKategoriler.Height + pnlFiltreler.Height); };
        }

        // --- 3. DİL DEĞİŞTİRME MEKANİZMASI ---
        private void DilDegistir(object sender, EventArgs e)
        {
            string secilenDil = cmbDil.SelectedItem.ToString();

            if (secilenDil == "TR")
            {
                lblTabSinema.Text = "🎬 Sinema"; lblTabTiyatro.Text = "🎭 Tiyatro"; lblTabCocuk.Text = "👼 Çocuk";
                btnGiris.Text = "👤  Giriş Yap"; lblHomeBtn.Text = "🏠 Vizyonda"; cmbSirala.Items[0] = "Varsayılan";
            }
            else if (secilenDil == "EN")
            {
                lblTabSinema.Text = "🎬 Cinema"; lblTabTiyatro.Text = "🎭 Theater"; lblTabCocuk.Text = "👼 Kids";
                btnGiris.Text = "👤  Login"; lblHomeBtn.Text = "🏠 In Theaters"; cmbSirala.Items[0] = "Default";
            }
            else if (secilenDil == "AZ")
            {
                lblTabSinema.Text = "🎬 Kino"; lblTabTiyatro.Text = "🎭 Teatr"; lblTabCocuk.Text = "👼 Uşaq";
                btnGiris.Text = "👤  Daxil Ol"; lblHomeBtn.Text = "🏠 Vizyonda"; cmbSirala.Items[0] = "Standart";
            }
            else if (secilenDil == "RUS")
            {
                lblTabSinema.Text = "🎬 Кино"; lblTabTiyatro.Text = "🎭 Театр"; lblTabCocuk.Text = "👼 Дети";
                btnGiris.Text = "👤  Вход"; lblHomeBtn.Text = "🏠 В прокате"; cmbSirala.Items[0] = "По умолчанию";
            }
            else if (secilenDil == "AR")
            {
                lblTabSinema.Text = "🎬 سينما"; lblTabTiyatro.Text = "🎭 مسرح"; lblTabCocuk.Text = "👼 أطفال";
                btnGiris.Text = "👤  دخول"; lblHomeBtn.Text = "🏠 في السينما"; cmbSirala.Items[0] = "إفتراضي";
            }
        }

        private Label TabButonEkle(string ad, string ikon, int x)
        {
            Label l = new Label { Text = ikon + " " + ad, Font = new Font("Segoe UI", 11, FontStyle.Regular), ForeColor = clrGriYazi, Location = new Point(x, 20), AutoSize = true, Cursor = Cursors.Hand };
            l.Click += (s, e) => {
                seciliKategori = ad;
                TabSec(l);
                ModuDegistir(false);
                FilmleriGetir();
            };
            return l;
        }

        private void FilmleriGetir()
        {
            if (pnlVizyonVitrin.Visible) return;

            pnlFilmListesi.Controls.Clear();

            try
            {
                using (SqlConnection b = Veritabani.BaglantiGetir())
                {
                    string topClause = "";
                    if (seciliKategori == "Tiyatro" || seciliKategori == "Çocuk") topClause = "TOP 30 ";

                    string sorgu = $@"SELECT DISTINCT {topClause} F.Id, F.Ad, F.ResimYolu, F.Puan 
                                      FROM Filmler F
                                      LEFT JOIN Seanslar S ON F.Id = S.FilmId 
                                      WHERE 1=1 ";

                    if (!string.IsNullOrEmpty(seciliKategori)) sorgu += " AND F.Kategori = @kat";
                    if (cmbSehir.SelectedIndex > 0) sorgu += " AND S.Sehir = @sehir";
                    if (cmbMekan.SelectedIndex > 0 && cmbMekan.Text != "Mekân") sorgu += " AND S.Mekan LIKE @mekan";
                    if (cmbTur.SelectedIndex > 0 && cmbTur.Text != "Tür") sorgu += " AND F.Tur = @tur";
                    if (!string.IsNullOrEmpty(seciliTarih)) sorgu += " AND S.Tarih = @tarih";
                    if (!string.IsNullOrEmpty(txtAra.Text) && txtAra.Text != varsayilanArama) sorgu += " AND F.Ad LIKE @ara";

                    if (cmbSirala.SelectedIndex == 1) sorgu += " ORDER BY F.Ad ASC";
                    else if (cmbSirala.SelectedIndex == 2) sorgu += " ORDER BY F.Ad DESC";
                    else if (cmbSirala.SelectedIndex == 3) sorgu += " ORDER BY F.Puan DESC";

                    SqlCommand k = new SqlCommand(sorgu, b);
                    if (!string.IsNullOrEmpty(seciliKategori)) k.Parameters.AddWithValue("@kat", seciliKategori);
                    if (cmbSehir.SelectedIndex > 0) k.Parameters.AddWithValue("@sehir", cmbSehir.Text);
                    if (cmbMekan.SelectedIndex > 0 && cmbMekan.Text != "Mekân") k.Parameters.AddWithValue("@mekan", "%" + cmbMekan.Text + "%");
                    if (cmbTur.SelectedIndex > 0 && cmbTur.Text != "Tür") k.Parameters.AddWithValue("@tur", cmbTur.Text);
                    if (!string.IsNullOrEmpty(seciliTarih)) k.Parameters.AddWithValue("@tarih", DateTime.ParseExact(seciliTarih, "dd.MM.yyyy", null).ToString("yyyy-MM-dd"));
                    if (!string.IsNullOrEmpty(txtAra.Text) && txtAra.Text != varsayilanArama) k.Parameters.AddWithValue("@ara", "%" + txtAra.Text + "%");

                    b.Open();
                    SqlDataReader r = k.ExecuteReader();
                    int count = 0;
                    while (r.Read())
                    {
                        count++;
                        Panel pnlFilmKarti = new Panel { Size = new Size(220, 360), Margin = new Padding(20), BackColor = Color.White };
                        PictureBox pb = new PictureBox { Dock = DockStyle.Top, Height = 280, SizeMode = PictureBoxSizeMode.StretchImage, Cursor = Cursors.Hand };

                        string resimYolu = r["ResimYolu"].ToString();
                        string filmAdi = r["Ad"].ToString();

                        try { if (File.Exists(resimYolu)) pb.Image = Image.FromFile(resimYolu); else pb.ImageLocation = resimYolu; }
                        catch { pb.BackColor = Color.LightGray; }

                        string puan = "-";
                        try { if (r["Puan"] != DBNull.Value) puan = r["Puan"].ToString(); } catch { }
                        if (string.IsNullOrWhiteSpace(puan)) puan = "-";
                        pb.Tag = puan;

                        if (IsAdmin)
                        {
                            Button btnResimEkle = new Button { Text = "+", Size = new Size(30, 30), BackColor = Color.Red, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 12, FontStyle.Bold), Cursor = Cursors.Hand, Location = new Point(0, 250) };
                            btnResimEkle.FlatAppearance.BorderSize = 0;
                            btnResimEkle.Click += (s, e) => {
                                OpenFileDialog ofd = new OpenFileDialog(); ofd.Filter = "Resimler|*.jpg;*.png;*.jpeg";
                                if (ofd.ShowDialog() == DialogResult.OK) { try { using (SqlConnection con2 = Veritabani.BaglantiGetir()) { con2.Open(); SqlCommand cmdUpd = new SqlCommand("UPDATE Filmler SET ResimYolu=@yol WHERE Ad=@ad", con2); cmdUpd.Parameters.AddWithValue("@yol", ofd.FileName); cmdUpd.Parameters.AddWithValue("@ad", filmAdi); cmdUpd.ExecuteNonQuery(); MessageBox.Show("Afiş güncellendi!"); FilmleriGetir(); } } catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); } }
                            };
                            pb.Controls.Add(btnResimEkle);
                        }

                        pb.MouseEnter += (s, e) => { aktifPb = (PictureBox)s; pb.Invalidate(); };
                        pb.MouseLeave += (s, e) => { aktifPb = null; pb.Invalidate(); };
                        pb.Paint += (s, e) => { if (aktifPb == pb) { using (SolidBrush firca = new SolidBrush(Color.FromArgb(220, 40, 40, 40))) { e.Graphics.FillRectangle(firca, pb.ClientRectangle); } string baslik = "IMDb"; string skor = pb.Tag.ToString(); Font baslikFont = new Font("Segoe UI", 14, FontStyle.Bold); Font skorFont = new Font("Segoe UI", 24, FontStyle.Bold); SizeF baslikBoyut = e.Graphics.MeasureString(baslik, baslikFont); SizeF skorBoyut = e.Graphics.MeasureString(skor, skorFont); float toplamYukseklik = baslikBoyut.Height + skorBoyut.Height; float baslangicY = (pb.Height - toplamYukseklik) / 2; using (Brush yaziFircasi = new SolidBrush(Color.Gold)) { e.Graphics.DrawString(baslik, baslikFont, yaziFircasi, (pb.Width - baslikBoyut.Width) / 2, baslangicY); e.Graphics.DrawString(skor, skorFont, yaziFircasi, (pb.Width - skorBoyut.Width) / 2, baslangicY + baslikBoyut.Height); } } };
                        pb.Click += (s, e) => new FrmDetay(filmAdi).ShowDialog();

                        Label lblFilmBaslik = new Label { Text = filmAdi, Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Bottom, Height = 40, TextAlign = ContentAlignment.MiddleCenter };
                        pnlFilmKarti.Controls.Add(pb); pnlFilmKarti.Controls.Add(lblFilmBaslik);
                        pnlFilmKarti.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlFilmKarti.ClientRectangle, clrCizgi, ButtonBorderStyle.Solid);
                        pnlFilmListesi.Controls.Add(pnlFilmKarti);
                    }
                    lblSonucSayisi.Text = count + " film listeleniyor";

                    Label lblFooter = new Label { Text = "Tüm Hakları Saklıdır © 2025 Bilet Matik - Resul Efe", AutoSize = false, Width = pnlFilmListesi.Width - 100, Height = 50, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Gray, Font = new Font("Segoe UI", 10), Margin = new Padding(0, 20, 0, 20) };
                    pnlFilmListesi.Controls.Add(lblFooter);
                }
            }
            catch (Exception ex) { lblSonucSayisi.Text = "Veri Hatası: " + ex.Message; }
        }

        private void BtnTestUser_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = "SELECT * FROM Kullanicilar WHERE Email=@email AND Sifre=@sifre";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@email", "resulefe@gmail.com");
                    cmd.Parameters.AddWithValue("@sifre", "1234");

                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        AktifKullaniciID = Convert.ToInt32(dr["Id"]);
                        AktifKullaniciAd = dr["AdSoyad"].ToString();
                        IsAdmin = false;
                        ButonlariGuncelle();
                        ModuDegistir(true);
                        MessageBox.Show($"Hoşgeldin {AktifKullaniciAd}! Kullanıcı moduna geçildi.", "Başarılı");
                    }
                    else
                    {
                        MessageBox.Show("Hedef kullanıcı (resulefe@gmail.com) veritabanında bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        public void AçılırMenüHazırla()
        {
            menuHesap = new ContextMenuStrip();
            menuHesap.BackColor = Color.White;
            menuHesap.Font = new Font("Segoe UI", 10);
            menuHesap.ShowImageMargin = true;

            ToolStripMenuItem itemBilgi = new ToolStripMenuItem("Bilgilerim");
            itemBilgi.Click += (s, e) => { new FrmHesabim().ShowDialog(); ButonlariGuncelle(); };

            ToolStripMenuItem itemBiletlerim = new ToolStripMenuItem("Biletlerim");
            itemBiletlerim.Click += (s, e) => { new FrmHesabim().ShowDialog(); };

            ToolStripMenuItem itemGuvenlik = new ToolStripMenuItem("Güvenlik");
            itemGuvenlik.Click += (s, e) => { new FrmHesabim().ShowDialog(); };

            ToolStripMenuItem itemAyarlar = new ToolStripMenuItem("Ayarlar");
            itemAyarlar.Click += (s, e) => { new FrmHesabim().ShowDialog(); };

            ToolStripMenuItem itemHakkinda = new ToolStripMenuItem("Hakkında");
            itemHakkinda.Click += (s, e) => { new FrmHesabim().ShowDialog(); };

            ToolStripMenuItem itemIletisim = new ToolStripMenuItem("Bize Ulaşın");
            itemIletisim.Click += (s, e) => { new FrmHesabim().ShowDialog(); };

            ToolStripMenuItem itemCikis = new ToolStripMenuItem("Çıkış Yap");
            itemCikis.ForeColor = Color.Red;
            itemCikis.Click += (s, e) => { CikisYapildi(); };

            menuHesap.Items.AddRange(new ToolStripItem[] { itemBilgi, itemBiletlerim, itemGuvenlik, new ToolStripSeparator(), itemAyarlar, itemHakkinda, itemIletisim, new ToolStripSeparator(), itemCikis });
        }

        public void ButonlariGuncelle()
        {
            btnAdminPanel.Visible = IsAdmin;
            btnTestUser.Visible = IsAdmin;

            if (AktifKullaniciID != 0 || IsAdmin)
            {
                btnGiris.Visible = false;
                btnHesabim.Visible = true;
                string basHarf = AktifKullaniciAd.Length > 0 ? AktifKullaniciAd.Substring(0, 1).ToLower() : "n";
                btnHesabim.Text = basHarf + basHarf + "  Hesabım  ▼";
            }
            else
            {
                btnGiris.Visible = true;
                btnHesabim.Visible = false;
            }
        }

        public void CikisYapildi()
        {
            AktifKullaniciID = 0;
            AktifKullaniciAd = "";
            IsAdmin = false;
            ButonlariGuncelle();
            FilmleriGetir();
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius) { int diameter = radius * 2; Size size = new Size(diameter, diameter); Rectangle arc = new Rectangle(bounds.Location, size); GraphicsPath path = new GraphicsPath(); if (radius == 0) { path.AddRectangle(bounds); return path; } path.AddArc(arc, 180, 90); arc.X = bounds.Right - diameter; path.AddArc(arc, 270, 90); arc.Y = bounds.Bottom - diameter; path.AddArc(arc, 0, 90); arc.X = bounds.Left; path.AddArc(arc, 90, 90); path.CloseFigure(); return path; }
        private void SeparatorEkle(int x, Panel parent) { Panel p = new Panel { Width = 1, Height = 30, BackColor = Color.LightGray, Location = new Point(x, 20) }; parent.Controls.Add(p); }
        private void TabSec(Label l) { lblTabSinema.ForeColor = lblTabTiyatro.ForeColor = lblTabCocuk.ForeColor = clrGriYazi; l.ForeColor = clrMor; pnlAktifCizgi.Visible = true; pnlAktifCizgi.Width = l.Width; pnlAktifCizgi.Left = l.Left; }
        private ComboBox FiltreOgesiEkle(string baslik, int x) { ComboBox cmb = new ComboBox { Text = baslik, Location = new Point(x, 25), Size = new Size(150, 30), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), DropDownStyle = ComboBoxStyle.DropDownList }; cmb.Items.Add(baslik); cmb.SelectedIndex = 0; pnlFiltreler.Controls.Add(cmb); return cmb; }

        private void TakvimIzgarasiniOlustur(DateTime ay)
        {
            pnlTakvimKutusu.Controls.Clear(); Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = clrMor }; Button btnPrev = new Button { Text = "<", Dock = DockStyle.Left, Width = 40, FlatStyle = FlatStyle.Flat, ForeColor = Color.White }; btnPrev.Click += (s, e) => { gosterilenAy = gosterilenAy.AddMonths(-1); TakvimIzgarasiniOlustur(gosterilenAy); }; Button btnNext = new Button { Text = ">", Dock = DockStyle.Right, Width = 40, FlatStyle = FlatStyle.Flat, ForeColor = Color.White }; btnNext.Click += (s, e) => { gosterilenAy = gosterilenAy.AddMonths(1); TakvimIzgarasiniOlustur(gosterilenAy); }; Label lblAy = new Label { Text = ay.ToString("MMMM yyyy"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) }; pnlTop.Controls.AddRange(new Control[] { lblAy, btnPrev, btnNext }); pnlTakvimKutusu.Controls.Add(pnlTop); FlowLayoutPanel grid = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) }; int gunSayisi = DateTime.DaysInMonth(ay.Year, ay.Month); int bosluk = ((int)new DateTime(ay.Year, ay.Month, 1).DayOfWeek == 0) ? 6 : (int)new DateTime(ay.Year, ay.Month, 1).DayOfWeek - 1; for (int i = 0; i < bosluk; i++) grid.Controls.Add(new Label { Width = 38, Height = 30 });
            for (int i = 1; i <= gunSayisi; i++)
            {
                Button btn = new Button { Text = i.ToString(), Width = 38, Height = 30, FlatStyle = FlatStyle.Flat, BackColor = Color.White }; DateTime d = new DateTime(ay.Year, ay.Month, i); if (d < DateTime.Today) { btn.Enabled = false; btn.BackColor = Color.WhiteSmoke; }
                btn.Click += (s, e) => {
                    if (seciliTarih == d.ToString("dd.MM.yyyy"))
                    {
                        seciliTarih = "";
                        lblTarihSecim.Text = "Tarih ▼";
                    }
                    else
                    {
                        seciliTarih = d.ToString("dd.MM.yyyy");
                        lblTarihSecim.Text = seciliTarih;
                    }
                    pnlTakvimKutusu.Visible = false; FilmleriGetir();
                };
                grid.Controls.Add(btn);
            }
            pnlTakvimKutusu.Controls.Add(grid);
        }

        private void VizyondakileriGetir()
        {
            pnlVizyonVitrin.Controls.Clear();

            Label lblBaslik = new Label { Text = "VİZYONDAKİLER & ÖNE ÇIKANLAR", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = clrMor, AutoSize = true, Location = new Point(40, 20) };
            pnlVizyonVitrin.Controls.Add(lblBaslik);

            int margin = 40;
            int sliderWidth = Screen.PrimaryScreen.Bounds.Width - (margin * 2) - 20;
            int sliderHeight = 650;

            Panel pnlSliderKutu = new Panel { Size = new Size(sliderWidth, sliderHeight), Location = new Point(margin, 80), BackColor = Color.Black };
            pbSliderMain = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.StretchImage, Cursor = Cursors.Hand };
            pbSliderMain.Click += (s, e) => { if (pbSliderMain.Tag != null) new FrmDetay(pbSliderMain.Tag.ToString()).ShowDialog(); };

            if (IsAdmin)
            {
                Button btnSliderEkle = new Button { Text = "+", Size = new Size(50, 50), BackColor = Color.Red, ForeColor = Color.White, Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(0, 0) };
                btnSliderEkle.Click += (s, e) => { MessageBox.Show("Slider resmi değiştirme alanı."); };
                pnlSliderKutu.Controls.Add(btnSliderEkle);
                btnSliderEkle.BringToFront();
            }

            lblSliderBaslik = new Label { Text = "", Dock = DockStyle.Bottom, Height = 80, BackColor = Color.FromArgb(150, 0, 0, 0), ForeColor = Color.White, Font = new Font("Segoe UI", 24, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            pbSliderMain.Controls.Add(lblSliderBaslik);
            pnlSliderKutu.Controls.Add(pbSliderMain);
            pnlVizyonVitrin.Controls.Add(pnlSliderKutu);

            SliderGuncelle();

            int startY = sliderHeight + 120;
            int startX = margin;
            int gap = 40;
            int kartW = (sliderWidth - (2 * gap)) / 3;
            int kartH = 550;

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sql = "SELECT TOP 30 Ad, ResimYolu FROM Filmler ORDER BY NEWID()";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    SqlDataReader dr = cmd.ExecuteReader();

                    int i = 0;
                    while (dr.Read())
                    {
                        int col = i % 3;
                        int row = i / 3;

                        string filmAdi = dr["Ad"].ToString();
                        string resimYolu = dr["ResimYolu"].ToString();

                        Panel pnlKart = new Panel { Size = new Size(kartW, kartH), Location = new Point(startX + (col * (kartW + gap)), startY + (row * (kartH + gap))), BackColor = Color.WhiteSmoke };

                        PictureBox pb = new PictureBox { Dock = DockStyle.Top, Height = 450, SizeMode = PictureBoxSizeMode.StretchImage, Cursor = Cursors.Hand };

                        try { if (File.Exists(resimYolu)) pb.Image = Image.FromFile(resimYolu); else pb.ImageLocation = resimYolu; }
                        catch { pb.BackColor = Color.LightGray; }

                        pb.Click += (s, e) => new FrmDetay(filmAdi).ShowDialog();

                        Label lblAd = new Label { Text = filmAdi, Dock = DockStyle.Bottom, Height = 50, Font = new Font("Segoe UI", 12, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
                        Button btnBilet = new Button { Text = "Bilet Al", Dock = DockStyle.Bottom, Height = 50, BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                        btnBilet.Click += (s, e) => new FrmDetay(filmAdi).ShowDialog();

                        pnlKart.Controls.Add(pb);
                        pnlKart.Controls.Add(lblAd);
                        pnlKart.Controls.Add(btnBilet);

                        pnlVizyonVitrin.Controls.Add(pnlKart);
                        i++;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Vitrin Yükleme Hatası: " + ex.Message); }
        }
    }
}