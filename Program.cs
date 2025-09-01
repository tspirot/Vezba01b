using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Vezba01b
{
    public class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("Unesi prvi broj:");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Unesi drugi broj:");
            b = Convert.ToInt32(Console.ReadLine());
            Kalkulator.Poredi<int>(a, b);
            string x, y;
            Console.WriteLine("Unesi prvi string");
            x = Console.ReadLine();
            Console.WriteLine("Unesi drugi string");
            y = Console.ReadLine();
            Kalkulator.Poredi(x, y);
            Kalkulator.PorediRazlicite(a, x);
            // Objekat genericke klase
            Tacka<int> T1 = 
                new Tacka<int>(10, 15, "T1");
            Tacka<double> T2 =
                new Tacka<double>(10.1, 15.2, "T2");
            T1.Prikazi();
            T2.Prikazi();
            double d = T1.UdaljenostKP();
            Console.WriteLine("Udaljenost od 0,0 je: {0}", d);
        }
    }
    public class Kalkulator
    {
        // Genericke metode
        public static void Poredi<T>(T a, T b)
        {
            if (a.Equals(b))
                Console.WriteLine("Jednaki su");
            else
                Console.WriteLine("Nisu jednaki");
        }
        public static void PorediRazlicite<T,S>(T a, S b)
        {
            if (a.Equals(b))
                Console.WriteLine("Jednaki su");
            else
                Console.WriteLine("Nisu jednaki");
        }
    }
    // Genericka klasa
    class Tacka<T>
    {
        T x;
        T y;
        string naziv;
        public Tacka(T x, T y, string naz)
        {
            this.x = x;
            this.y = y;
        }
        public void Prikazi()
        {
            Console.WriteLine("x,y:{0} , {1} ", x, y);
        }
        public T UdaljenostKP()
        {
            double dx = Convert.ToDouble(x);
            double dy = Convert.ToDouble(y);
            double d = Math.Sqrt(dx * dx + dy * dy);
            return (T)Convert.ChangeType(d, typeof(T));
        }
    }
}
