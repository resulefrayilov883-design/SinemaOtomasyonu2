using System;
using System.Collections.Generic;

namespace SinemaOtomasyonu2
{
    public class SepetItem
    {
        public string FilmAdi { get; set; }
        public string Fiyat { get; set; }
        public DateTime EklemeZamani { get; set; }
    }

    public static class Sepet
    {
        // Sepetteki ürünlerin listesi
        public static List<SepetItem> MevcutUrunler = new List<SepetItem>();

        public static void Ekle(string film, string fiyat)
        {
            MevcutUrunler.Add(new SepetItem { FilmAdi = film, Fiyat = fiyat, EklemeZamani = DateTime.Now });
        }

        public static void Sil(int index)
        {
            if (index >= 0 && index < MevcutUrunler.Count)
                MevcutUrunler.RemoveAt(index);
        }

        public static void Temizle()
        {
            MevcutUrunler.Clear();
        }
    }
}