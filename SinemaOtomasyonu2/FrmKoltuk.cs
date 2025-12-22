using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace SinemaOtomasyonu2
{
    // Misafir bilgilerini tutmak için küçük bir sınıf
    public class YolcuBilgisi
    {
        public string AdSoyad { get; set; }
        public string Cinsiyet { get; set; }
        public string Yas { get; set; }
    }

    public class FrmKoltuk : Form
    {
        public string FilmAdi { get; set; } = "Film Seçimi";

        // --- YENİ EKLENEN DEĞİŞKENLER (Veritabanına detaylı kayıt için) ---
        public string Tarih { get; set; } = "";
        public string Saat { get; set; } = "";
        public string Mekan { get; set; } = "";
        public string Salon { get; set; } = "";
        // ------------------------------------------------------------------

        // Seçilen koltukları ve o koltuğa oturacak kişinin bilgisini tutan sözlük
        private Dictionary<string, YolcuBilgisi> koltukYolculari = new Dictionary<string, YolcuBilgisi>();

        private decimal birimFiyat = 0; // Fiyat veritabanından gelecek
        private string suankiIslemdekiKoltuk = "";
        private string _aktifKullaniciCinsiyet = "";

        // Renkler
        Color clrZemin = Color.FromArgb(20, 20, 25);
        Color clrBos = Color.FromArgb(72, 202, 228);
        Color clrDolu = Color.FromArgb(230, 57, 70);
        Color clrSecili = Color.FromArgb(255, 183, 3);
        Color clrErkek = Color.FromArgb(33, 150, 243);
        Color clrKadin = Color.FromArgb(233, 30, 99);
        Color clrIkili = Color.HotPink;

        // UI
        Label lblFiyat;
        Button btnOdemeYap;
        Panel pnlMisafirBilgi;
        TextBox txtMisafirAd, txtMisafirYas;
        ComboBox cmbMisafirCinsiyet;

        // --- 1. YAPICI METOT (BOŞ) ---
        public FrmKoltuk()
        {
            BaslangicAyarlari();
        }

        // --- 2. YAPICI METOT (FİLM ADI İLE) ---
        public FrmKoltuk(string filmAdi)
        {
            this.FilmAdi = filmAdi;
            BaslangicAyarlari();
            FilmFiyatiniGetir(); // Fiyatı veritabanından çek
        }

        // Ortak Ayarlar
        private void BaslangicAyarlari()
        {
            this.Text = "Sinema Salonu - " + FilmAdi;
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = clrZemin;
            this.StartPosition = FormStartPosition.CenterScreen;

            AktifKullaniciCinsiyetiniOgren();
            ArayuzuKur();
            MisafirPaneliniKur();
            DoluKoltuklariGetir();
        }

        private void FilmFiyatiniGetir()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Fiyat FROM Filmler WHERE Ad=@ad", con);
                    cmd.Parameters.AddWithValue("@ad", this.FilmAdi);
                    object sonuc = cmd.ExecuteScalar();

                    if (sonuc != null && sonuc != DBNull.Value)
                        birimFiyat = Convert.ToDecimal(sonuc);
                    else
                        birimFiyat = 150;
                }
            }
            catch { birimFiyat = 150; }

            GuncelleFiyat();
        }

        private void AktifKullaniciCinsiyetiniOgren()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Cinsiyet FROM Kullanicilar WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID);
                    object sonuc = cmd.ExecuteScalar();
                    if (sonuc != null && sonuc != DBNull.Value) _aktifKullaniciCinsiyet = sonuc.ToString();
                    else _aktifKullaniciCinsiyet = "Belirtilmemiş";
                }
            }
            catch { _aktifKullaniciCinsiyet = "Belirtilmemiş"; }
        }

        private void ArayuzuKur()
        {
            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(30, 30, 35) };
            this.Controls.Add(pnlUst);

            Button btnKapat = new Button { Text = "X", ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(40, 40), Location = new Point(Screen.PrimaryScreen.Bounds.Width - 50, 20), Cursor = Cursors.Hand, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();
            pnlUst.Controls.Add(btnKapat);

            Label lblBaslik = new Label { Text = FilmAdi, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White, Location = new Point(30, 25), AutoSize = true };
            pnlUst.Controls.Add(lblBaslik);

            int legendX = (Screen.PrimaryScreen.Bounds.Width / 2) - 400;
            RenkKutusuEkle(pnlUst, "Dolu", clrDolu, legendX);
            RenkKutusuEkle(pnlUst, "Boş", clrBos, legendX + 100);
            RenkKutusuEkle(pnlUst, "İşlemde", clrSecili, legendX + 200);
            RenkKutusuEkle(pnlUst, "Erkek", clrErkek, legendX + 320);
            RenkKutusuEkle(pnlUst, "Kadın", clrKadin, legendX + 420);

            Panel pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 150, BackColor = clrZemin };
            this.Controls.Add(pnlAlt);

            Label lblPerde = new Label { Text = "P  E  R  D  E", AutoSize = false, Height = 40, Width = 800, BackColor = Color.White, ForeColor = Color.Black, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            lblPerde.Location = new Point((Screen.PrimaryScreen.Bounds.Width - 800) / 2, 20);
            pnlAlt.Controls.Add(lblPerde);

            btnOdemeYap = new Button { Text = "ÖDEME YAP", Size = new Size(250, 60), BackColor = Color.FromArgb(217, 4, 41), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand };
            btnOdemeYap.Location = new Point((Screen.PrimaryScreen.Bounds.Width - btnOdemeYap.Width) / 2, 80);
            btnOdemeYap.Click += BtnOdemeYap_Click;
            pnlAlt.Controls.Add(btnOdemeYap);

            lblFiyat = new Label { Text = "0 TL\n(" + birimFiyat.ToString("C0") + "/adet)", ForeColor = clrSecili, Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true, Location = new Point(btnOdemeYap.Right + 20, 85) };
            pnlAlt.Controls.Add(lblFiyat);

            Panel pnlSalon = new Panel { Dock = DockStyle.Fill, BackColor = clrZemin };
            this.Controls.Add(pnlSalon);
            pnlSalon.BringToFront();

            int startY = 50;
            int koltukSize = 50;
            int gap = 15;
            int screenW = Screen.PrimaryScreen.Bounds.Width;
            int totalWidth = (14 * (koltukSize + gap)) + 100;
            int startX = (screenW - totalWidth) / 2;

            string[] siralar = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L" };

            for (int r = 0; r < siralar.Length; r++)
            {
                int currentX = startX;
                string siraNo = siralar[r];
                for (int c = 1; c <= 2; c++) { KoltukEkle(pnlSalon, siraNo + c, currentX, startY + (r * (koltukSize + gap))); currentX += koltukSize + gap; }
                currentX += 60;
                for (int c = 3; c <= 12; c++) { KoltukEkle(pnlSalon, siraNo + c, currentX, startY + (r * (koltukSize + gap))); currentX += koltukSize + gap; }
                currentX += 60;
                for (int c = 13; c <= 14; c++) { KoltukEkle(pnlSalon, siraNo + c, currentX, startY + (r * (koltukSize + gap))); currentX += koltukSize + gap; }
            }
        }

        private void MisafirPaneliniKur()
        {
            pnlMisafirBilgi = new Panel { Size = new Size(300, 400), BackColor = Color.FromArgb(40, 40, 45), Location = new Point(20, 100), Visible = false };
            pnlMisafirBilgi.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlMisafirBilgi.ClientRectangle, clrSecili, ButtonBorderStyle.Solid);
            this.Controls.Add(pnlMisafirBilgi);
            pnlMisafirBilgi.BringToFront();

            Label lblBaslik = new Label { Text = "Misafir Bilgileri", ForeColor = clrSecili, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            pnlMisafirBilgi.Controls.Add(lblBaslik);

            Label lblNot = new Label { Text = "Lütfen seçtiğiniz koltuk için yolcu bilgilerini giriniz.", ForeColor = Color.White, Font = new Font("Segoe UI", 9), Location = new Point(20, 50), Size = new Size(260, 40) };
            pnlMisafirBilgi.Controls.Add(lblNot);

            pnlMisafirBilgi.Controls.Add(new Label { Text = "Ad Soyad:", ForeColor = Color.LightGray, Location = new Point(20, 100), AutoSize = true });
            txtMisafirAd = new TextBox { Location = new Point(20, 125), Size = new Size(250, 30), Font = new Font("Segoe UI", 10) };
            pnlMisafirBilgi.Controls.Add(txtMisafirAd);

            pnlMisafirBilgi.Controls.Add(new Label { Text = "Cinsiyet:", ForeColor = Color.LightGray, Location = new Point(20, 165), AutoSize = true });
            cmbMisafirCinsiyet = new ComboBox { Location = new Point(20, 190), Size = new Size(250, 30), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMisafirCinsiyet.Items.AddRange(new string[] { "Erkek", "Kadın" });
            pnlMisafirBilgi.Controls.Add(cmbMisafirCinsiyet);

            pnlMisafirBilgi.Controls.Add(new Label { Text = "Yaş:", ForeColor = Color.LightGray, Location = new Point(20, 230), AutoSize = true });
            txtMisafirYas = new TextBox { Location = new Point(20, 255), Size = new Size(250, 30), Font = new Font("Segoe UI", 10) };
            pnlMisafirBilgi.Controls.Add(txtMisafirYas);

            Button btnOnayla = new Button { Text = "ONAYLA VE DEVAM ET", Size = new Size(250, 45), Location = new Point(20, 310), BackColor = clrSecili, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnOnayla.Click += BtnOnayla_Click;
            pnlMisafirBilgi.Controls.Add(btnOnayla);
        }

        private void KoltukEkle(Panel pnl, string ad, int x, int y)
        {
            Button btn = new Button();
            btn.Name = ad;
            btn.Size = new Size(50, 50);
            btn.Location = new Point(x, y);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.BackgroundImage = KoltukResmiCiz(clrBos, ad);
            btn.BackgroundImageLayout = ImageLayout.Zoom;
            btn.Tag = "Bos";
            btn.Cursor = Cursors.Hand;
            btn.Click += Koltuk_Click;
            pnl.Controls.Add(btn);
        }

        private void Koltuk_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string durum = btn.Tag.ToString();

            if (durum == "Dolu") return;

            if (pnlMisafirBilgi.Visible == true && btn.Name != suankiIslemdekiKoltuk)
            {
                MessageBox.Show("Lütfen önce seçtiğiniz koltuğun bilgilerini tamamlayınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (durum == "Bos")
            {
                if (koltukYolculari.Count == 0)
                {
                    Color renk = (_aktifKullaniciCinsiyet == "Kadın") ? clrKadin : clrErkek;
                    btn.BackgroundImage = KoltukResmiCiz(renk, btn.Name);
                    btn.Tag = "Secili";
                    koltukYolculari.Add(btn.Name, new YolcuBilgisi { AdSoyad = FrmAnaSayfa.AktifKullaniciAd, Cinsiyet = _aktifKullaniciCinsiyet, Yas = "-" });
                }
                else
                {
                    suankiIslemdekiKoltuk = btn.Name;
                    btn.BackgroundImage = KoltukResmiCiz(clrSecili, btn.Name);
                    btn.Tag = "Secili";
                    txtMisafirAd.Clear(); txtMisafirYas.Clear(); cmbMisafirCinsiyet.SelectedIndex = -1;
                    pnlMisafirBilgi.Visible = true;
                    txtMisafirAd.Focus();
                }
            }
            else if (durum == "Secili")
            {
                if (koltukYolculari.ContainsKey(btn.Name)) koltukYolculari.Remove(btn.Name);
                btn.BackgroundImage = KoltukResmiCiz(clrBos, btn.Name);
                btn.Tag = "Bos";
                if (btn.Name == suankiIslemdekiKoltuk) { pnlMisafirBilgi.Visible = false; suankiIslemdekiKoltuk = ""; }
            }
            GuncelleFiyat();
        }

        private void BtnOnayla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMisafirAd.Text) || string.IsNullOrWhiteSpace(txtMisafirYas.Text) || cmbMisafirCinsiyet.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen misafir bilgilerini eksiksiz doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Color misafirRenk = (cmbMisafirCinsiyet.Text == "Kadın") ? clrKadin : clrErkek;
            if (!koltukYolculari.ContainsKey(suankiIslemdekiKoltuk))
            {
                koltukYolculari.Add(suankiIslemdekiKoltuk, new YolcuBilgisi { AdSoyad = txtMisafirAd.Text, Cinsiyet = cmbMisafirCinsiyet.Text, Yas = txtMisafirYas.Text });
            }
            Control[] bulunanlar = this.Controls.Find(suankiIslemdekiKoltuk, true);
            if (bulunanlar.Length > 0 && bulunanlar[0] is Button)
            {
                Button btnKoltuk = (Button)bulunanlar[0];
                btnKoltuk.BackgroundImage = KoltukResmiCiz(misafirRenk, suankiIslemdekiKoltuk);
            }
            pnlMisafirBilgi.Visible = false; suankiIslemdekiKoltuk = ""; GuncelleFiyat();
        }

        private void GuncelleFiyat()
        {
            lblFiyat.Text = (koltukYolculari.Count * birimFiyat).ToString("C0");
        }

        private Bitmap KoltukResmiCiz(Color renk, string numara)
        {
            Bitmap bmp = new Bitmap(50, 50);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush firca = new SolidBrush(renk)) { g.FillEllipse(firca, 5, 5, 40, 30); g.FillRectangle(firca, 5, 25, 40, 20); g.FillRectangle(firca, 0, 20, 8, 25); g.FillRectangle(firca, 42, 20, 8, 25); }
                using (Font font = new Font("Arial", 9, FontStyle.Bold)) using (Brush yaziFircasi = new SolidBrush((renk == clrSecili || renk == clrBos) ? Color.Black : Color.White)) { SizeF yaziBoyut = g.MeasureString(numara, font); g.DrawString(numara, font, yaziFircasi, (50 - yaziBoyut.Width) / 2, (50 - yaziBoyut.Height) / 2 + 5); }
            }
            return bmp;
        }

        private void RenkKutusuEkle(Panel pnl, string yazi, Color renk, int x)
        {
            PictureBox p = new PictureBox { Size = new Size(30, 30), Location = new Point(x, 25), SizeMode = PictureBoxSizeMode.Zoom };
            p.Image = KoltukResmiCiz(renk, "");
            Label l = new Label { Text = yazi, ForeColor = Color.White, Location = new Point(x + 35, 30), AutoSize = true, Font = new Font("Segoe UI", 10) };
            pnl.Controls.Add(p); pnl.Controls.Add(l);
        }

        private void DoluKoltuklariGetir()
        {
            try { using (SqlConnection con = Veritabani.BaglantiGetir()) { con.Open(); SqlCommand cmd = new SqlCommand("SELECT KoltukNo FROM Biletler", con); SqlDataReader dr = cmd.ExecuteReader(); while (dr.Read()) { string kNo = dr["KoltukNo"].ToString(); Control[] c = this.Controls.Find(kNo, true); if (c.Length > 0 && c[0] is Button) { Button btn = (Button)c[0]; btn.BackgroundImage = KoltukResmiCiz(clrDolu, btn.Name); btn.Tag = "Dolu"; btn.Enabled = false; } } } } catch { }
        }

        private void BtnOdemeYap_Click(object sender, EventArgs e)
        {
            if (koltukYolculari.Count == 0) { MessageBox.Show("Lütfen koltuk seçiniz."); return; }

            if (pnlMisafirBilgi.Visible)
            {
                MessageBox.Show("Lütfen bilgileri onaylayınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!FrmAnaSayfa.IsAdmin && !TcKimlikVarMi(FrmAnaSayfa.AktifKullaniciID))
            {
                DialogResult cevap = MessageBox.Show("Bilet işlemini tamamlamak için T.C. Kimlik numaranız gereklidir. Eklemek ister misiniz?", "Eksik Bilgi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap == DialogResult.Yes) new FrmHesabim().ShowDialog();
                return;
            }

            bool kartKayitli = KartKayitliMi(FrmAnaSayfa.AktifKullaniciID);

            if (kartKayitli)
            {
                DialogResult cvp = MessageBox.Show($"Kayıtlı kartınızla {lblFiyat.Text} tutarındaki ödemeyi onaylıyor musunuz?", "Hızlı Ödeme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cvp == DialogResult.Yes) BiletleriOlustur();
            }
            else
            {
                this.Hide();
                FrmOdeme odeme = new FrmOdeme(lblFiyat.Text);
                if (odeme.ShowDialog() == DialogResult.OK) BiletleriOlustur();
                else this.Show();
            }
        }

        private bool TcKimlikVarMi(int userId)
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT KimlikNo FROM Kullanicilar WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@id", userId);
                    object sonuc = cmd.ExecuteScalar();
                    if (sonuc != null && sonuc != DBNull.Value && !string.IsNullOrWhiteSpace(sonuc.ToString())) return true;
                }
            }
            catch { return false; }
            return false;
        }

        private bool KartKayitliMi(int userId)
        {
            bool kayitli = false;
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT KartKayitli FROM Kullanicilar WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@id", userId);
                    object sonuc = cmd.ExecuteScalar();
                    if (sonuc != null && sonuc != DBNull.Value) kayitli = Convert.ToBoolean(sonuc);
                }
            }
            catch { return false; }
            return kayitli;
        }

        // --- GÜNCELLENEN METOT: TÜM DETAYLARI KAYDEDER VE BİLETLERİMİ AÇAR ---
        // FrmKoltuk.cs içindeki BiletleriOlustur metodunu komple sil ve bunu yapıştır:
        private void BiletleriOlustur()
        {
            // 1. Film ID'sini Bulmaya Çalış (Bulamazsa dert etme, 0 kalsın)
            int filmId = 0;
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiGetir())
                {
                    baglanti.Open();
                    SqlCommand idCmd = new SqlCommand("SELECT Id FROM Filmler WHERE Ad=@ad", baglanti);
                    idCmd.Parameters.AddWithValue("@ad", FilmAdi);
                    object sonuc = idCmd.ExecuteScalar();
                    if (sonuc != null) filmId = Convert.ToInt32(sonuc);
                }
            }
            catch { filmId = 0; } // Hata olursa 0 olsun, veritabanı artık buna izin veriyor.

            // 2. Kayıt İşlemi (Hatasız)
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    foreach (var item in koltukYolculari)
                    {
                        string koltukNo = item.Key;
                        YolcuBilgisi yolcu = item.Value;

                        string sql = @"INSERT INTO Biletler 
                               (KullaniciId, FilmId, FilmAdi, Tarih, Saat, Mekan, Salon, KoltukNo, AdSoyad, Fiyat) 
                               VALUES 
                               (@uid, @fid, @film, @tarih, @saat, @mekan, @salon, @k, @a, @f)";

                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@uid", FrmAnaSayfa.AktifKullaniciID);

                        // Eğer ID 0 ise veritabanına NULL gönder (DBNull.Value), değilse ID'yi gönder
                        if (filmId == 0) cmd.Parameters.AddWithValue("@fid", DBNull.Value);
                        else cmd.Parameters.AddWithValue("@fid", filmId);

                        cmd.Parameters.AddWithValue("@film", FilmAdi);
                        cmd.Parameters.AddWithValue("@tarih", Tarih);
                        cmd.Parameters.AddWithValue("@saat", Saat);
                        cmd.Parameters.AddWithValue("@mekan", Mekan);
                        cmd.Parameters.AddWithValue("@salon", Salon);
                        cmd.Parameters.AddWithValue("@k", koltukNo);
                        cmd.Parameters.AddWithValue("@a", yolcu.AdSoyad);
                        cmd.Parameters.AddWithValue("@f", birimFiyat);

                        cmd.ExecuteNonQuery();
                    }
                }

                // 3. Başarılı Mesajı ve YÖNLENDİRME
                MessageBox.Show("Ödeme işleminiz başarıyla tamamlandı.\nBiletlerim sayfasına yönlendiriliyorsunuz.", "Teşekkürler", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();

                // Biletlerim Sayfasını Aç
                FrmBiletlerim frm = new FrmBiletlerim();
                frm.ShowDialog();

                this.Close();
            }
            catch (Exception ex)
            {
                // Artık buraya düşme ihtimali çok düşük ama düşerse hatayı görelim
                MessageBox.Show("Kayıt sırasında beklenmedik hata: " + ex.Message);
            }
        }
    }
}