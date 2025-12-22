using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;

namespace SinemaOtomasyonu2
{
    // Sepet verilerini hem DB'ye yazan hem de DB'den okuyan statik sınıf
    public static class Sepet
    {
        // Sepet listesini FrmSepet'te kullanmak için küçük bir model
        public class SepetElemani
        {
            public string FilmAdi { get; set; }
            public string Fiyat { get; set; }
        }

        // FrmSepet'in eski kodlarıyla uyumlu çalışması için bu listeyi tutuyoruz ama içini DB'den dolduracağız
        public static List<SepetElemani> MevcutUrunler
        {
            get
            {
                // Her çağrıldığında veritabanından taze veri çeker
                return VeritabanindanListeyiGetir();
            }
        }

        // 1. SEPETE EKLEME (SQL INSERT)
        public static bool Ekle(string filmAdi, string fiyat)
        {
            int userId = FrmAnaSayfa.AktifKullaniciID;

            // Admin ise test ID'si kullanalım
            if (userId == 0 && FrmAnaSayfa.IsAdmin) userId = 9999;

            if (userId == 0)
            {
                MessageBox.Show("Sistem hatası: Giriş yapılmamış görünüyor. Lütfen tekrar giriş yapın.");
                return false;
            }

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sql = "INSERT INTO Sepet (KullaniciId, FilmAdi, Fiyat) VALUES (@uid, @film, @fiyat)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@film", filmAdi);
                    cmd.Parameters.AddWithValue("@fiyat", fiyat);

                    int sonuc = cmd.ExecuteNonQuery();
                    return sonuc > 0; // Kayıt başarılıysa true döner
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına kayıt yapılamadı: " + ex.Message);
                return false;
            }
        }

        // 2. SEPETTEN SİLME (SQL DELETE)
        public static void Sil(int indexVeyaId)
        {
            // Not: FrmSepet'teki silme butonu index gönderiyor olabilir, 
            // ama biz DB'den ID ile silmeliyiz. FrmSepet kodunu buna göre ayarlamıştık.
            // Eğer FrmSepet eski usul index gönderiyorsa burada bir çeviri yapmamız gerekebilir.
            // Ancak en temizi ID ile silmektir.

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sql = "DELETE FROM Sepet WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", indexVeyaId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        // 3. LİSTELEME (SQL SELECT)
        public static DataTable Listele()
        {
            DataTable dt = new DataTable();
            int userId = FrmAnaSayfa.AktifKullaniciID;
            if (userId == 0 && FrmAnaSayfa.IsAdmin) userId = 9999;

            if (userId == 0) return dt;

            try
            {
                using (SqlConnection con = Veritabani.BaglantiGetir())
                {
                    con.Open();
                    string sql = "SELECT Id, FilmAdi, Fiyat FROM Sepet WHERE KullaniciId = @uid ORDER BY EklenmeTarihi DESC";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@uid", userId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch { }
            return dt;
        }

        // Eski kodlarla uyumluluk için yardımcı metod
        private static List<SepetElemani> VeritabanindanListeyiGetir()
        {
            List<SepetElemani> liste = new List<SepetElemani>();
            DataTable dt = Listele();
            foreach (DataRow row in dt.Rows)
            {
                liste.Add(new SepetElemani
                {
                    FilmAdi = row["FilmAdi"].ToString(),
                    Fiyat = row["Fiyat"].ToString()
                });
            }
            return liste;
        }
    }
}