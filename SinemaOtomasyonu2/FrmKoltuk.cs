using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;       // SQL için şart
using System.Collections.Generic;  // Listeler için şart

namespace SinemaOtomasyonu2   // <-- HATA BURADAYDI, DÜZELTİLDİ
{
    public class FrmKoltuk : Form
    {
        private string _filmAdi;
        private string _detayBilgi; // Örn: "Avcılar - 15:15"

        // Seçilen koltukları hafızada tutan liste
        private List<string> secilenKoltuklar = new List<string>();

        private Label lblFiyat;
        private TextBox txtMusteri;
        private int birimFiyat = 150; // Bilet Başı Fiyat

        public FrmKoltuk(string filmAdi, string detayBilgi)
        {
            _filmAdi = filmAdi;
            _detayBilgi = detayBilgi;

            this.Text = "BİLETİVA - Koltuk Seçimi";
            this.Size = new Size(800, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            ArayuzuKur();
            DoluKoltuklariBoya();
        }

        private void ArayuzuKur()
        {
            // 1. BAŞLIKLAR
            Label lblBaslik = new Label() { Text = _filmAdi, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Purple, Location = new Point(20, 10), AutoSize = true };
            this.Controls.Add(lblBaslik);

            Label lblDetay = new Label() { Text = _detayBilgi, Font = new Font("Segoe UI", 11), ForeColor = Color.Gray, Location = new Point(22, 45), AutoSize = true };
            this.Controls.Add(lblDetay);

            // 2. PERDE
            Label lblPerde = new Label() { Text = "P  E  R  D  E", Size = new Size(500, 40), BackColor = Color.DarkRed, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(150, 90) };
            this.Controls.Add(lblPerde);

            // 3. KOLTUKLARIN DİZİLMESİ
            int x = 150, y = 160;
            for (int sira = 0; sira < 5; sira++)
            {
                for (int no = 0; no < 8; no++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(50, 50);
                    btn.BackColor = Color.LightGreen; // Varsayılan Boş
                    btn.FlatStyle = FlatStyle.Flat;

                    // Koltuk İsimleri (A1, A2, B1...)
                    string koltukNo = ((char)('A' + sira)).ToString() + (no + 1);
                    btn.Text = koltukNo;
                    btn.Name = koltukNo; // Kodla bulmak için isim veriyoruz

                    btn.Left = x + (no * 60);
                    btn.Top = y + (sira * 60);

                    // Tıklama Olayı
                    btn.Click += KoltukTikla;

                    this.Controls.Add(btn);
                }
            }

            // 4. ALT PANEL (Fiyat ve Satın Al)
            Panel pnlAlt = new Panel() { Dock = DockStyle.Bottom, Height = 100, BackColor = Color.WhiteSmoke };
            this.Controls.Add(pnlAlt);

            // Fiyat Etiketi
            lblFiyat = new Label() { Text = "0 Bilet | 0 TL", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Purple, Location = new Point(20, 25), AutoSize = true };
            pnlAlt.Controls.Add(lblFiyat);

            // İsim Girişi
            Label lblAd = new Label() { Text = "Müşteri Adı:", Location = new Point(25, 65), AutoSize = true };
            pnlAlt.Controls.Add(lblAd);

            txtMusteri = new TextBox() { Location = new Point(100, 62), Size = new Size(180, 25) };
            pnlAlt.Controls.Add(txtMusteri);

            // Satın Al Butonu
            Button btnAl = new Button() { Text = "SATIN AL", Size = new Size(150, 50), BackColor = Color.Purple, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(600, 25), Cursor = Cursors.Hand };
            btnAl.Click += SatinAl;
            pnlAlt.Controls.Add(btnAl);
            // FrmKoltuk.cs içinde, ArayuzuKur() metodunun EN ALTINA ekle:

            // Eğer kullanıcı giriş yapmışsa, ismini kutuya otomatik doldur ve kutuyu kilitle
            if (Oturum.GirisYapildiMi)
            {
                txtMusteri.Text = Oturum.AdSoyad;
                txtMusteri.Enabled = false; // Değiştiremesin, çünkü hesaba işlenecek
            }
        }

        // --- KOLTUK TIKLAMA MANTIĞI ---
        private void KoltukTikla(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Eğer koltuk kırmızıysa (Doluysa) işlem yapma
            if (btn.BackColor == Color.Red) return;

            if (btn.BackColor == Color.LightGreen)
            {
                // Boşsa -> Seç (Turuncu yap)
                btn.BackColor = Color.Orange;
                secilenKoltuklar.Add(btn.Text); // Listeye ekle
            }
            else
            {
                // Seçiliyse -> İptal et (Yeşil yap)
                btn.BackColor = Color.LightGreen;
                secilenKoltuklar.Remove(btn.Text); // Listeden çıkar
            }

            // Fiyatı anlık güncelle
            lblFiyat.Text = $"{secilenKoltuklar.Count} Bilet | {secilenKoltuklar.Count * birimFiyat} TL";
        }

        // --- DOLU KOLTUKLARI ÇEKME (DATABASE) ---
        private void DoluKoltuklariBoya()
        {
            // ARTIK BURASI HATA VERMEYECEK:
            using (SqlConnection baglanti = Veritabani.BaglantiGetir())
            {
                SqlCommand komut = new SqlCommand("SELECT KoltukNo FROM Biletler", baglanti);
                try
                {
                    SqlDataReader oku = komut.ExecuteReader();
                    while (oku.Read())
                    {
                        // Veritabanındaki koltuğu bul ve Kırmızı yap
                        Control[] c = this.Controls.Find(oku["KoltukNo"].ToString(), true);
                        if (c.Length > 0) { c[0].BackColor = Color.Red; c[0].Enabled = false; }
                    }
                }
                catch { }
            }
        }

        // --- SATIN ALMA İŞLEMİ ---
        private void SatinAl(object sender, EventArgs e)
        {
            // Kontroller
            if (secilenKoltuklar.Count == 0) { MessageBox.Show("Lütfen en az bir koltuk seçin."); return; }
            if (txtMusteri.Text == "") { MessageBox.Show("Lütfen müşteri adını girin."); return; }

            using (SqlConnection baglanti = Veritabani.BaglantiGetir())
            {
                // Seçilen her koltuk için kayıt oluştur
                foreach (string koltuk in secilenKoltuklar)
                {
                    string sorgu = "INSERT INTO Biletler (KoltukNo, AdSoyad, Fiyat) VALUES (@k, @a, @f)";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@k", koltuk);
                    komut.Parameters.AddWithValue("@a", txtMusteri.Text);
                    komut.Parameters.AddWithValue("@f", birimFiyat);
                    komut.ExecuteNonQuery();

                    // Ekrandaki rengini kalıcı Kırmızı yap
                    Control[] c = this.Controls.Find(koltuk, true);
                    if (c.Length > 0) { c[0].BackColor = Color.Red; c[0].Enabled = false; }
                }
            }

            MessageBox.Show($"Tebrikler! {secilenKoltuklar.Count} adet bilet başarıyla alındı.\nToplam Tutar: {secilenKoltuklar.Count * birimFiyat} TL");

            // Temizlik
            secilenKoltuklar.Clear();
            lblFiyat.Text = "0 Bilet | 0 TL";
            txtMusteri.Text = "";
        }
    }
}