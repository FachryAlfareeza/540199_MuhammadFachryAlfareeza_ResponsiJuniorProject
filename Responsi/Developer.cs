namespace Responsi
{
    // ABSTRACTION: kelas induk menentukan method yang wajib ada, tanpa isinya.
    public abstract class Developer
    {
        // ENCAPSULATION: field private, hanya bisa diubah lewat property yang memvalidasi.
        private string _nama = "";
        private int _fitur, _bug;

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Nama wajib diisi");
                _nama = value;
            }
        }

        public int Fitur
        {
            get { return _fitur; }
            set
            {
                if (value < 0) throw new Exception("Fitur tidak boleh negatif");
                _fitur = value;
            }
        }

        public int Bug
        {
            get { return _bug; }
            set
            {
                if (value < 0) throw new Exception("Bug tidak boleh negatif");
                _bug = value;
            }
        }

        protected Developer(string n, int f, int b)
        {
            Nama = n;
            Fitur = f;
            Bug = b;
        }

        public abstract double HitungSkor();
        public abstract decimal HitungGaji();

        public static Developer Buat(string status, string n, int f, int b)
        {
            if (status == "Freelance") return new Freelance(n, f, b);
            return new FullTime(n, f, b);
        }
    }

    // INHERITANCE: FullTime mewarisi property dan constructor Developer.
    public class FullTime : Developer
    {
        public FullTime(string n, int f, int b) : base(n, f, b) { }

        // POLYMORPHISM: method yang sama, perhitungan berbeda di setiap turunan.
        public override double HitungSkor()
        {
            return Math.Max(0, 10 * Fitur - 5 * Bug);
        }

        public override decimal HitungGaji()
        {
            return 5000000 + (decimal)HitungSkor() * 20000;
        }
    }

    public class Freelance : Developer
    {
        public Freelance(string n, int f, int b) : base(n, f, b) { }

        public override double HitungSkor()
        {
            if (Fitur == 0) return 0;   // hindari pembagian dengan nol
            return Math.Max(0, 100 * (1 - 2.0 * Bug / (3.0 * Fitur)));
        }

        public override decimal HitungGaji()
        {
            double s = HitungSkor();
            int tarif = s >= 80 ? 500000 : s >= 50 ? 400000 : 250000;
            return tarif * Fitur;
        }
    }
}
