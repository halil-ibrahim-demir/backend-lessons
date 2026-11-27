namespace OopSiniflar
{    
    public class Ogrenci
    {

        public string Ad;
        public int Numara;
        public int Not;

        public Ogrenci(string ad, int numara, int not)
        {
            Ad = ad;
            Numara = numara;
            Not = not;
        }

        public override string ToString()
        {
            return $"Öğrenci ad:{Ad}, Öğrenci Numarası: {Numara}, Öğrenci Notu: {Not}";
        }

    }
}