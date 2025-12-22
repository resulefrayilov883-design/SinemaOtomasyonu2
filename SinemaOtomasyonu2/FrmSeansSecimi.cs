using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace SinemaOtomasyonu2
{
    public partial class FrmSeansSecimi : Form
    {
        // Gelen Veri
        public string FilmAdi { get; set; }

        // Seçim Değişkenleri
        private int _secilenSeansId = 0;
        private string _secilenTarih = "";
        // --- YENİ EKLENEN DEĞİŞKENLER ---
        private string _secilenSaat = "";
        private string _secilenSalon = "";

        // Renkler
        Color clrMor = Color.FromArgb(129, 36, 169);
        Color clrGriYazi = Color.Gray;
        Color clrAcikZemin = Color.FromArgb(248, 248, 248);

        // Kontroller
        Panel pnlOrta; // Tüm içeriği ortalamak için taşıyıcı panel
        ComboBox cmbSehir, cmbMekan;
        FlowLayoutPanel pnlTarihler;
        FlowLayoutPanel pnlSeansListesi;
        Button btnOnayla;

        public FrmSeansSecimi(string filmAdi)
        {
            FilmAdi = filmAdi;
            InitializeComponent();

            // FORM AYARLARI (TAM EKRAN)
            this.Text = "Salon ve Seans Seçimi";
            this.WindowState = FormWindowState.Maximized; // Tam ekran yap
            this.BackColor = Color.White;

            ArayuzuKur();
            VerileriYukle();
        }

        private void ArayuzuKur()
        {
            // --- TAŞIYICI PANEL (ORTALAMAK İÇİN) ---
            pnlOrta = new Panel();
            pnlOrta.Size = new Size(1000, 700); // İçerik boyutu
            pnlOrta.BackColor = Color.White;
            // Formun ortasına yerleşmesi için Resize olayında hesap yapacağız
            this.Controls.Add(pnlOrta);


            // --- 1. ÜST BAŞLIK ALANI ---
            Label lblBaslik = new Label { Text = "Salon ve Seans Seçimi", Font = new Font("Segoe UI", 20, FontStyle.Bold), Location = new Point(20, 10), AutoSize = true };
            Label lblAltBaslik = new Label { Text = FilmAdi + " filmi için bilet satın almak üzeresiniz.", Font = new Font("Segoe UI", 11), ForeColor = clrGriYazi, Location = new Point(22, 50), AutoSize = true };

            // Sağ üstteki yaş ikonları
            Panel pnlIcons = new Panel { Size = new Size(150, 40), Location = new Point(pnlOrta.Width - 170, 20), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            pnlIcons.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawEllipse(new Pen(Color.Black, 2), 0, 0, 35, 35);
                e.Graphics.DrawString("16+", new Font("Arial", 10, FontStyle.Bold), Brushes.Black, 5, 10);
                e.Graphics.DrawEllipse(new Pen(Color.Black, 2), 45, 0, 35, 35);
                e.Graphics.FillRectangle(Brushes.Black, 95, 16, 25, 4);
            };

            pnlOrta.Controls.Add(lblBaslik);
            pnlOrta.Controls.Add(lblAltBaslik);
            pnlOrta.Controls.Add(pnlIcons);

            // --- 2. FİLTRE ALANI (ŞEHİR - MEKAN) ---
            Panel pnlFiltre = new Panel { Location = new Point(20, 90), Size = new Size(960, 70), BackColor = Color.WhiteSmoke };

            Label lblSehir = new Label { Text = "ŞEHİR SEÇİNİZ", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(20, 10), AutoSize = true, ForeColor = Color.Gray };
            cmbSehir = new ComboBox { Location = new Point(20, 30), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) };
            cmbSehir.SelectedIndexChanged += CmbSehir_SelectedIndexChanged;

            Label lblMekan = new Label { Text = "SİNEMA / SALON SEÇİNİZ", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(280, 10), AutoSize = true, ForeColor = Color.Gray };
            cmbMekan = new ComboBox { Location = new Point(280, 30), Width = 350, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Enabled = false, Font = new Font("Segoe UI", 10) };
            cmbMekan.SelectedIndexChanged += CmbMekan_SelectedIndexChanged;

            pnlFiltre.Controls.Add(lblSehir); pnlFiltre.Controls.Add(cmbSehir);
            pnlFiltre.Controls.Add(lblMekan); pnlFiltre.Controls.Add(cmbMekan);
            pnlOrta.Controls.Add(pnlFiltre);

            // --- 3. TARİH ŞERİDİ (YATAY) ---
            pnlTarihler = new FlowLayoutPanel { Location = new Point(20, 180), Size = new Size(960, 60), FlowDirection = FlowDirection.LeftToRight };
            pnlOrta.Controls.Add(pnlTarihler);

            // --- 4. SEANS LİSTESİ (ORTA ALAN) ---
            pnlSeansListesi = new FlowLayoutPanel { Location = new Point(20, 250), Size = new Size(960, 350), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            pnlOrta.Controls.Add(pnlSeansListesi);

            // --- 5. ONAYLA BUTONU (GİZLİ BAŞLAR) ---
            btnOnayla = new Button
            {
                Text = "BİLET AL  >",
                Size = new Size(250, 60),
                Location = new Point(pnlOrta.Width - 270, 620), // Listenin altında
                BackColor = clrMor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false // BAŞLANGIÇTA GİZLİ!
            };
            btnOnayla.FlatAppearance.BorderSize = 0;
            btnOnayla.Click += BtnOnayla_Click;

            pnlOrta.Controls.Add(btnOnayla);
        }

        // --- ORTALAMA İŞLEMİ (RESIZE OLAYI) ---
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (pnlOrta != null)
            {
                pnlOrta.Location = new Point(
                    (this.ClientSize.Width - pnlOrta.Width) / 2,
                    (this.ClientSize.Height - pnlOrta.Height) / 2
                );
            }
        }

        // --- VERİTABANI İŞLEMLERİ ---
        private void VerileriYukle()
        {
            cmbSehir.Items.Clear();
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sql = "SELECT DISTINCT s.Sehir FROM Seanslar s JOIN Filmler f ON s.FilmId=f.Id WHERE f.Ad=@ad AND s.Tarih >= GETDATE()";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ad", FilmAdi);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read()) cmbSehir.Items.Add(dr["Sehir"].ToString());
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void CmbSehir_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbMekan.Items.Clear(); cmbMekan.Enabled = true; pnlTarihler.Controls.Clear(); pnlSeansListesi.Controls.Clear(); btnOnayla.Visible = false;
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sql = "SELECT DISTINCT s.Mekan FROM Seanslar s JOIN Filmler f ON s.FilmId=f.Id WHERE f.Ad=@ad AND s.Sehir=@sehir";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ad", FilmAdi);
                    cmd.Parameters.AddWithValue("@sehir", cmbSehir.Text);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read()) cmbMekan.Items.Add(dr["Mekan"].ToString());
                }
                if (cmbMekan.Items.Count > 0) cmbMekan.SelectedIndex = 0;
            }
            catch { }
        }

        private void CmbMekan_SelectedIndexChanged(object sender, EventArgs e)
        {
            TarihleriOlustur();
        }

        private void TarihleriOlustur()
        {
            pnlTarihler.Controls.Clear(); btnOnayla.Visible = false;
            List<DateTime> tarihler = new List<DateTime>();

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sql = "SELECT DISTINCT s.Tarih FROM Seanslar s JOIN Filmler f ON s.FilmId=f.Id WHERE f.Ad=@ad AND s.Sehir=@sehir AND s.Mekan=@mekan AND s.Tarih >= GETDATE() ORDER BY s.Tarih";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ad", FilmAdi);
                    cmd.Parameters.AddWithValue("@sehir", cmbSehir.Text);
                    cmd.Parameters.AddWithValue("@mekan", cmbMekan.Text);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read()) tarihler.Add(Convert.ToDateTime(dr["Tarih"]));
                }

                foreach (DateTime dt in tarihler)
                {
                    Label lblTarih = new Label
                    {
                        Text = dt.ToString("dd MMMM\ndddd"), // 21 Aralık Çarşamba
                        Font = new Font("Segoe UI", 10, FontStyle.Regular),
                        AutoSize = false,
                        Size = new Size(100, 50),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Cursor = Cursors.Hand,
                        Tag = dt.ToString("yyyy-MM-dd"),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    lblTarih.Click += TarihSecim_Click;
                    pnlTarihler.Controls.Add(lblTarih);
                }

                if (pnlTarihler.Controls.Count > 0)
                    TarihSecim_Click(pnlTarihler.Controls[0], EventArgs.Empty);
            }
            catch { }
        }

        private void TarihSecim_Click(object sender, EventArgs e)
        {
            Label tiklanan = (Label)sender;

            foreach (Control c in pnlTarihler.Controls)
            {
                c.ForeColor = Color.Black;
                c.BackColor = Color.White;
                c.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            }

            tiklanan.BackColor = clrMor; // Seçilince mor zemin
            tiklanan.ForeColor = Color.White; // Beyaz yazı
            tiklanan.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            _secilenTarih = tiklanan.Tag.ToString();

            SeanslariListele();
        }

        private void SeanslariListele()
        {
            pnlSeansListesi.Controls.Clear(); btnOnayla.Visible = false; // Seanslar değişince butonu gizle

            // Başlık
            Panel pnlBaslik = new Panel { Width = 920, Height = 50, BackColor = Color.FromArgb(245, 245, 245) };
            Label lblMekanAd = new Label { Text = "📍 " + cmbMekan.Text, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(10, 12), AutoSize = true };
            pnlBaslik.Controls.Add(lblMekanAd);
            pnlSeansListesi.Controls.Add(pnlBaslik);

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sql = "SELECT Id, Saat, SalonAdi FROM Seanslar WHERE FilmId=(SELECT TOP 1 Id FROM Filmler WHERE Ad=@ad) AND Sehir=@sehir AND Mekan=@mekan AND Tarih=@tarih ORDER BY SalonAdi, Saat";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ad", FilmAdi);
                    cmd.Parameters.AddWithValue("@sehir", cmbSehir.Text);
                    cmd.Parameters.AddWithValue("@mekan", cmbMekan.Text);
                    cmd.Parameters.AddWithValue("@tarih", _secilenTarih);

                    SqlDataReader dr = cmd.ExecuteReader();

                    string sonSalon = "";
                    FlowLayoutPanel pnlSaatler = null;

                    while (dr.Read())
                    {
                        string salon = dr["SalonAdi"].ToString();
                        string saat = dr["Saat"].ToString();
                        int seansId = Convert.ToInt32(dr["Id"]);

                        if (salon != sonSalon)
                        {
                            sonSalon = salon;
                            Panel pnlSatir = new Panel { Width = 920, Height = 60, Margin = new Padding(0, 5, 0, 0) };

                            Label lblSalon = new Label { Text = salon, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DarkSlateGray, Location = new Point(10, 20), AutoSize = true };
                            pnlSatir.Controls.Add(lblSalon);

                            pnlSaatler = new FlowLayoutPanel { Location = new Point(150, 5), Size = new Size(750, 50), FlowDirection = FlowDirection.LeftToRight };
                            pnlSatir.Controls.Add(pnlSaatler);

                            pnlSeansListesi.Controls.Add(pnlSatir);

                            // İnce çizgi
                            pnlSeansListesi.Controls.Add(new Panel { Width = 920, Height = 1, BackColor = Color.LightGray });
                        }

                        Button btnSaat = new Button
                        {
                            Text = saat,
                            Tag = seansId,
                            Width = 90,
                            Height = 40,
                            BackColor = Color.White,
                            FlatStyle = FlatStyle.Flat,
                            Font = new Font("Segoe UI", 11, FontStyle.Regular),
                            Cursor = Cursors.Hand
                        };

                        // --- GÜNCELLEME: Saat ve Salon bilgisini butona tıklayınca alıyoruz ---
                        btnSaat.Click += (s, e) =>
                        {
                            _secilenSeansId = (int)btnSaat.Tag;
                            _secilenSaat = saat;   // Saat verisi
                            _secilenSalon = salon; // Salon verisi

                            ResetButonRenkleri(pnlSeansListesi);
                            btnSaat.BackColor = clrMor;
                            btnSaat.ForeColor = Color.White;

                            btnOnayla.Visible = true;
                        };

                        pnlSaatler.Controls.Add(btnSaat);
                    }
                }
            }
            catch { }
        }

        private void ResetButonRenkleri(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn && btn.Text.Contains(":"))
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.Black;
                }
                if (c.HasChildren) ResetButonRenkleri(c);
            }
        }

        // --- GÜNCELLEME: Onaylama Butonu ile Veri Aktarımı ---
        private void BtnOnayla_Click(object sender, EventArgs e)
        {
            if (_secilenSeansId > 0)
            {
                this.Hide();

                // FrmKoltuk formunu film adı ile oluşturuyoruz
                FrmKoltuk koltukFormu = new FrmKoltuk(FilmAdi);

                // Verileri FrmKoltuk formuna aktarıyoruz
                koltukFormu.Tarih = _secilenTarih;
                koltukFormu.Saat = _secilenSaat;
                koltukFormu.Salon = _secilenSalon;
                koltukFormu.Mekan = cmbMekan.Text;

                koltukFormu.ShowDialog();
                this.Close();
            }
        }
    }
}