using System;
using System.Windows.Forms;

namespace SinemaOtomasyonu2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // BURASI ÖNEMLİ: FrmAnaSayfa açılacak
            Application.Run(new FrmAnaSayfa());
        }
    }
}