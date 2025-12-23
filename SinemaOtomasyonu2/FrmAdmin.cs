using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic; // Dictionary için gerekli

namespace SinemaOtomasyonu2
{
    public partial class FrmAdmin : Form
    {
        // UI
        TabControl tabAdmin;
        TabPage tabIcerik, tabKullanici, tabSeans;

        // --- İÇERİK YÖNETİMİ ELEMANLARI ---
        DataGridView dgvFilmler;
        TextBox txtAd, txtSure, txtYonetmen, txtOyuncular, txtOzet, txtResimYolu, txtBannerYolu, txtPuan, txtFiyat;
        ComboBox cmbTur, cmbKategori;
        CheckBox chkVitrin;
        Button btnEkle, btnSil, btnGuncelle, btnTemizle, btnResimSec, btnBannerSec, btnListele;
        PictureBox pbResimOnizleme, pbBannerOnizleme;
        int secilenFilmId = 0;

        // --- SEANS YÖNETİMİ ELEMANLARI ---
        DataGridView dgvSeanslar;
        ComboBox cmbSeansFilm, cmbSeansSehir;
        TextBox txtSeansMekan, txtSeansSaat, txtSeansSalon;
        DateTimePicker dtpSeansTarih;
        Button btnSeansEkle, btnSeansGuncelle, btnSeansSil, btnSeansListele, btnSeansTemizle;
        RadioButton rbSeansHepsi, rbSeansSinema, rbSeansTiyatro, rbSeansCocuk;
        int secilenSeansId = 0;

        // --- KULLANICI YÖNETİMİ ELEMANLARI ---
        DataGridView dgvKullanicilar;
        Button btnKullaniciSil, btnKullaniciYenile;
        int secilenKullaniciId = 0;

        Color clrAdminHeader = Color.FromArgb(40, 40, 40);
        Color clrZemin = Color.WhiteSmoke;
        Color clrMor = Color.FromArgb(119, 29, 166);

        public FrmAdmin()
        {
            this.Text = "YÖNETİCİ PANELİ - CMS & CRM";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrZemin;

            ArayuzuKur();

            // SİHİRLİ KOD: Rengi ve Dili Ayarla
            GenelAyarlar.AyarlariUygula(this);

            // Verileri Yükle
            FilmleriListele();
            KullanicilariListele();
            SeanslariListele();
            FilmleriComboyaDoldur();
        }

        private void ArayuzuKur()
        {
            // HEADER
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = clrAdminHeader };
            Button btnGeri = new Button { Text = "⬅", ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 24, FontStyle.Bold), Size = new Size(60, 60), Location = new Point(5, 5), Cursor = Cursors.Hand, Name = "btnGeri" };
            btnGeri.FlatAppearance.BorderSize = 0;
            btnGeri.Click += (s, e) => this.Close();
            pnlHeader.Controls.Add(btnGeri);
            Label lblBaslik = new Label { Text = "🛠 YÖNETİM MERKEZİ", ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), Location = new Point(80, 20), AutoSize = true };
            pnlHeader.Controls.Add(lblBaslik);
            this.Controls.Add(pnlHeader);

            // TAB CONTROL
            tabAdmin = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11), Padding = new Point(20, 10) };
            tabIcerik = new TabPage("🎬  İçerik Yönetimi");
            tabSeans = new TabPage("📅  Seans Yönetimi");
            tabKullanici = new TabPage("👥  Kullanıcı Yönetimi");

            tabAdmin.TabPages.Add(tabIcerik);
            tabAdmin.TabPages.Add(tabSeans);
            tabAdmin.TabPages.Add(tabKullanici);
            this.Controls.Add(tabAdmin);
            tabAdmin.BringToFront();

            // =========================================================
            // SEKME 1: İÇERİK YÖNETİMİ
            // =========================================================
            Panel pnlSol = new Panel { Dock = DockStyle.Left, Width = 550, BackColor = Color.White, Padding = new Padding(30), AutoScroll = true };
            tabIcerik.Controls.Add(pnlSol);

            int y = 20; int gap = 60;

            // Kategori & Fiyat
            pnlSol.Controls.Add(new Label { Text = "Kategori:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cmbKategori = new ComboBox { Location = new Point(30, y + 25), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11) };
            cmbKategori.Items.AddRange(new string[] { "Sinema", "Tiyatro", "Çocuk" }); cmbKategori.SelectedIndex = 0;
            pnlSol.Controls.Add(cmbKategori);

            pnlSol.Controls.Add(new Label { Text = "Bilet Fiyatı (TL):", Location = new Point(250, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            txtFiyat = new TextBox { Location = new Point(250, y + 25), Width = 200, Text = "150", Font = new Font("Segoe UI", 11) };
            pnlSol.Controls.Add(txtFiyat);
            y += gap;

            // Diğer Alanlar
            pnlSol.Controls.Add(new Label { Text = "İçerik Adı:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtAd = new TextBox { Location = new Point(30, y + 25), Width = 420, Font = new Font("Segoe UI", 11) }; pnlSol.Controls.Add(txtAd); y += gap;

            pnlSol.Controls.Add(new Label { Text = "Tür:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            cmbTur = new ComboBox { Location = new Point(30, y + 25), Width = 420, Font = new Font("Segoe UI", 11) };
            cmbTur.Items.AddRange(new string[] { "Aksiyon", "Dram", "Komedi", "Korku", "Bilim Kurgu", "Animasyon", "Müzikal" });
            pnlSol.Controls.Add(cmbTur); y += gap;

            pnlSol.Controls.Add(new Label { Text = "Süre:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtSure = new TextBox { Location = new Point(30, y + 25), Width = 120, Font = new Font("Segoe UI", 11) }; pnlSol.Controls.Add(txtSure);
            pnlSol.Controls.Add(new Label { Text = "Yönetmen:", Location = new Point(170, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtYonetmen = new TextBox { Location = new Point(170, y + 25), Width = 280, Font = new Font("Segoe UI", 11) }; pnlSol.Controls.Add(txtYonetmen); y += gap;

            pnlSol.Controls.Add(new Label { Text = "Oyuncular:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtOyuncular = new TextBox { Location = new Point(30, y + 25), Width = 420, Font = new Font("Segoe UI", 11) }; pnlSol.Controls.Add(txtOyuncular); y += gap;

            pnlSol.Controls.Add(new Label { Text = "Puan (IMDb):", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtPuan = new TextBox { Location = new Point(30, y + 25), Width = 420, Font = new Font("Segoe UI", 11) }; pnlSol.Controls.Add(txtPuan); y += gap;

            pnlSol.Controls.Add(new Label { Text = "Özet:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtOzet = new TextBox { Location = new Point(30, y + 25), Width = 420, Height = 60, Multiline = true, Font = new Font("Segoe UI", 10) }; pnlSol.Controls.Add(txtOzet); y += 90;

            // Görseller
            pnlSol.Controls.Add(new Label { Text = "1. Dikey Afiş (Liste İçin):", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            pbResimOnizleme = new PictureBox { Location = new Point(30, y + 25), Size = new Size(80, 110), SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.LightGray, BorderStyle = BorderStyle.FixedSingle };
            pnlSol.Controls.Add(pbResimOnizleme);
            txtResimYolu = new TextBox { Location = new Point(120, y + 25), Width = 280, ReadOnly = true, Font = new Font("Segoe UI", 10) }; pnlSol.Controls.Add(txtResimYolu);
            btnResimSec = new Button { Text = "Seç", Size = new Size(50, 30), Location = new Point(410, y + 23), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnResimSec.Click += (s, e) => ResimSec(txtResimYolu, pbResimOnizleme);
            pnlSol.Controls.Add(btnResimSec);
            y += 130;

            pnlSol.Controls.Add(new Label { Text = "2. Yatay Banner (Slider İçin):", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            pbBannerOnizleme = new PictureBox { Location = new Point(30, y + 25), Size = new Size(150, 80), SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.LightGray, BorderStyle = BorderStyle.FixedSingle };
            pnlSol.Controls.Add(pbBannerOnizleme);
            txtBannerYolu = new TextBox { Location = new Point(190, y + 25), Width = 210, ReadOnly = true, Font = new Font("Segoe UI", 10) }; pnlSol.Controls.Add(txtBannerYolu);
            btnBannerSec = new Button { Text = "Seç", Size = new Size(50, 30), Location = new Point(410, y + 23), BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBannerSec.Click += (s, e) => ResimSec(txtBannerYolu, pbBannerOnizleme);
            pnlSol.Controls.Add(btnBannerSec);

            chkVitrin = new CheckBox { Text = "Bu film SLIDER'da gösterilsin", Location = new Point(190, y + 60), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.Red };
            pnlSol.Controls.Add(chkVitrin);

            // İÇERİK BUTONLARI (SAĞ PANEL)
            Panel pnlSagButonlar = new Panel { Dock = DockStyle.Right, Width = 200, BackColor = Color.WhiteSmoke, Padding = new Padding(20) };
            tabIcerik.Controls.Add(pnlSagButonlar);
            int bY = 50; int bGap = 70;

            btnEkle = CreateBtn("EKLE", Color.Green, 20, bY); btnEkle.Click += BtnEkle_Click; pnlSagButonlar.Controls.Add(btnEkle); bY += bGap;
            btnGuncelle = CreateBtn("GÜNCELLE", Color.Orange, 20, bY); btnGuncelle.Click += BtnGuncelle_Click; pnlSagButonlar.Controls.Add(btnGuncelle); bY += bGap;
            btnSil = CreateBtn("SİL", Color.Red, 20, bY); btnSil.Click += BtnSil_Click; pnlSagButonlar.Controls.Add(btnSil); bY += bGap;
            btnListele = CreateBtn("LİSTELE", Color.DodgerBlue, 20, bY); btnListele.Click += (s, e) => FilmleriListele(); pnlSagButonlar.Controls.Add(btnListele); bY += bGap;
            btnTemizle = new Button { Text = "Formu Temizle", Size = new Size(160, 55), Location = new Point(20, bY), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), BackColor = Color.LightGray };
            btnTemizle.Click += (s, e) => FormuTemizle(); pnlSagButonlar.Controls.Add(btnTemizle);

            // İÇERİK LİSTESİ
            dgvFilmler = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, RowTemplate = { Height = 50 } };
            dgvFilmler.CellClick += DgvFilmler_CellClick;
            tabIcerik.Controls.Add(dgvFilmler);
            dgvFilmler.BringToFront();

            // =========================================================
            // SEKME 2: SEANS YÖNETİMİ (FİLTRELİ)
            // =========================================================
            Panel pnlSeansSol = new Panel { Dock = DockStyle.Left, Width = 400, BackColor = Color.White, Padding = new Padding(20) };
            tabSeans.Controls.Add(pnlSeansSol);
            y = 30;
            pnlSeansSol.Controls.Add(new Label { Text = "Film Seçiniz:", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cmbSeansFilm = new ComboBox { Location = new Point(20, y + 25), Width = 350, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11) };
            pnlSeansSol.Controls.Add(cmbSeansFilm); y += 70;

            pnlSeansSol.Controls.Add(new Label { Text = "Şehir:", Location = new Point(20, y), AutoSize = true });
            cmbSeansSehir = new ComboBox { Location = new Point(20, y + 25), Width = 350, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11) };
            cmbSeansSehir.Items.AddRange(new string[] { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya", "Adana" }); cmbSeansSehir.SelectedIndex = 0;
            pnlSeansSol.Controls.Add(cmbSeansSehir); y += 70;

            pnlSeansSol.Controls.Add(new Label { Text = "Tarih:", Location = new Point(20, y), AutoSize = true });
            dtpSeansTarih = new DateTimePicker { Location = new Point(20, y + 25), Width = 150, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 11) };
            pnlSeansSol.Controls.Add(dtpSeansTarih);
            pnlSeansSol.Controls.Add(new Label { Text = "Saat (Örn: 13:00):", Location = new Point(190, y), AutoSize = true });
            txtSeansSaat = new TextBox { Location = new Point(190, y + 25), Width = 100, Font = new Font("Segoe UI", 11) };
            pnlSeansSol.Controls.Add(txtSeansSaat); y += 70;

            pnlSeansSol.Controls.Add(new Label { Text = "Mekan (AVM/Sahne):", Location = new Point(20, y), AutoSize = true });
            txtSeansMekan = new TextBox { Location = new Point(20, y + 25), Width = 350, Font = new Font("Segoe UI", 11) };
            pnlSeansSol.Controls.Add(txtSeansMekan); y += 70;

            pnlSeansSol.Controls.Add(new Label { Text = "Salon (Örn: Salon 1):", Location = new Point(20, y), AutoSize = true });
            txtSeansSalon = new TextBox { Location = new Point(20, y + 25), Width = 350, Font = new Font("Segoe UI", 11) };
            pnlSeansSol.Controls.Add(txtSeansSalon); y += 100;

            // SEANS BUTONLARI
            Panel pnlSeansSag = new Panel { Dock = DockStyle.Right, Width = 200, BackColor = Color.WhiteSmoke, Padding = new Padding(20) };
            tabSeans.Controls.Add(pnlSeansSag);
            bY = 50;

            btnSeansEkle = CreateBtn("EKLE", Color.Green, 20, bY); btnSeansEkle.Click += BtnSeansEkle_Click; pnlSeansSag.Controls.Add(btnSeansEkle); bY += bGap;
            btnSeansGuncelle = CreateBtn("GÜNCELLE", Color.Orange, 20, bY); btnSeansGuncelle.Click += BtnSeansGuncelle_Click; pnlSeansSag.Controls.Add(btnSeansGuncelle); bY += bGap;
            btnSeansSil = CreateBtn("SİL", Color.Red, 20, bY); btnSeansSil.Click += BtnSeansSil_Click; pnlSeansSag.Controls.Add(btnSeansSil); bY += bGap;
            btnSeansListele = CreateBtn("LİSTELE", Color.DodgerBlue, 20, bY); btnSeansListele.Click += (s, e) => SeanslariListele(); pnlSeansSag.Controls.Add(btnSeansListele); bY += bGap;
            btnSeansTemizle = new Button { Text = "Formu Temizle", Size = new Size(160, 55), Location = new Point(20, bY), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), BackColor = Color.LightGray };
            btnSeansTemizle.Click += (s, e) => SeansFormuTemizle();
            pnlSeansSag.Controls.Add(btnSeansTemizle);

            // FİLTRE PANELİ
            Panel pnlFiltre = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.WhiteSmoke, Padding = new Padding(20, 10, 0, 0) };
            pnlFiltre.Controls.Add(new Label { Text = "Kategori Filtrele:", AutoSize = true, Location = new Point(20, 15), Font = new Font("Segoe UI", 10, FontStyle.Bold) });

            rbSeansHepsi = new RadioButton { Text = "Hepsi", AutoSize = true, Location = new Point(150, 12), Checked = true, Font = new Font("Segoe UI", 10) };
            rbSeansSinema = new RadioButton { Text = "Sinema", AutoSize = true, Location = new Point(220, 12), Font = new Font("Segoe UI", 10) };
            rbSeansTiyatro = new RadioButton { Text = "Tiyatro", AutoSize = true, Location = new Point(300, 12), Font = new Font("Segoe UI", 10) };
            rbSeansCocuk = new RadioButton { Text = "Çocuk", AutoSize = true, Location = new Point(380, 12), Font = new Font("Segoe UI", 10) };

            EventHandler filtreDegisti = (s, e) => { if (((RadioButton)s).Checked) SeanslariListele(); };
            rbSeansHepsi.CheckedChanged += filtreDegisti; rbSeansSinema.CheckedChanged += filtreDegisti; rbSeansTiyatro.CheckedChanged += filtreDegisti; rbSeansCocuk.CheckedChanged += filtreDegisti;

            pnlFiltre.Controls.AddRange(new Control[] { rbSeansHepsi, rbSeansSinema, rbSeansTiyatro, rbSeansCocuk });

            // SEANS LİSTESİ
            dgvSeanslar = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, RowTemplate = { Height = 40 } };
            dgvSeanslar.CellClick += DgvSeanslar_CellClick;

            tabSeans.Controls.Add(dgvSeanslar);
            tabSeans.Controls.Add(pnlFiltre); // Üste yapışır
            dgvSeanslar.BringToFront();

            // --- SEKME 3: KULLANICI ---
            Panel pnlUserTop = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            btnKullaniciSil = new Button { Text = "SEÇİLİ KULLANICIYI SİL 🗑", BackColor = Color.DarkRed, ForeColor = Color.White, Size = new Size(250, 50), Location = new Point(30, 15), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            btnKullaniciSil.Click += BtnKullaniciSil_Click;
            btnKullaniciYenile = new Button { Text = "LİSTEYİ YENİLE 🔄", BackColor = Color.Gray, ForeColor = Color.White, Size = new Size(200, 50), Location = new Point(300, 15), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11) };
            btnKullaniciYenile.Click += (s, e) => KullanicilariListele();
            pnlUserTop.Controls.AddRange(new Control[] { btnKullaniciSil, btnKullaniciYenile });
            tabKullanici.Controls.Add(pnlUserTop);

            Panel pnlTabloKonteyner = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 100, 0, 0) };
            dgvKullanicilar = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, RowTemplate = { Height = 50 } };
            dgvKullanicilar.CellClick += (s, e) => { if (e.RowIndex >= 0) secilenKullaniciId = Convert.ToInt32(dgvKullanicilar.Rows[e.RowIndex].Cells["Id"].Value); };
            pnlTabloKonteyner.Controls.Add(dgvKullanicilar);
            tabKullanici.Controls.Add(pnlTabloKonteyner);
            pnlTabloKonteyner.BringToFront(); pnlUserTop.BringToFront();
        }

        private Button CreateBtn(string text, Color bg, int x, int y)
        {
            return new Button { Text = text, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(x, y), Size = new Size(160, 55), Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
        }

        private void ResimSec(TextBox hedefTxt, PictureBox hedefPb)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.webp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                hedefTxt.Text = ofd.FileName;
                hedefPb.ImageLocation = ofd.FileName;
            }
        }

        // --- SQL İŞLEMLERİ (İÇERİK) ---
        private void FilmleriListele()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Ad, Kategori, Tur, Vitrin FROM Filmler ORDER BY Id DESC", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvFilmler.DataSource = dt;
                }
            }
            catch { }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = "INSERT INTO Filmler (Ad, Tur, Sure, Yonetmen, Oyuncular, Ozet, Puan, ResimYolu, Kategori, Fiyat, Vitrin, BannerResim) VALUES (@ad, @tur, @sure, @yon, @oyun, @ozet, @puan, @resim, @kat, @fiyat, @vitrin, @banner)";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@tur", cmbTur.Text);
                    cmd.Parameters.AddWithValue("@sure", txtSure.Text);
                    cmd.Parameters.AddWithValue("@yon", txtYonetmen.Text);
                    cmd.Parameters.AddWithValue("@oyun", txtOyuncular.Text);
                    cmd.Parameters.AddWithValue("@ozet", txtOzet.Text);
                    cmd.Parameters.AddWithValue("@resim", txtResimYolu.Text);
                    cmd.Parameters.AddWithValue("@kat", cmbKategori.Text);

                    cmd.Parameters.AddWithValue("@vitrin", chkVitrin.Checked);
                    cmd.Parameters.AddWithValue("@banner", txtBannerYolu.Text);

                    // Sayı dönüşümü
                    string puanYazi = txtPuan.Text.Replace(".", ",");
                    double puan = 0; double.TryParse(puanYazi, out puan);
                    cmd.Parameters.AddWithValue("@puan", puan);

                    string fiyatYazi = txtFiyat.Text.Replace(".", ",");
                    double fiyat = 0; double.TryParse(fiyatYazi, out fiyat);
                    cmd.Parameters.AddWithValue("@fiyat", fiyat);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("İçerik Başarıyla Eklendi!");
                    FilmleriListele(); FormuTemizle(); FilmleriComboyaDoldur();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenFilmId == 0) return;
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = "UPDATE Filmler SET Ad=@ad, Tur=@tur, Sure=@sure, Yonetmen=@yon, Oyuncular=@oyun, Ozet=@ozet, Puan=@puan, ResimYolu=@resim, Kategori=@kat, Fiyat=@fiyat, Vitrin=@vitrin, BannerResim=@banner WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@tur", cmbTur.Text);
                    cmd.Parameters.AddWithValue("@sure", txtSure.Text);
                    cmd.Parameters.AddWithValue("@yon", txtYonetmen.Text);
                    cmd.Parameters.AddWithValue("@oyun", txtOyuncular.Text);
                    cmd.Parameters.AddWithValue("@ozet", txtOzet.Text);
                    cmd.Parameters.AddWithValue("@resim", txtResimYolu.Text);
                    cmd.Parameters.AddWithValue("@kat", cmbKategori.Text);

                    cmd.Parameters.AddWithValue("@vitrin", chkVitrin.Checked);
                    cmd.Parameters.AddWithValue("@banner", txtBannerYolu.Text);

                    string puanYazi = txtPuan.Text.Replace(".", ",");
                    double puan = 0; double.TryParse(puanYazi, out puan);
                    cmd.Parameters.AddWithValue("@puan", puan);

                    string fiyatYazi = txtFiyat.Text.Replace(".", ",");
                    double fiyat = 0; double.TryParse(fiyatYazi, out fiyat);
                    cmd.Parameters.AddWithValue("@fiyat", fiyat);

                    cmd.Parameters.AddWithValue("@id", secilenFilmId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Güncellendi!");
                    FilmleriListele(); FormuTemizle();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (secilenFilmId == 0) return;
            if (MessageBox.Show("Silmek istediğine emin misin?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    try
                    {
                        new SqlCommand("DELETE FROM Filmler WHERE Id=" + secilenFilmId, con).ExecuteNonQuery();
                        FilmleriListele(); FormuTemizle(); FilmleriComboyaDoldur();
                    }
                    catch (Exception ex) { MessageBox.Show("Silinemedi. Bağlı veriler olabilir.\n" + ex.Message); }
                }
            }
        }

        // --- SEANS İŞLEMLERİ (FİLTRELİ VE LİMİTLİ - DONMA ÇÖZÜMÜ) ---
        private void SeanslariListele()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();

                    // DONMAYI ÖNLEMEK İÇİN "TOP 1000" LİMİTİ KOYUYORUZ
                    string sorgu = @"SELECT TOP 1000 S.Id, F.Ad AS Film, F.Kategori, S.Sehir, S.Mekan, S.SalonAdi, S.Tarih, S.Saat 
                                     FROM Seanslar S 
                                     INNER JOIN Filmler F ON S.FilmId = F.Id 
                                     WHERE 1=1";

                    // FİLTRE MANTIĞI
                    if (rbSeansSinema.Checked) sorgu += " AND F.Kategori = 'Sinema'";
                    else if (rbSeansTiyatro.Checked) sorgu += " AND F.Kategori = 'Tiyatro'";
                    else if (rbSeansCocuk.Checked) sorgu += " AND F.Kategori = 'Çocuk'";

                    sorgu += " ORDER BY S.Id DESC"; // En son eklenenler üstte

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSeanslar.DataSource = dt;
                }
            }
            catch { }
        }

        private void FilmleriComboyaDoldur()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Ad FROM Filmler ORDER BY Ad", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbSeansFilm.DisplayMember = "Ad";
                    cmbSeansFilm.ValueMember = "Id";
                    cmbSeansFilm.DataSource = dt;
                }
            }
            catch { }
        }

        // SEANS EKLE
        private void BtnSeansEkle_Click(object sender, EventArgs e)
        {
            if (cmbSeansFilm.SelectedIndex == -1) { MessageBox.Show("Lütfen bir film seçiniz."); return; }
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = "INSERT INTO Seanslar (FilmId, Tarih, Saat, Sehir, Mekan, SalonAdi) VALUES (@fid, @tar, @saat, @seh, @mek, @sal)";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@fid", Convert.ToInt32(cmbSeansFilm.SelectedValue)); // Sayı hatasını önler
                    cmd.Parameters.AddWithValue("@tar", dtpSeansTarih.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@saat", txtSeansSaat.Text);
                    cmd.Parameters.AddWithValue("@seh", cmbSeansSehir.Text);
                    cmd.Parameters.AddWithValue("@mek", txtSeansMekan.Text);
                    cmd.Parameters.AddWithValue("@sal", txtSeansSalon.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Seans başarıyla eklendi! ✅");
                    SeanslariListele(); SeansFormuTemizle();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // SEANS GÜNCELLE
        private void BtnSeansGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenSeansId == 0) return;
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = "UPDATE Seanslar SET FilmId=@fid, Tarih=@tar, Saat=@saat, Sehir=@seh, Mekan=@mek, SalonAdi=@sal WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@fid", Convert.ToInt32(cmbSeansFilm.SelectedValue)); // Sayı hatasını önler
                    cmd.Parameters.AddWithValue("@tar", dtpSeansTarih.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@saat", txtSeansSaat.Text);
                    cmd.Parameters.AddWithValue("@seh", cmbSeansSehir.Text);
                    cmd.Parameters.AddWithValue("@mek", txtSeansMekan.Text);
                    cmd.Parameters.AddWithValue("@sal", txtSeansSalon.Text);
                    cmd.Parameters.AddWithValue("@id", secilenSeansId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Seans güncellendi! ✅");
                    SeanslariListele(); SeansFormuTemizle();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // SEANS SİL
        private void BtnSeansSil_Click(object sender, EventArgs e)
        {
            if (secilenSeansId == 0) { MessageBox.Show("Listeden silinecek seansı seçiniz."); return; }
            if (MessageBox.Show("Bu seansı silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = Veritabani.BaglantiGetir())
                    {
                        con.Open();
                        new SqlCommand("DELETE FROM Seanslar WHERE Id=" + secilenSeansId, con).ExecuteNonQuery();
                        SeanslariListele();
                        SeansFormuTemizle();
                    }
                }
                catch { MessageBox.Show("Silinemedi."); }
            }
        }

        // SEANS TABLO TIKLAMA
        private void DgvSeanslar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                secilenSeansId = Convert.ToInt32(dgvSeanslar.Rows[e.RowIndex].Cells["Id"].Value);
                // Grid'den verileri alıp kutulara doldur
                cmbSeansSehir.Text = dgvSeanslar.Rows[e.RowIndex].Cells["Sehir"].Value.ToString();
                txtSeansMekan.Text = dgvSeanslar.Rows[e.RowIndex].Cells["Mekan"].Value.ToString();
                txtSeansSalon.Text = dgvSeanslar.Rows[e.RowIndex].Cells["SalonAdi"].Value.ToString();
                txtSeansSaat.Text = dgvSeanslar.Rows[e.RowIndex].Cells["Saat"].Value.ToString();
                try { dtpSeansTarih.Value = Convert.ToDateTime(dgvSeanslar.Rows[e.RowIndex].Cells["Tarih"].Value); } catch { }

                // Film Combobox'ını ayarla (Film Adına göre)
                string filmAdi = dgvSeanslar.Rows[e.RowIndex].Cells["Film"].Value.ToString();
                cmbSeansFilm.SelectedIndex = cmbSeansFilm.FindStringExact(filmAdi);
            }
        }

        private void SeansFormuTemizle()
        {
            secilenSeansId = 0;
            txtSeansMekan.Clear(); txtSeansSaat.Clear(); txtSeansSalon.Clear();
            cmbSeansFilm.SelectedIndex = -1; cmbSeansSehir.SelectedIndex = 0;
            dtpSeansTarih.Value = DateTime.Now;
        }

        // --- YARDIMCI METOTLAR ---
        private void DgvFilmler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                secilenFilmId = Convert.ToInt32(dgvFilmler.Rows[e.RowIndex].Cells["Id"].Value);
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlDataReader r = new SqlCommand("SELECT * FROM Filmler WHERE Id=" + secilenFilmId, con).ExecuteReader();
                    if (r.Read())
                    {
                        txtAd.Text = r["Ad"].ToString();
                        cmbTur.Text = r["Tur"].ToString();
                        txtSure.Text = r["Sure"].ToString();
                        txtYonetmen.Text = r["Yonetmen"].ToString();
                        txtOyuncular.Text = r["Oyuncular"].ToString();
                        txtOzet.Text = r["Ozet"].ToString();
                        txtPuan.Text = r["Puan"].ToString();
                        txtResimYolu.Text = r["ResimYolu"].ToString();
                        try { pbResimOnizleme.ImageLocation = txtResimYolu.Text; } catch { }

                        if (r["Kategori"] != DBNull.Value) cmbKategori.Text = r["Kategori"].ToString();
                        if (r["Fiyat"] != DBNull.Value) txtFiyat.Text = r["Fiyat"].ToString();

                        if (r["Vitrin"] != DBNull.Value) chkVitrin.Checked = Convert.ToBoolean(r["Vitrin"]);
                        else chkVitrin.Checked = false;

                        if (r["BannerResim"] != DBNull.Value) txtBannerYolu.Text = r["BannerResim"].ToString();
                        else txtBannerYolu.Text = "";

                        try { pbBannerOnizleme.ImageLocation = txtBannerYolu.Text; } catch { }
                    }
                }
            }
        }

        private void FormuTemizle()
        {
            secilenFilmId = 0; txtAd.Clear(); txtSure.Clear(); txtYonetmen.Clear(); txtOyuncular.Clear(); txtOzet.Clear(); txtPuan.Clear();
            txtResimYolu.Clear(); pbResimOnizleme.Image = null;
            txtBannerYolu.Clear(); pbBannerOnizleme.Image = null;
            chkVitrin.Checked = false;
            txtFiyat.Text = "150";
        }

        private void KullanicilariListele()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, AdSoyad, Email, Telefon, Cinsiyet, KimlikNo FROM Kullanicilar", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKullanicilar.DataSource = dt;
                }
            }
            catch { }
        }

        private void BtnKullaniciSil_Click(object sender, EventArgs e)
        {
            if (secilenKullaniciId == 0) { MessageBox.Show("Lütfen listeden bir kullanıcı seçiniz."); return; }
            if (MessageBox.Show("Bu kullanıcıyı silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = Veritabani.BaglantiGetir())
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Kullanicilar WHERE Id=@id", con);
                        cmd.Parameters.AddWithValue("@id", secilenKullaniciId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kullanıcı silindi.");
                        KullanicilariListele();
                        secilenKullaniciId = 0;
                    }
                }
                catch (Exception ex) { MessageBox.Show("Silme hatası: " + ex.Message); }
            }
        }
    }

    // --- GENEL AYARLAR SINIFI ---
    // (Bunu FrmAdmin.cs içine de ekleyebilirsin veya proje genelinde tek bir yerde tanımlıysa oradan kullanabilirsin.
    // Eğer FrmHesabim.cs içinde zaten tanımlıysa, bu kısmı sil.)
    public static class GenelAyarlar
    {
        public static bool KaranlikMod = false;
        public static int DilIndex = 0; // 0:TR, 1:EN, 2:AZ, 3:RUS, 4:AR

        public static void TumFormlariGuncelle() { foreach (Form frm in Application.OpenForms) AyarlariUygula(frm); }
        public static void AyarlariUygula(Form frm)
        {
            if (frm == null) return;
            Color arkaPlan = KaranlikMod ? Color.FromArgb(30, 30, 30) : Color.WhiteSmoke;
            Color yaziRengi = KaranlikMod ? Color.White : Color.Black;
            Color panelRenk = KaranlikMod ? Color.FromArgb(45, 45, 45) : Color.White;
            Color kutuRenk = KaranlikMod ? Color.FromArgb(60, 60, 60) : Color.White;
            frm.BackColor = arkaPlan; frm.ForeColor = yaziRengi;
            foreach (Control c in frm.Controls) Renklendir(c, yaziRengi, panelRenk, kutuRenk);
            DiliCevir(frm);
        }
        private static void Renklendir(Control c, Color yazi, Color pnl, Color kutu)
        {
            if (c is Label || c is CheckBox || c is RadioButton) c.ForeColor = yazi;
            if (c is Panel || c is TabControl || c is TabPage || c is FlowLayoutPanel) c.BackColor = pnl;
            if (c is TextBox || c is ComboBox || c is ListBox || c is DateTimePicker) { c.BackColor = kutu; c.ForeColor = yazi; }
            if (c is Button && (c.Name == "btnKapat" || c.Name == "btnCikis" || c.Name == "btnGeri")) { } else if (c is Button) { /* Buton rengini koru */ }
            if (c is DataGridView dgv) { dgv.BackgroundColor = pnl; dgv.DefaultCellStyle.BackColor = kutu; dgv.DefaultCellStyle.ForeColor = yazi; dgv.ColumnHeadersDefaultCellStyle.BackColor = pnl; dgv.ColumnHeadersDefaultCellStyle.ForeColor = yazi; }
            if (c.HasChildren) foreach (Control child in c.Controls) Renklendir(child, yazi, pnl, kutu);
        }
        private static void DiliCevir(Form frm)
        {
            // Basit çeviri sözlüğü (Genişletilebilir)
            Dictionary<string, string> sozluk = new Dictionary<string, string>();
            if (DilIndex == 1) { sozluk.Add("YÖNETİM MERKEZİ", "MANAGEMENT CENTER"); sozluk.Add("İçerik Yönetimi", "Content Management"); sozluk.Add("Seans Yönetimi", "Session Management"); sozluk.Add("Kullanıcı Yönetimi", "User Management"); sozluk.Add("EKLE", "ADD"); sozluk.Add("GÜNCELLE", "UPDATE"); sozluk.Add("SİL", "DELETE"); sozluk.Add("LİSTELE", "LIST"); }
            if (DilIndex == 2) { sozluk.Add("YÖNETİM MERKEZİ", "İDARƏETMƏ MƏRKƏZİ"); sozluk.Add("İçerik Yönetimi", "Məzmun İdarəetməsi"); sozluk.Add("Seans Yönetimi", "Seans İdarəetməsi"); sozluk.Add("Kullanıcı Yönetimi", "İstifadəçi İdarəetməsi"); sozluk.Add("EKLE", "ƏLAVƏ ET"); sozluk.Add("GÜNCELLE", "YENİLƏ"); sozluk.Add("SİL", "SİL"); sozluk.Add("LİSTELE", "SİYAHI"); }
            CevirRecursive(frm, sozluk);
        }
        private static void CevirRecursive(Control parent, Dictionary<string, string> sozluk)
        {
            foreach (Control c in parent.Controls) { if (!string.IsNullOrEmpty(c.Text) && sozluk.ContainsKey(c.Text.Trim())) c.Text = sozluk[c.Text.Trim()]; if (c.HasChildren) CevirRecursive(c, sozluk); }
        }
    }
}