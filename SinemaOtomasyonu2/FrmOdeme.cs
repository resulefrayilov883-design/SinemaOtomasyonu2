using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SinemaOtomasyonu2
{
    public class FrmOdeme : Form
    {
        private string _tutar;

        // UI Nesneleri
        Panel pnlKutu;
        TextBox txtKartNo, txtAdSoyad, txtAy, txtYil, txtCvv;
        CheckBox chkKaydet;
        Button btnOde, btnKapat;

        public FrmOdeme(string tutar)
        {
            _tutar = tutar;

            // --- TAM EKRAN AYARLARI ---
            this.Text = "Güvenli Ödeme";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(20, 20, 25);
            this.Opacity = 0.95;

            ArayuzuKur();
        }

        private void ArayuzuKur()
        {
            // 1. KAPATMA BUTONU
            btnKapat = new Button
            {
                Text = "X",
                Size = new Size(50, 50),
                Location = new Point(Screen.PrimaryScreen.Bounds.Width - 60, 20),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatAppearance.MouseOverBackColor = Color.Red;
            btnKapat.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnKapat);

            // 2. ÖDEME KUTUSU
            pnlKutu = new Panel { Size = new Size(500, 600), BackColor = Color.White, Padding = new Padding(30) };
            pnlKutu.Location = new Point((Screen.PrimaryScreen.Bounds.Width - pnlKutu.Width) / 2, (Screen.PrimaryScreen.Bounds.Height - pnlKutu.Height) / 2);
            this.Controls.Add(pnlKutu);

            // Başlık
            Label lblBaslik = new Label { Text = "ÖDEME BİLGİLERİ", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(30, 30, 35), Location = new Point(130, 30), AutoSize = true };
            pnlKutu.Controls.Add(lblBaslik);

            // Tutar
            Label lblTutar = new Label { Text = "Toplam Tutar: " + _tutar, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.Green, Location = new Point(140, 70), AutoSize = true };
            pnlKutu.Controls.Add(lblTutar);

            int y = 130;

            // Kart Sahibi
            pnlKutu.Controls.Add(new Label { Text = "Kart Üzerindeki İsim Soyisim:", Location = new Point(50, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtAdSoyad = new TextBox { Location = new Point(50, y + 25), Size = new Size(400, 30), Font = new Font("Segoe UI", 12) };
            pnlKutu.Controls.Add(txtAdSoyad);

            y += 70;
            // Kart No
            pnlKutu.Controls.Add(new Label { Text = "Kart Numarası:", Location = new Point(50, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            txtKartNo = new TextBox { Location = new Point(50, y + 25), Size = new Size(400, 30), Font = new Font("Segoe UI", 12), MaxLength = 19 };
            PlaceholderEkle(txtKartNo, "0000 0000 0000 0000");
            pnlKutu.Controls.Add(txtKartNo);

            y += 70;
            // Son Kullanma ve Cvv
            pnlKutu.Controls.Add(new Label { Text = "Son Kullanma Tarihi:", Location = new Point(50, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            pnlKutu.Controls.Add(new Label { Text = "CVV:", Location = new Point(300, y), AutoSize = true, Font = new Font("Segoe UI", 10) });

            txtAy = new TextBox { Location = new Point(50, y + 25), Size = new Size(60, 30), MaxLength = 2, TextAlign = HorizontalAlignment.Center, Font = new Font("Segoe UI", 12) };
            PlaceholderEkle(txtAy, "Ay");
            pnlKutu.Controls.Add(txtAy);

            Label slash = new Label { Text = "/", Location = new Point(115, y + 25), AutoSize = true, Font = new Font("Segoe UI", 14) };
            pnlKutu.Controls.Add(slash);

            txtYil = new TextBox { Location = new Point(135, y + 25), Size = new Size(60, 30), MaxLength = 2, TextAlign = HorizontalAlignment.Center, Font = new Font("Segoe UI", 12) };
            PlaceholderEkle(txtYil, "Yıl");
            pnlKutu.Controls.Add(txtYil);

            txtCvv = new TextBox { Location = new Point(300, y + 25), Size = new Size(80, 30), MaxLength = 3, UseSystemPasswordChar = true, Font = new Font("Segoe UI", 12) };
            PlaceholderEkle(txtCvv, "***");
            pnlKutu.Controls.Add(txtCvv);

            y += 70;
            // Kaydet Checkbox
            chkKaydet = new CheckBox { Text = "Kart bilgilerimi sonraki alışverişlerim için kaydet", Location = new Point(50, y), Size = new Size(400, 30), Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            pnlKutu.Controls.Add(chkKaydet);

            y += 60;
            // Ödeme Butonu
            btnOde = new Button { Text = "GÜVENLİ ÖDEME YAP", Size = new Size(400, 55), Location = new Point(50, y), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand };
            btnOde.Click += BtnOde_Click;
            pnlKutu.Controls.Add(btnOde);
        }

        private void PlaceholderEkle(TextBox txt, string yerTutucuMetin)
        {
            txt.Text = yerTutucuMetin;
            txt.ForeColor = Color.Silver;
            txt.Enter += (s, e) => { if (txt.Text == yerTutucuMetin) { txt.Text = ""; txt.ForeColor = Color.Black; } };
            txt.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txt.Text)) { txt.Text = yerTutucuMetin; txt.ForeColor = Color.Silver; } };
        }

        private void BtnOde_Click(object sender, EventArgs e)
        {
            bool kartBos = (txtKartNo.Text == "0000 0000 0000 0000" || string.IsNullOrWhiteSpace(txtKartNo.Text));
            bool cvvBos = (txtCvv.Text == "***" || string.IsNullOrWhiteSpace(txtCvv.Text));

            if (kartBos || cvvBos || txtAdSoyad.Text.Length < 3)
            {
                MessageBox.Show("Lütfen kart bilgilerini eksiksiz giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (chkKaydet.Checked)
            {
                try
                {
                    using (SqlConnection con = Veritabani.BaglantiGetir())
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("UPDATE Kullanicilar SET KartKayitli = 1 WHERE Id = @id", con);
                        cmd.Parameters.AddWithValue("@id", FrmAnaSayfa.AktifKullaniciID);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch { }
            }

            // --- KRİTİK NOKTA: BURASI ANA FORMA "BAŞARILI" SİNYALİ VERİR ---
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (pnlKutu != null) pnlKutu.Location = new Point((this.Width - pnlKutu.Width) / 2, (this.Height - pnlKutu.Height) / 2);
            if (btnKapat != null) btnKapat.Location = new Point(this.Width - 60, 20);
        }
    }
}