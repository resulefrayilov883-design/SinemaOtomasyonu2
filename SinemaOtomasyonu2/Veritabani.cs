using System;
using System.Data.SqlClient;

namespace SinemaOtomasyonu2
{
    public class Veritabani
    {
        public static SqlConnection BaglantiGetir()
        {
            // Ekran görüntünde sunucu adın "LENOVO" olduğu için burayı düzelttik.
            string adres = @"Data Source=LENOVO;Initial Catalog=SinemaBiletOtomasyonu2;Integrated Security=True";

            SqlConnection baglanti = new SqlConnection(adres);

            // DİKKAT: baglanti.Open() satırını buradan kaldırdık. 
            // Çünkü FrmAnaSayfa içinde zaten bağlantıyı açıyoruz. 
            // İki kere açmaya çalışırsa program patlar.

            return baglanti;
        }
    }
}