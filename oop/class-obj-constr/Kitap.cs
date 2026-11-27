namespace OopSiniflar
{
    public class Kitap
    {
        public string Baslik;
        public string Yazar;
        public int SayfaSayisi;

        public Kitap(string baslik, string yazar, int sayfaSayisi)
        {
            Baslik = baslik;
            Yazar = yazar;
            SayfaSayisi = sayfaSayisi;
        }

        public override string ToString()
        {
            return $"Kitap adı:{Baslik}, Yazar: {Yazar}, sayfa sayısı: {SayfaSayisi}";
        }
    }
}