using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace SinemaOtomasyonu2
{
    public partial class FrmAdmin : Form
    {
        // UI
        TabControl tabAdmin;
        TabPage tabIcerik, tabKullanici;

        // --- İÇERİK YÖNETİMİ ELEMANLARI ---
        DataGridView dgvFilmler;
        TextBox txtAd, txtSure, txtYonetmen, txtOyuncular, txtOzet, txtResimYolu, txtPuan, txtFiyat;
        ComboBox cmbTur, cmbKategori;
        Button btnEkle, btnSil, btnGuncelle, btnTemizle, btnResimSec, btnListele; // Butonlar tanımlı
        PictureBox pbResimOnizleme;
        int secilenFilmId = 0;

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
            FilmleriListele();
            KullanicilariListele();
        }

        private void ArayuzuKur()
        {
            // HEADER (ÜST BÖLÜM)
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = clrAdminHeader };

            Button btnGeri = new Button { Text = "⬅", ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 24, FontStyle.Bold), Size = new Size(60, 60), Location = new Point(5, 5), Cursor = Cursors.Hand };
            btnGeri.FlatAppearance.BorderSize = 0;
            btnGeri.Click += (s, e) => this.Close();
            pnlHeader.Controls.Add(btnGeri);

            Label lblBaslik = new Label { Text = "🛠 YÖNETİM MERKEZİ", ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), Location = new Point(80, 20), AutoSize = true };
            pnlHeader.Controls.Add(lblBaslik);
            this.Controls.Add(pnlHeader);

            // TAB CONTROL
            tabAdmin = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11), Padding = new Point(20, 10) };
            tabIcerik = new TabPage("🎬  İçerik Yönetimi (Film/Tiyatro)");
            tabKullanici = new TabPage("👥  Kullanıcı Yönetimi");

            tabAdmin.TabPages.Add(tabIcerik);
            tabAdmin.TabPages.Add(tabKullanici);
            this.Controls.Add(tabAdmin);
            tabAdmin.BringToFront();

            // =========================================================
            // SEKME 1: İÇERİK YÖNETİMİ TASARIMI
            // =========================================================
            // DÜZELTME 1: AutoScroll = true yapıldı. Ekran küçükse butonlar kaydırılarak görünür.
            Panel pnlSol = new Panel { Dock = DockStyle.Left, Width = 500, BackColor = Color.White, Padding = new Padding(30), AutoScroll = true };
            tabIcerik.Controls.Add(pnlSol);

            int y = 20;
            int gap = 70;

            // Satır 1
            pnlSol.Controls.Add(new Label { Text = "Kategori:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cmbKategori = new ComboBox { Location = new Point(30, y + 25), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11) };
            cmbKategori.Items.AddRange(new string[] { "Sinema", "Tiyatro", "Çocuk" });
            cmbKategori.SelectedIndex = 0;
            pnlSol.Controls.Add(cmbKategori);

            pnlSol.Controls.Add(new Label { Text = "Bilet Fiyatı (TL):", Location = new Point(250, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            txtFiyat = new TextBox { Location = new Point(250, y + 25), Width = 200, Text = "150", Font = new Font("Segoe UI", 11) };
            pnlSol.Controls.Add(txtFiyat);

            y += gap;

            // Satır 2
            pnlSol.Controls.Add(new Label { Text = "İçerik Adı:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtAd = new TextBox { Location = new Point(30, y + 25), Width = 420, Font = new Font("Segoe UI", 11) };
            pnlSol.Controls.Add(txtAd);

            y += gap;

            // Satır 3
            pnlSol.Controls.Add(new Label { Text = "Tür (Dram, Komedi...):", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            cmbTur = new ComboBox { Location = new Point(30, y + 25), Width = 420, Font = new Font("Segoe UI", 11) };
            cmbTur.Items.AddRange(new string[] { "Aksiyon", "Dram", "Komedi", "Korku", "Bilim Kurgu", "Animasyon", "Müzikal" });
            pnlSol.Controls.Add(cmbTur);

            y += gap;

            // Satır 4
            pnlSol.Controls.Add(new Label { Text = "Süre:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtSure = new TextBox { Location = new Point(30, y + 25), Width = 120, Font = new Font("Segoe UI", 11) };
            pnlSol.Controls.Add(txtSure);

            pnlSol.Controls.Add(new Label { Text = "Yönetmen:", Location = new Point(170, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtYonetmen = new TextBox { Location = new Point(170, y + 25), Width = 280, Font = new Font("Segoe UI", 11) };
            pnlSol.Controls.Add(txtYonetmen);

            y += gap;

            // Satır 5
            pnlSol.Controls.Add(new Label { Text = "Oyuncular:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtOyuncular = new TextBox { Location = new Point(30, y + 25), Width = 420, Font = new Font("Segoe UI", 11) };
            pnlSol.Controls.Add(txtOyuncular);

            y += gap;

            // Satır 6
            pnlSol.Controls.Add(new Label { Text = "Puan (IMDb):", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtPuan = new TextBox { Location = new Point(30, y + 25), Width = 420, Font = new Font("Segoe UI", 11) };
            pnlSol.Controls.Add(txtPuan);

            y += gap;

            // Satır 7
            pnlSol.Controls.Add(new Label { Text = "Özet:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtOzet = new TextBox { Location = new Point(30, y + 25), Width = 420, Height = 80, Multiline = true, Font = new Font("Segoe UI", 10) };
            pnlSol.Controls.Add(txtOzet);

            y += 120;

            // --- RESİM ALANI ---
            pnlSol.Controls.Add(new Label { Text = "Afiş Seçimi:", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });

            pbResimOnizleme = new PictureBox { Location = new Point(30, y + 25), Size = new Size(100, 140), SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.LightGray, BorderStyle = BorderStyle.FixedSingle };
            pnlSol.Controls.Add(pbResimOnizleme);

            txtResimYolu = new TextBox { Location = new Point(140, y + 25), Width = 310, ReadOnly = true, Font = new Font("Segoe UI", 10) };
            pnlSol.Controls.Add(txtResimYolu);

            btnResimSec = new Button { Text = "+", Size = new Size(40, 40), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 14, FontStyle.Bold), Cursor = Cursors.Hand };
            btnResimSec.Location = new Point(pbResimOnizleme.Right - 20, pbResimOnizleme.Bottom - 20);
            btnResimSec.FlatAppearance.BorderSize = 0;
            btnResimSec.Click += (s, e) => ResimSec();
            pnlSol.Controls.Add(btnResimSec);
            btnResimSec.BringToFront();

            // --- BUTONLAR ---
            // Eğer ekran küçükse butonlar aşağıda kalabilir, bu yüzden btnY'yi dinamik tutuyoruz.
            int btnY = y + 180;

            btnEkle = CreateBtn("EKLE", Color.Green, 30, btnY); btnEkle.Click += BtnEkle_Click;
            btnGuncelle = CreateBtn("GÜNCELLE", Color.Orange, 140, btnY); btnGuncelle.Click += BtnGuncelle_Click;
            btnSil = CreateBtn("SİL", Color.Red, 250, btnY); btnSil.Click += BtnSil_Click;

            // DÜZELTME 2: Listele Butonu eklendi ve konumu ayarlandı
            btnListele = CreateBtn("LİSTELE", Color.DodgerBlue, 360, btnY);
            btnListele.Click += (s, e) => FilmleriListele();

            btnTemizle = new Button { Text = "Formu Temizle", Size = new Size(430, 40), Location = new Point(30, btnY + 60), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            btnTemizle.Click += (s, e) => FormuTemizle();

            // DÜZELTME 3: Tüm butonlar panele eklendi
            pnlSol.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnListele, btnTemizle });

            // SAĞ TARAF (FİLM LİSTESİ)
            dgvFilmler = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.WhiteSmoke, RowTemplate = { Height = 50 } };
            dgvFilmler.CellClick += DgvFilmler_CellClick;
            tabIcerik.Controls.Add(dgvFilmler);


            // =========================================================
            // SEKME 2: KULLANICI YÖNETİMİ (DÜZELTİLDİ: AŞAĞI ÇEKİLDİ)
            // =========================================================
            Panel pnlUserTop = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            btnKullaniciSil = new Button { Text = "SEÇİLİ KULLANICIYI SİL 🗑", BackColor = Color.DarkRed, ForeColor = Color.White, Size = new Size(250, 50), Location = new Point(30, 15), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            btnKullaniciSil.Click += BtnKullaniciSil_Click;

            btnKullaniciYenile = new Button { Text = "LİSTEYİ YENİLE 🔄", BackColor = Color.Gray, ForeColor = Color.White, Size = new Size(200, 50), Location = new Point(300, 15), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11) };
            btnKullaniciYenile.Click += (s, e) => KullanicilariListele();

            pnlUserTop.Controls.AddRange(new Control[] { btnKullaniciSil, btnKullaniciYenile });
            tabKullanici.Controls.Add(pnlUserTop);

            // DÜZELTME 4: Konteyner Panel ve Padding Ayarı
            // Tablonun üstüne 100 piksel boşluk bırakıyoruz ki üst panelin altında kalmasın.
            Panel pnlTabloKonteyner = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 100, 0, 0) };

            dgvKullanicilar = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowTemplate = { Height = 50 },
                ColumnHeadersHeight = 50
            };

            dgvKullanicilar.DefaultCellStyle.Padding = new Padding(5);
            dgvKullanicilar.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvKullanicilar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            dgvKullanicilar.CellClick += (s, e) => { if (e.RowIndex >= 0) secilenKullaniciId = Convert.ToInt32(dgvKullanicilar.Rows[e.RowIndex].Cells["Id"].Value); };

            pnlTabloKonteyner.Controls.Add(dgvKullanicilar);
            tabKullanici.Controls.Add(pnlTabloKonteyner);

            // Sıralama: Konteyner en altta, Top panel en üstte (Görünüm garantisi için)
            pnlTabloKonteyner.BringToFront();
            pnlUserTop.BringToFront();
        }

        private Button CreateBtn(string text, Color bg, int x, int y)
        {
            return new Button { Text = text, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(x, y), Size = new Size(100, 50), Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
        }

        private void ResimSec()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.webp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtResimYolu.Text = ofd.FileName;
                pbResimOnizleme.ImageLocation = ofd.FileName;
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
                    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Ad, Kategori, Tur, Fiyat, Yonetmen FROM Filmler", con);
                    System.Data.DataTable dt = new System.Data.DataTable();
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
                    string sorgu = "INSERT INTO Filmler (Ad, Tur, Sure, Yonetmen, Oyuncular, Ozet, Puan, ResimYolu, Kategori, Fiyat) VALUES (@ad, @tur, @sure, @yon, @oyun, @ozet, @puan, @resim, @kat, @fiyat)";
                    SqlCommand cmd = new SqlCommand(sorgu, con);

                    cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@tur", cmbTur.Text);
                    cmd.Parameters.AddWithValue("@sure", txtSure.Text);
                    cmd.Parameters.AddWithValue("@yon", txtYonetmen.Text);
                    cmd.Parameters.AddWithValue("@oyun", txtOyuncular.Text);
                    cmd.Parameters.AddWithValue("@ozet", txtOzet.Text);
                    cmd.Parameters.AddWithValue("@puan", txtPuan.Text);
                    cmd.Parameters.AddWithValue("@resim", txtResimYolu.Text);
                    cmd.Parameters.AddWithValue("@kat", cmbKategori.Text);
                    cmd.Parameters.AddWithValue("@fiyat", txtFiyat.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("İçerik Başarıyla Eklendi!");
                    FilmleriListele(); FormuTemizle();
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
                    string sorgu = "UPDATE Filmler SET Ad=@ad, Tur=@tur, Sure=@sure, Yonetmen=@yon, Oyuncular=@oyun, Ozet=@ozet, Puan=@puan, ResimYolu=@resim, Kategori=@kat, Fiyat=@fiyat WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@tur", cmbTur.Text);
                    cmd.Parameters.AddWithValue("@sure", txtSure.Text);
                    cmd.Parameters.AddWithValue("@yon", txtYonetmen.Text);
                    cmd.Parameters.AddWithValue("@oyun", txtOyuncular.Text);
                    cmd.Parameters.AddWithValue("@ozet", txtOzet.Text);
                    cmd.Parameters.AddWithValue("@puan", txtPuan.Text);
                    cmd.Parameters.AddWithValue("@resim", txtResimYolu.Text);
                    cmd.Parameters.AddWithValue("@kat", cmbKategori.Text);
                    cmd.Parameters.AddWithValue("@fiyat", txtFiyat.Text);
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
                    new SqlCommand("DELETE FROM Filmler WHERE Id=" + secilenFilmId, con).ExecuteNonQuery();
                    FilmleriListele(); FormuTemizle();
                }
            }
        }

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
                    }
                }
            }
        }

        private void FormuTemizle()
        {
            secilenFilmId = 0; txtAd.Clear(); txtSure.Clear(); txtYonetmen.Clear(); txtOyuncular.Clear(); txtOzet.Clear(); txtPuan.Clear(); txtResimYolu.Clear(); pbResimOnizleme.Image = null;
        }

        // --- SQL İŞLEMLERİ (KULLANICI) ---
        private void KullanicilariListele()
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, AdSoyad, Email, Telefon, Cinsiyet, KimlikNo FROM Kullanicilar", con);
                    System.Data.DataTable dt = new System.Data.DataTable();
                    da.Fill(dt);
                    dgvKullanicilar.DataSource = dt;
                }
            }
            catch { }
        }

        private void BtnKullaniciSil_Click(object sender, EventArgs e)
        {
            if (secilenKullaniciId == 0) { MessageBox.Show("Lütfen listeden bir kullanıcı seçiniz."); return; }

            if (MessageBox.Show("Bu kullanıcıyı ve tüm verilerini silmek üzeresiniz. Emin misiniz?", "Kritik İşlem", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = Veritabani.BaglantiGetir())
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Kullanicilar WHERE Id=@id", con);
                        cmd.Parameters.AddWithValue("@id", secilenKullaniciId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Kullanıcı sistemden kaldırıldı.");
                        KullanicilariListele();
                        secilenKullaniciId = 0;
                    }
                }
                catch (Exception ex) { MessageBox.Show("Silme hatası: " + ex.Message); }
            }
        }
    }
}