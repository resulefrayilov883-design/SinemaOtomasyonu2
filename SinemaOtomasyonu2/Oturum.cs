using System;

namespace SinemaOtomasyonu2
{
    // Bu sınıf, program açıkken kimin giriş yaptığını aklında tutar.
    public static class Oturum
    {
        public static bool GirisYapildiMi = false;
        public static string AdSoyad = "";
        public static string Email = "";
        public static string Telefon = "";

        // Giriş yapınca burayı dolduracağız
        public static void Baslat(string ad, string email, string tel)
        {
            GirisYapildiMi = true;
            AdSoyad = ad;
            Email = email;
            Telefon = tel;
        }

        // Çıkış yapınca temizleyeceğiz
        public static void Kapat()
        {
            GirisYapildiMi = false;
            AdSoyad = "";
            Email = "";
            Telefon = "";
        }
    }
}