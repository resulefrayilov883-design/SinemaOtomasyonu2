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

        // Seçilen koltukları ve o koltuğa oturacak kişinin bilgisini tutan sözlük
        private Dictionary<string, YolcuBilgisi> koltukYolculari = new Dictionary<string, YolcuBilgisi>();

        private int birimFiyat = 150;
        private string suankiIslemdekiKoltuk = ""; // Hangi koltuk için bilgi giriliyor?
        private string _aktifKullaniciCinsiyet = "";

        // Renkler
        Color clrZemin = Color.FromArgb(20, 20, 25);
        Color clrBos = Color.FromArgb(72, 202, 228);
        Color clrDolu = Color.FromArgb(230, 57, 70);
        Color clrSecili = Color.FromArgb(255, 183, 3);
        Color clrErkek = Color.FromArgb(33, 150, 243);      // Erkek (Mavi)
        Color clrKadin = Color.FromArgb(233, 30, 99);       // Kadın (Pembe)
        Color clrIkili = Color.HotPink; // İkili Koltuk

        // UI
        Label lblFiyat;
        Button btnOdemeYap;
        Panel pnlMisafirBilgi;
        TextBox txtMisafirAd, txtMisafirYas;
        ComboBox cmbMisafirCinsiyet;

        public FrmKoltuk()
        {
            this.Text = "Sinema Salonu";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = clrZemin;
            this.StartPosition = FormStartPosition.CenterScreen;

            AktifKullaniciCinsiyetiniOgren();
            ArayuzuKur();
            MisafirPaneliniKur();
            DoluKoltuklariGetir();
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
            // ÜST PANEL
            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(30, 30, 35) };
            this.Controls.Add(pnlUst);

            Button btnKapat = new Button { Text = "X", ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(40, 40), Location = new Point(Screen.PrimaryScreen.Bounds.Width - 50, 20), Cursor = Cursors.Hand, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();
            pnlUst.Controls.Add(btnKapat);

            Label lblBaslik = new Label { Text = FilmAdi, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White, Location = new Point(30, 25), AutoSize = true };
            pnlUst.Controls.Add(lblBaslik);

            // RENK AÇIKLAMALARI (LEGEND)
            int legendX = (Screen.PrimaryScreen.Bounds.Width / 2) - 400;
            RenkKutusuEkle(pnlUst, "Dolu", clrDolu, legendX);
            RenkKutusuEkle(pnlUst, "Boş", clrBos, legendX + 100);
            RenkKutusuEkle(pnlUst, "İşlemde", clrSecili, legendX + 200);
            RenkKutusuEkle(pnlUst, "Erkek", clrErkek, legendX + 320);
            RenkKutusuEkle(pnlUst, "Kadın", clrKadin, legendX + 420);

            // ALT PANEL
            Panel pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 150, BackColor = clrZemin };
            this.Controls.Add(pnlAlt);

            Label lblPerde = new Label { Text = "P  E  R  D  E", AutoSize = false, Height = 40, Width = 800, BackColor = Color.White, ForeColor = Color.Black, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            lblPerde.Location = new Point((Screen.PrimaryScreen.Bounds.Width - 800) / 2, 20);
            pnlAlt.Controls.Add(lblPerde);

            btnOdemeYap = new Button { Text = "ÖDEME YAP", Size = new Size(250, 60), BackColor = Color.FromArgb(217, 4, 41), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand };
            btnOdemeYap.Location = new Point((Screen.PrimaryScreen.Bounds.Width - btnOdemeYap.Width) / 2, 80);
            btnOdemeYap.Click += BtnOdemeYap_Click;
            pnlAlt.Controls.Add(btnOdemeYap);

            lblFiyat = new Label { Text = "0 TL", ForeColor = clrSecili, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(btnOdemeYap.Right + 20, 95) };
            pnlAlt.Controls.Add(lblFiyat);

            // KOLTUK ALANI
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
                MessageBox.Show("Lütfen önce seçtiğiniz koltuğun (" + suankiIslemdekiKoltuk + ") yolcu bilgilerini doldurup ONAYLA butonuna basınız.\nVeya o koltuğa tekrar tıklayarak seçimi iptal ediniz.", "İşlem Devam Ediyor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void GuncelleFiyat() { lblFiyat.Text = (koltukYolculari.Count * birimFiyat) + " TL"; }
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

        // --- GÜNCELLENEN ÖDEME BUTONU ---
        private void BtnOdemeYap_Click(object sender, EventArgs e)
        {
            if (koltukYolculari.Count == 0) { MessageBox.Show("Lütfen koltuk seçiniz."); return; }

            if (pnlMisafirBilgi.Visible)
            {
                MessageBox.Show("Lütfen son seçtiğiniz koltuğun bilgilerini tamamlayıp ONAYLA butonuna basınız.", "İşlem Yarım Kaldı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- DEĞİŞİKLİK BURADA: Sadece admin değilse ve kimlik eksikse uyar ---
            if (!FrmAnaSayfa.IsAdmin && !TcKimlikVarMi(FrmAnaSayfa.AktifKullaniciID))
            {
                DialogResult cevap = MessageBox.Show("Bilet işlemini tamamlamak için T.C. Kimlik veya Pasaport numaranız gereklidir. Profilinize gidip eklemek ister misiniz?", "Eksik Bilgi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap == DialogResult.Yes)
                {
                    new FrmHesabim().ShowDialog();
                }
                return; // İşlemi durdur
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

        // --- TC/YKN KONTROL METODU ---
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

        private void BiletleriOlustur()
        {
            using (SqlConnection con = Veritabani.BaglantiGetir())
            {
                con.Open();
                foreach (var item in koltukYolculari)
                {
                    string koltukNo = item.Key;
                    YolcuBilgisi yolcu = item.Value;

                    SqlCommand cmd = new SqlCommand("INSERT INTO Biletler (KoltukNo, AdSoyad, Fiyat) VALUES (@k, @a, @f)", con);
                    cmd.Parameters.AddWithValue("@k", koltukNo);
                    cmd.Parameters.AddWithValue("@a", yolcu.AdSoyad);
                    cmd.Parameters.AddWithValue("@f", birimFiyat);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("İşlem Başarılı! İyi seyirler dileriz.", "Biletiva", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}