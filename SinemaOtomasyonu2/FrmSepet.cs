using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SinemaOtomasyonu2
{
    public partial class FrmSepet : Form
    {
        DataGridView dgvSepet;
        Label lblToplam;
        Button btnSatinAl, btnKaldir, btnGeri;
        Panel pnlMerkez;

        // Renkler
        Color clrZemin = Color.FromArgb(245, 245, 247); // Açık Gri
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrKirmizi = Color.FromArgb(220, 53, 69);
        Color clrYesil = Color.FromArgb(40, 167, 69);

        public FrmSepet()
        {
            this.Text = "Sepetim";
            // 1. TAM EKRAN AYARLARI
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrZemin;

            ArayuzuKur();
            ListeyiDoldur();
        }

        private void ArayuzuKur()
        {
            // --- HEADER (ÜST ÇUBUK) ---
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            this.Controls.Add(pnlHeader);

            // 2. GERİ DÖN BUTONU
            btnGeri = new Button { Text = "⬅", ForeColor = clrMor, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 24, FontStyle.Bold), Size = new Size(60, 60), Location = new Point(20, 10), Cursor = Cursors.Hand };
            btnGeri.FlatAppearance.BorderSize = 0;
            btnGeri.Click += (s, e) => this.Close(); // Sayfayı kapatır, geriye döner
            pnlHeader.Controls.Add(btnGeri);

            Label lblBaslik = new Label { Text = "SEPETİM", Location = new Point(100, 25), Font = new Font("Segoe UI", 20, FontStyle.Bold), AutoSize = true, ForeColor = clrMor };
            pnlHeader.Controls.Add(lblBaslik);

            // --- MERKEZ KUTU (FORM ORTASI) ---
            pnlMerkez = new Panel { Size = new Size(900, 600), BackColor = Color.White, Padding = new Padding(30) };
            // Ekranın tam ortasına konumlandır
            pnlMerkez.Location = new Point((Screen.PrimaryScreen.Bounds.Width - pnlMerkez.Width) / 2, (Screen.PrimaryScreen.Bounds.Height - pnlMerkez.Height) / 2 + 40);
            pnlMerkez.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlMerkez.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
            this.Controls.Add(pnlMerkez);

            // TABLO
            dgvSepet = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 400,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.None,
                RowTemplate = { Height = 50 }, // Satır yüksekliği
                ColumnHeadersHeight = 50
            };
            dgvSepet.Columns.Add("Film", "Film Adı");
            dgvSepet.Columns.Add("Fiyat", "Fiyat");

            // Tablo Tasarımı
            dgvSepet.DefaultCellStyle.Font = new Font("Segoe UI", 12);
            dgvSepet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvSepet.EnableHeadersVisualStyles = false;
            dgvSepet.ColumnHeadersDefaultCellStyle.BackColor = clrMor;
            dgvSepet.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            pnlMerkez.Controls.Add(dgvSepet);

            // ALT KISIM (BUTONLAR)
            Panel pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 100, BackColor = Color.White };
            pnlMerkez.Controls.Add(pnlAlt);

            btnKaldir = new Button { Text = "Seçileni Kaldır 🗑", Size = new Size(200, 50), Location = new Point(0, 25), BackColor = clrKirmizi, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKaldir.Click += (s, e) => UrunuSil();
            pnlAlt.Controls.Add(btnKaldir);

            lblToplam = new Label { Text = "Toplam: 0 TL", Location = new Point(350, 35), Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, ForeColor = Color.Black };
            pnlAlt.Controls.Add(lblToplam);

            btnSatinAl = new Button { Text = "SATIN AL VE KOLTUK SEÇ 🎫", Size = new Size(300, 60), Location = new Point(pnlMerkez.Width - 330, 20), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSatinAl.Click += BtnSatinAl_Click;
            pnlAlt.Controls.Add(btnSatinAl);
        }

        private void ListeyiDoldur()
        {
            dgvSepet.Rows.Clear();
            decimal toplam = 0;
            foreach (var item in Sepet.MevcutUrunler)
            {
                dgvSepet.Rows.Add(item.FilmAdi, item.Fiyat);
                // Fiyattan " TL" ibaresini atıp sayıya çeviriyoruz
                decimal fiyat = 0;
                string temizFiyat = item.Fiyat.Replace(" TL", "").Replace("Bilet: ", "").Trim();
                decimal.TryParse(temizFiyat, out fiyat);
                toplam += fiyat;
            }
            lblToplam.Text = "Toplam: " + toplam + " TL";
        }

        private void UrunuSil()
        {
            if (dgvSepet.SelectedRows.Count > 0)
            {
                int index = dgvSepet.SelectedRows[0].Index;
                Sepet.Sil(index);
                ListeyiDoldur();
            }
            else { MessageBox.Show("Lütfen silinecek bir film seçin."); }
        }

        // --- SATIN ALMA VE KURAL KONTROLÜ ---
        private void BtnSatinAl_Click(object sender, EventArgs e)
        {
            if (Sepet.MevcutUrunler.Count == 0) { MessageBox.Show("Sepetiniz boş."); return; }
            if (dgvSepet.SelectedRows.Count == 0) { MessageBox.Show("Lütfen koltuk seçimi yapmak istediğiniz filmi listeden seçiniz."); return; }

            // Giriş Kontrolü (Admin veya Normal)
            if (FrmAnaSayfa.AktifKullaniciID == 0 && !FrmAnaSayfa.IsAdmin)
            {
                MessageBox.Show("Lütfen önce giriş yapınız.");
                this.Hide();
                new FrmGiris().ShowDialog();
                this.Close();
                return;
            }

            // --- ADMIN İSE DİREKT GEÇ ---
            if (FrmAnaSayfa.IsAdmin)
            {
                PerdeyeGit();
                return;
            }

            // --- NORMAL KULLANICI İSE KURALLARI KONTROL ET ---
            if (ProfilKurallariniKarsiliyorMu(FrmAnaSayfa.AktifKullaniciID))
            {
                PerdeyeGit();
            }
            else
            {
                DialogResult cvp = MessageBox.Show("Bilet alabilmek için profilinizde Cinsiyet, Doğum Tarihi ve T.C. Kimlik No bilgilerinin eksiksiz olması gerekmektedir.\n\nBilgilerinizi şimdi tamamlamak ister misiniz?", "Eksik Profil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cvp == DialogResult.Yes)
                {
                    this.Hide();
                    new FrmHesabim().ShowDialog();
                    this.Show();
                }
            }
        }

        private void PerdeyeGit()
        {
            // Seçili filmi al
            string seciliFilm = dgvSepet.SelectedRows[0].Cells[0].Value.ToString();

            this.Hide();
            FrmKoltuk koltukFormu = new FrmKoltuk();
            koltukFormu.FilmAdi = seciliFilm;
            koltukFormu.ShowDialog();

            // İstersen satın alınan ürünü listeden silebilirsin:
            // int index = dgvSepet.SelectedRows[0].Index;
            // Sepet.Sil(index);

            this.Close();
        }

        private bool ProfilKurallariniKarsiliyorMu(int userId)
        {
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = "SELECT Cinsiyet, DogumTarihi, KimlikNo FROM Kullanicilar WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@id", userId);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        string c = dr["Cinsiyet"] != DBNull.Value ? dr["Cinsiyet"].ToString() : "";
                        string d = dr["DogumTarihi"] != DBNull.Value ? dr["DogumTarihi"].ToString() : "";
                        string t = dr["KimlikNo"] != DBNull.Value ? dr["KimlikNo"].ToString() : "";

                        // Üçü de dolu olmalı
                        if (!string.IsNullOrWhiteSpace(c) && !string.IsNullOrWhiteSpace(d) && !string.IsNullOrWhiteSpace(t))
                        {
                            return true;
                        }
                    }
                }
            }
            catch { return false; }
            return false;
        }

        // Ekran boyutu değişirse ortalamayı koru
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (pnlMerkez != null)
                pnlMerkez.Location = new Point((this.Width - pnlMerkez.Width) / 2, (this.Height - pnlMerkez.Height) / 2 + 40);
        }
    }
}