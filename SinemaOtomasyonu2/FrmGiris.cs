using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SinemaOtomasyonu2
{
    public partial class FrmGiris : Form
    {
        // Renkler
        Color clrMor = Color.FromArgb(119, 29, 166);
        Color clrGri = Color.FromArgb(245, 245, 247);
        Color clrKoyu = Color.FromArgb(40, 40, 40);

        Panel pnlLoginKutusu;

        public FrmGiris()
        {
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Giriş Yap - Bilet Matik";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            // ORTA PANEL
            pnlLoginKutusu = new Panel();
            pnlLoginKutusu.Size = new Size(450, 650);
            pnlLoginKutusu.BackColor = Color.White;
            pnlLoginKutusu.Location = new Point((Screen.PrimaryScreen.Bounds.Width - 450) / 2, (Screen.PrimaryScreen.Bounds.Height - 650) / 2);
            pnlLoginKutusu.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, pnlLoginKutusu.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);

            this.Controls.Add(pnlLoginKutusu);
            this.Resize += (s, e) => {
                pnlLoginKutusu.Location = new Point((this.Width - pnlLoginKutusu.Width) / 2, (this.Height - pnlLoginKutusu.Height) / 2);
            };

            Label lblBaslik = new Label { Text = "GİRİŞ YAP", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = clrMor, AutoSize = true };
            lblBaslik.Location = new Point((pnlLoginKutusu.Width - lblBaslik.PreferredWidth) / 2 - 30, 50);
            pnlLoginKutusu.Controls.Add(lblBaslik);

            Label lblUser = new Label { Text = "E-Posta veya Kullanıcı Adı", Location = new Point(50, 140), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = clrKoyu };
            TextBox txtUser = new TextBox { Location = new Point(50, 170), Size = new Size(350, 35), Font = new Font("Segoe UI", 12), BackColor = clrGri, BorderStyle = BorderStyle.FixedSingle };
            pnlLoginKutusu.Controls.Add(lblUser);
            pnlLoginKutusu.Controls.Add(txtUser);

            Label lblPass = new Label { Text = "Şifre", Location = new Point(50, 230), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = clrKoyu };
            TextBox txtPass = new TextBox { Location = new Point(50, 260), Size = new Size(350, 35), Font = new Font("Segoe UI", 12), BackColor = clrGri, BorderStyle = BorderStyle.FixedSingle, PasswordChar = '●' };
            pnlLoginKutusu.Controls.Add(lblPass);
            pnlLoginKutusu.Controls.Add(txtPass);

            Button btnGiris = new Button { Text = "GİRİŞ YAP", Location = new Point(50, 330), Size = new Size(350, 50), BackColor = clrMor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += (s, e) => GirisYap(txtUser.Text, txtPass.Text);
            pnlLoginKutusu.Controls.Add(btnGiris);

            Label lblVeya = new Label { Text = "- VEYA -", Location = new Point(195, 400), AutoSize = true, ForeColor = Color.Gray };
            pnlLoginKutusu.Controls.Add(lblVeya);

            Button btnGoogle = new Button { Text = "Google ile Devam Et", Location = new Point(50, 440), Size = new Size(350, 50), BackColor = Color.White, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 60, 0) };
            btnGoogle.Paint += (s, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; Font gFont = new Font("Arial", 18, FontStyle.Bold); e.Graphics.DrawString("G", gFont, Brushes.Blue, 70, 10); };
            btnGoogle.Click += (s, e) => GoogleSimulasyonu();
            pnlLoginKutusu.Controls.Add(btnGoogle);

            Label lblKayit = new Label { Text = "Hesabın yok mu? Hemen Kayıt Ol", Location = new Point(110, 550), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Underline), ForeColor = clrMor, Cursor = Cursors.Hand };
            lblKayit.Click += (s, e) => { this.Hide(); new FrmKayit().ShowDialog(); this.Close(); };
            pnlLoginKutusu.Controls.Add(lblKayit);
        }

        private void GirisYap(string user, string pass)
        {
            // --- 1. ADMİN KONTROLÜ (ÖZEL) ---
            if (user == "admin" && pass == "1234")
            {
                MessageBox.Show("Yönetici girişi başarılı! Hoş geldin Patron.", "Admin Paneli", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Admin olduğunu Ana Sayfaya bildiriyoruz
                FrmAnaSayfa.IsAdmin = true;
                FrmAnaSayfa.AktifKullaniciID = -1; // Admin için özel ID (Çakışmasın)
                FrmAnaSayfa.AktifKullaniciAd = "Yönetici";

                // Ana sayfayı bul ve güncelle
                FrmAnaSayfa anaSayfa = (FrmAnaSayfa)Application.OpenForms["FrmAnaSayfa"];
                if (anaSayfa != null)
                {
                    anaSayfa.ButonlariGuncelle();
                }

                this.Close(); // Giriş formunu kapat
                return;
            }

            // --- 2. NORMAL KULLANICI KONTROLÜ ---
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass)) { MessageBox.Show("Bilgileri doldurun."); return; }
            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sorgu = "SELECT * FROM Kullanicilar WHERE (Email=@user OR KullaniciAdi=@user) AND Sifre=@pass";
                    SqlCommand cmd = new SqlCommand(sorgu, con);
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@pass", pass);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        // 1. Bilgileri Statik Değişkenlere Ata
                        FrmAnaSayfa.AktifKullaniciID = Convert.ToInt32(dr["Id"]);
                        FrmAnaSayfa.AktifKullaniciAd = dr["AdSoyad"].ToString();
                        FrmAnaSayfa.IsAdmin = false; // Normal kullanıcı olduğunu belirt

                        // 2. AÇIK OLAN ANA SAYFAYI BUL VE GÜNCELLE
                        FrmAnaSayfa anaSayfa = (FrmAnaSayfa)Application.OpenForms["FrmAnaSayfa"];
                        if (anaSayfa != null)
                        {
                            anaSayfa.ButonlariGuncelle();
                        }

                        MessageBox.Show("Giriş Başarılı! Hoşgeldin " + FrmAnaSayfa.AktifKullaniciAd);
                        this.Close(); // Formu kapat
                    }
                    else { MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!"); }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void GoogleSimulasyonu()
        {
            string[] hesaplar = { "ali.yilmaz@gmail.com", "ayse_kaya88@gmail.com" };
            Random rnd = new Random();
            string secilenHesap = hesaplar[rnd.Next(hesaplar.Length)];
            if (MessageBox.Show($"Google Hesabı: \n{secilenHesap}\nDevam edilsin mi?", "Google", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Hide();
                FrmKayit kayitFormu = new FrmKayit();
                kayitFormu.OtomatikMailDoldur(secilenHesap);
                kayitFormu.ShowDialog();
                this.Close();
            }
        }
    }
}