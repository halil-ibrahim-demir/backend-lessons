namespace OopSiniflar
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Ogrenci> ogrenciler = new List<Ogrenci>();

            ogrenciler.Add(new Ogrenci("Halil", 2023, 70));   
            ogrenciler.Add(new Ogrenci("Aden", 2024, 75));   
            ogrenciler.Add(new Ogrenci("Savaş", 2025, 60));   

            foreach (var ogrenci in ogrenciler)
            {
                Console.WriteLine(ogrenci);
            }



            List<Kitap> kitaplar = new List<Kitap>();

            kitaplar.Add(new Kitap("Simyacı", "Paulo Coelho", 245));
            kitaplar.Add(new Kitap("Harry Potter", "J.K.Rowling", 324));
            kitaplar.Add(new Kitap("Nutuk", "Atatürk", 487));

            foreach (var kitap in kitaplar)
            {
                Console.WriteLine(kitap);
            }

        }
    }
}