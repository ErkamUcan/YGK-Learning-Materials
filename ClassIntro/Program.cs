namespace ClassIntro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string adi = "Engin";
            int yas = 36;

            Kurs kurs1 = new Kurs();
            kurs1.KursAdi = "Yazılım Geliştirici Yetiştirme Kampı";
            kurs1.Egitmen = "Erkam Uçan";
            kurs1.IzlenmeOrani = 100;

            Kurs kurs2 = new Kurs();
            kurs2.KursAdi = "Yazılım Geliştirici Yetiştirme Kampı";
            kurs2.Egitmen = "Erkam Uçan";
            kurs2.IzlenmeOrani = 100;


            Kurs kurs3 = new Kurs();
            kurs3.KursAdi = "Yazılım Geliştirici Yetiştirme Kampı";
            kurs3.Egitmen = "Erkam Uçan";
            kurs3.IzlenmeOrani = 100;
            
            Kurs[] kurslar = new Kurs[] { kurs1, kurs2, kurs3 };

            foreach (var kurs in kurslar) 
            {
                Console.WriteLine(kurs.KursAdi);
            }
        }

        }
    }


    class Kurs
    {
        public string KursAdi { get; set; }
        public string Egitmen { get; set; }
        public int IzlenmeOrani { get; set; }
    }
}
