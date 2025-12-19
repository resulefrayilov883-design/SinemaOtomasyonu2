using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SinemaOtomasyonu2
{
    public partial class FrmKayit : Form
    {
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrGri = Color.FromArgb(245, 245, 247);
        Color clrKoyu = Color.FromArgb(40, 40, 40);

        Panel pnlKutu;
        TextBox txtAdSoyad, txtKullaniciAdi, txtEmail, txtSifre;
        MaskedTextBox txtTelefon;

        public FrmKayit()
        {
            // InitializeComponent(); // SİLİNDİ
            ArayuzuOlustur();
        }

        // Visual Studio hatası almamak için boş metot
        private void FrmKayit_Load(object sender, EventArgs e) { }

        public void OtomatikMailDoldur(string gelenMail)
        {
            if (txtEmail != null) { txtEmail.Text = gelenMail; txtEmail.Enabled = false; }
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Kayıt Ol - Bilet Matik";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            pnlKutu = new Panel();
            pnlKutu.Size = new Size(500, 750);
            pnlKutu.BackColor = Color.White;
            pnlKutu.Location = new Point((Screen.PrimaryScreen.Bounds.Width - 500) / 2, (Screen.PrimaryScreen.Bounds.Height - 750) / 2);
            pnlKutu.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlKutu.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
            this.Controls.Add(pnlKutu);
            this.Resize += (s, e) => { pnlKutu.Location = new Point((this.Width - pnlKutu.Width) / 2, (this.Height - pnlKutu.Height) / 2); };

            Label lblBaslik = new Label { Text = "KAYIT OL", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = clrMor, AutoSize = true, Location = new Point(170, 30) };
            pnlKutu.Controls.Add(lblBaslik);

            int y = 100;
            txtAdSoyad = AlanEkle("Ad Soyad", y, false);
            // --- ÖZELLİK 1: OTOMATİK BAŞ HARF BÜYÜTME ---
            txtAdSoyad.TextChanged += TxtAdSoyad_TextChanged;

            txtKullaniciAdi = AlanEkle("Kullanıcı Adı", y + 80, false);
            txtEmail = AlanEkle("E-Posta", y + 160, false);

            // --- ÖZELLİK 2: +90 TÜRK BAYRAKLI TELEFON ---
            TelefonAlaniOlustur(y + 240);

            txtSifre = AlanEkle("Şifre", y + 320, true);

            Button btnKayit = new Button { Text = "KAYDI TAMAMLA", Location = new Point(50, 550), Size = new Size(400, 55), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKayit.Click += (s, e) => KayitOl();
            pnlKutu.Controls.Add(btnKayit);

            Label lblGiris = new Label { Text = "Hesabın var mı? Giriş Yap", Location = new Point(160, 630), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Underline), ForeColor = clrMor, Cursor = Cursors.Hand };
            lblGiris.Click += (s, e) => { this.Hide(); new FrmGiris().ShowDialog(); this.Close(); };
            pnlKutu.Controls.Add(lblGiris);
        }

        // İSİM YAZARKEN BAŞ HARFLERİ BÜYÜTME
        private void TxtAdSoyad_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt == null) return;
            int selStart = txt.SelectionStart;
            txt.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt.Text.ToLower());
            txt.SelectionStart = selStart;
        }

        // TELEFON ALANI (+90 SABİT)
        private void TelefonAlaniOlustur(int y)
        {
            Label lbl = new Label { Text = "Telefon Numarası", Location = new Point(50, y), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = clrKoyu };
            pnlKutu.Controls.Add(lbl);

            Panel pnlTel = new Panel { Location = new Point(50, y + 30), Size = new Size(400, 35), BackColor = clrGri, BorderStyle = BorderStyle.FixedSingle };

            Label lblKod = new Label { Text = "🇹🇷 +90", Dock = DockStyle.Left, Width = 70, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.Black, BackColor = Color.LightGray };

            txtTelefon = new MaskedTextBox
            {
                Mask = "(999) 000-0000",
                BorderStyle = BorderStyle.None,
                BackColor = clrGri,
                Font = new Font("Segoe UI", 12),
                Location = new Point(80, 8),
                Width = 300
            };

            pnlTel.Controls.Add(txtTelefon);
            pnlTel.Controls.Add(lblKod);
            pnlKutu.Controls.Add(pnlTel);
        }

        private TextBox AlanEkle(string baslik, int y, bool isPass)
        {
            Label lbl = new Label { Text = baslik, Location = new Point(50, y), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = clrKoyu };
            TextBox txt = new TextBox { Location = new Point(50, y + 30), Size = new Size(400, 35), Font = new Font("Segoe UI", 12), BackColor = clrGri, BorderStyle = BorderStyle.FixedSingle };
            if (isPass) txt.PasswordChar = '●';
            pnlKutu.Controls.Add(lbl);
            pnlKutu.Controls.Add(txt);
            return txt;
        }

        private void KayitOl()
        {
            if (txtAdSoyad.Text == "" || txtKullaniciAdi.Text == "" || txtEmail.Text == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- ÖZELLİK 3: TELEFON DOLU MU? ---
            if (!txtTelefon.MaskFull)
            {
                MessageBox.Show("Lütfen telefon numarasını eksiksiz giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- ÖZELLİK 4: E-POSTA GEÇERLİ Mİ? ---
            string email = txtEmail.Text.Trim();
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.(com|net|org|tr)$"))
            {
                MessageBox.Show("Lütfen geçerli bir E-Posta adresi giriniz.\n(Örn: ornek@gmail.com, isim@hotmail.com)", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();

                    // --- ÖZELLİK 5: BENZERSİZ KULLANICI ADI ---
                    SqlCommand check = new SqlCommand("SELECT Count(*) FROM Kullanicilar WHERE Email=@mail OR KullaniciAdi=@user", con);
                    check.Parameters.AddWithValue("@mail", email);
                    check.Parameters.AddWithValue("@user", txtKullaniciAdi.Text);

                    int kayitSayisi = (int)check.ExecuteScalar();
                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show("Bu E-Posta veya Kullanıcı Adı zaten sistemde kayıtlı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // KAYIT (Telefonu +90 ekleyerek)
                    string tamTelefon = "+90 " + txtTelefon.Text;

                    string sql = "INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Email, Sifre, Telefon) VALUES (@ad, @user, @mail, @pass, @tel)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                    cmd.Parameters.AddWithValue("@user", txtKullaniciAdi.Text);
                    cmd.Parameters.AddWithValue("@mail", email);
                    cmd.Parameters.AddWithValue("@pass", txtSifre.Text);
                    cmd.Parameters.AddWithValue("@tel", tamTelefon);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Kayıt Başarıyla Tamamlandı! Giriş yapabilirsiniz.", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    new FrmGiris().ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Hatası: " + ex.Message);
            }
        }
    }
}