using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Daire çizimi için gerekli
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
        Color clrGriIcon = Color.FromArgb(200, 200, 200); // İkon rengi

        TextBox txtAd, txtSoyad, txtEmail, txtTelefon;
        ComboBox cmbUlke, cmbSehir, cmbCinsiyet;
        DateTimePicker dtpDogum;
        Panel pnlMerkezKutu;
        PictureBox pbProfilResmi;
        Button btnResimSec;

        // --- 30 ÜLKE VE TÜRKİYE'NİN TÜM İLLERİ VERİ SETİ ---
        Dictionary<string, List<string>> ulkeSehirData = new Dictionary<string, List<string>>()
        {
            { "Türkiye", new List<string> { "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Amasya", "Ankara", "Antalya", "Artvin", "Aydın", "Balıkesir", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa", "Çanakkale", "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkari", "Hatay", "Isparta", "Mersin", "İstanbul", "İzmir", "Kars", "Kastamonu", "Kayseri", "Kırklareli", "Kırşehir", "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa", "Kahramanmaraş", "Mardin", "Muğla", "Muş", "Nevşehir", "Niğde", "Ordu", "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas", "Tekirdağ", "Tokat", "Trabzon", "Tunceli", "Şanlıurfa", "Uşak", "Van", "Yozgat", "Zonguldak", "Aksaray", "Bayburt", "Karaman", "Kırıkkale", "Batman", "Şırnak", "Bartın", "Ardahan", "Iğdır", "Yalova", "Karabük", "Kilis", "Osmaniye", "Düzce" } },
            { "Almanya", new List<string> { "Berlin", "Münih", "Hamburg", "Frankfurt", "Stuttgart", "Köln", "Düsseldorf", "Dortmund" } },
            { "Amerika Birleşik Devletleri", new List<string> { "New York", "Los Angeles", "Chicago", "Miami", "Washington", "San Francisco", "Boston", "Houston" } },
            { "Azerbaycan", new List<string> { "Bakü", "Gence", "Sumgayıt", "Nahçıvan", "Lankaran", "Şaki", "Mingachevir" } },
            { "Fransa", new List<string> { "Paris", "Lyon", "Marsilya", "Nice", "Bordeaux", "Lille", "Strasbourg" } },
            { "İngiltere", new List<string> { "Londra", "Manchester", "Liverpool", "Birmingham", "Leeds", "Sheffield", "Bristol" } },
            { "İtalya", new List<string> { "Roma", "Milano", "Venedik", "Floransa", "Napoli", "Torino", "Bologna" } },
            { "İspanya", new List<string> { "Madrid", "Barcelona", "Valencia", "Sevilla", "Malaga", "Zaragoza", "Bilbao" } },
            { "Rusya", new List<string> { "Moskova", "St. Petersburg", "Kazan", "Soçi", "Yekaterinburg", "Novosibirsk" } },
            { "Japonya", new List<string> { "Tokyo", "Osaka", "Kyoto", "Yokohama", "Nagoya", "Hiroşima" } },
            { "Hollanda", new List<string> { "Amsterdam", "Rotterdam", "Lahey", "Utrecht", "Eindhoven" } },
            { "Belçika", new List<string> { "Brüksel", "Antwerp", "Gent", "Bruges", "Liege" } },
            { "İsviçre", new List<string> { "Zürih", "Cenevre", "Bern", "Basel", "Lozan" } },
            { "Avusturya", new List<string> { "Viyana", "Salzburg", "Innsbruck", "Graz", "Linz" } },
            { "Yunanistan", new List<string> { "Atina", "Selanik", "Patras", "Rodos", "Girit", "Mikonos" } },
            { "Brezilya", new List<string> { "Rio de Janeiro", "Sao Paulo", "Brasilia", "Salvador", "Fortaleza" } },
            { "Arjantin", new List<string> { "Buenos Aires", "Cordoba", "Rosario", "Mendoza" } },
            { "Kanada", new List<string> { "Toronto", "Vancouver", "Montreal", "Ottawa", "Calgary" } },
            { "Avustralya", new List<string> { "Sidney", "Melbourne", "Brisbane", "Perth", "Adelaide" } },
            { "Güney Kore", new List<string> { "Seul", "Busan", "Incheon", "Daegu" } },
            { "Çin", new List<string> { "Pekin", "Şanghay", "Guangzhou", "Shenzhen", "Chengdu" } },
            { "Hindistan", new List<string> { "Yeni Delhi", "Mumbai", "Bangalore", "Haydarabad" } },
            { "Mısır", new List<string> { "Kahire", "İskenderiye", "Luksor", "Giza" } },
            { "B. Arap Emirlikleri", new List<string> { "Dubai", "Abu Dabi", "Şarika", "Acman" } },
            { "Suudi Arabistan", new List<string> { "Riyad", "Cidde", "Mekke", "Medine", "Dammam" } },
            { "Portekiz", new List<string> { "Lizbon", "Porto", "Faro", "Coimbra" } },
            { "İsveç", new List<string> { "Stokholm", "Goteborg", "Malmö", "Uppsala" } },
            { "Norveç", new List<string> { "Oslo", "Bergen", "Trondheim", "Stavanger" } },
            { "Danimarka", new List<string> { "Kopenhag", "Aarhus", "Odense", "Aalborg" } },
            { "Katar", new List<string> { "Doha", "Al Rayyan", "Al Wakrah", "Al Khor" } }
        };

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

            // --- SOL MENÜ ---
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

            // --- MERKEZİ İÇERİK ---
            Panel pnlIcerikTasiyici = new Panel { Dock = DockStyle.Fill };
            this.Controls.Add(pnlIcerikTasiyici);

            Label lblBaslik = new Label { Text = "Bilgilerim", Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(60, 40), AutoSize = true };
            pnlIcerikTasiyici.Controls.Add(lblBaslik);

            pnlMerkezKutu = new Panel { Size = new Size(1000, 780), BackColor = Color.White }; // Yükseklik biraz daha arttı
            pnlMerkezKutu.Location = new Point((Screen.PrimaryScreen.Bounds.Width - pnlMerkezKutu.Width - 280) / 2 + 50, 110);
            pnlIcerikTasiyici.Controls.Add(pnlMerkezKutu);

            // --- GÜNCELLENEN PROFİL FOTOĞRAFI ALANI ---
            pbProfilResmi = new PictureBox { Size = new Size(130, 130), Location = new Point(435, 30), SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.WhiteSmoke, Cursor = Cursors.Hand };
            pbProfilResmi.Paint += (s, e) => {
                // 1. Daire Kesimi
                GraphicsPath p = new GraphicsPath();
                p.AddEllipse(0, 0, pbProfilResmi.Width, pbProfilResmi.Height);
                pbProfilResmi.Region = new Region(p);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // 2. Eğer resim YOKSA, varsayılan insan ikonunu çiz
                if (pbProfilResmi.Image == null)
                {
                    using (SolidBrush brush = new SolidBrush(clrGriIcon))
                    {
                        e.Graphics.FillEllipse(brush, 40, 25, 50, 50); // Kafa
                        GraphicsPath shoulders = new GraphicsPath(); shoulders.AddArc(15, 80, 100, 80, 180, 180); shoulders.CloseFigure();
                        e.Graphics.FillPath(brush, shoulders); // Omuzlar
                    }
                }
                // 3. Daire Çerçeve
                e.Graphics.DrawEllipse(new Pen(clrCizgi, 3), 1, 1, pbProfilResmi.Width - 3, pbProfilResmi.Height - 3);
            };
            pbProfilResmi.Click += (s, e) => ResimSec();
            pnlMerkezKutu.Controls.Add(pbProfilResmi);

            // --- YENİ: "PROFİL" YAZISI (Resmin Altında) ---
            Label lblProfilAlt = new Label { Text = "Profil", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = clrMor, AutoSize = true, Location = new Point(475, 170) };
            pnlMerkezKutu.Controls.Add(lblProfilAlt);

            // --- + BUTONU ---
            btnResimSec = new Button { Text = "+", Size = new Size(35, 35), Location = new Point(540, 125), FlatStyle = FlatStyle.Flat, BackColor = clrMor, ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand };
            btnResimSec.FlatAppearance.BorderSize = 0;
            btnResimSec.Paint += (s, e) => { GraphicsPath p = new GraphicsPath(); p.AddEllipse(0, 0, btnResimSec.Width, btnResimSec.Height); btnResimSec.Region = new Region(p); };
            btnResimSec.Click += (s, e) => ResimSec();
            pnlMerkezKutu.Controls.Add(btnResimSec);
            btnResimSec.BringToFront();

            Label lblAlt = new Label { Text = "Kişisel Bilgiler", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(40, 210), AutoSize = true };
            pnlMerkezKutu.Controls.Add(lblAlt);

            int startY = 250;
            txtAd = InputEkle(pnlMerkezKutu, "Ad*", 40, startY, 440);
            txtSoyad = InputEkle(pnlMerkezKutu, "Soyad*", 520, startY, 440);

            cmbUlke = ComboEkle(pnlMerkezKutu, "Ülke", 40, startY + 80, 440);
            var siraliUlkeler = ulkeSehirData.Keys.OrderBy(u => u).ToList();
            cmbUlke.Items.AddRange(siraliUlkeler.ToArray());

            cmbSehir = ComboEkle(pnlMerkezKutu, "Şehir", 520, startY + 80, 440);

            cmbUlke.SelectedIndexChanged += (s, e) => {
                cmbSehir.Items.Clear();
                if (ulkeSehirData.ContainsKey(cmbUlke.Text))
                {
                    var siraliSehirler = ulkeSehirData[cmbUlke.Text].OrderBy(sehir => sehir).ToArray();
                    cmbSehir.Items.AddRange(siraliSehirler);
                    if (cmbSehir.Items.Count > 0) cmbSehir.SelectedIndex = 0;
                }
            };

            cmbCinsiyet = ComboEkle(pnlMerkezKutu, "Cinsiyet", 40, startY + 160, 440);
            cmbCinsiyet.Items.AddRange(new string[] { "Erkek", "Kadın", "Belirtmek İstemiyorum" });

            Label lblDogum = new Label { Text = "Doğum Tarihi (gg.aa.yyyy)", Location = new Point(520, startY + 160), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9) };
            dtpDogum = new DateTimePicker { Location = new Point(520, startY + 185), Size = new Size(440, 35), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 11) };
            pnlMerkezKutu.Controls.AddRange(new Control[] { lblDogum, dtpDogum });

            Label lblIletisimBaslik = new Label { Text = "İletişim Bilgileri", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(40, startY + 260), AutoSize = true };
            pnlMerkezKutu.Controls.Add(lblIletisimBaslik);

            txtEmail = AltInputEkle(pnlMerkezKutu, "📧 E-Posta", 40, startY + 300, 440);
            txtTelefon = AltInputEkle(pnlMerkezKutu, "📞 Telefon", 520, startY + 300, 440);

            Button btnKaydet = new Button { Text = "Kaydet", Size = new Size(180, 45), Location = new Point(780, startY + 420), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKaydet.Click += (s, e) => BilgileriGuncelle();

            Button btnKapat = new Button { Text = "Kapat", Size = new Size(180, 45), Location = new Point(580, startY + 420), BackColor = Color.White, ForeColor = clrMor, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKapat.FlatAppearance.BorderColor = clrMor;
            btnKapat.Click += (s, e) => this.Close();

            pnlMerkezKutu.Controls.AddRange(new Control[] { btnKaydet, btnKapat });
        }

        private void ResimSec()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Resim seçilince Image özelliğine atanır, bu da Paint olayındaki varsayılan ikonu gizler.
                pbProfilResmi.Image = Image.FromFile(ofd.FileName);
            }
        }

        // --- SQL İŞLEMLERİ ---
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
                        if (dr["Ulke"] != DBNull.Value) cmbUlke.Text = dr["Ulke"].ToString();
                        if (dr["Sehir"] != DBNull.Value) cmbSehir.Text = dr["Sehir"].ToString();
                        if (dr["Cinsiyet"] != DBNull.Value) cmbCinsiyet.SelectedItem = dr["Cinsiyet"].ToString();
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
                    cmd.Parameters.AddWithValue("@cins", cmbCinsiyet.Text);
                    cmd.Parameters.AddWithValue("@ulke", cmbUlke.Text);
                    cmd.Parameters.AddWithValue("@sehir", cmbSehir.Text);
                    cmd.Parameters.AddWithValue("@dt", dtpDogum.Value);
                    cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Profiliniz başarıyla güncellendi!", "Başarılı");
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // --- YARDIMCI METOTLAR ---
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