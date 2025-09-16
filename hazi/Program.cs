using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hazi
{
    internal class Program
    {
        static void F1()
        {
            Console.WriteLine("Hello World");
        }
        static void F2()
        {
            Console.Write("Kérem a neved:");
            string name = Console.ReadLine();
            Console.WriteLine($"Szia {name}");
        }

        static void F3()
        {
            Console.Write("Kérem a számot:");
            int szam = int.Parse(Console.ReadLine());
            Console.WriteLine(szam * 2);
        }
        static void F4()
        {
            Console.Write("Kérem az első számot:");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második számot:");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine(a + b);
            Console.WriteLine(a - b);
            Console.WriteLine(a * b);
            Console.WriteLine(a / b);
        }

        static void F5()
        {
            Console.Write("Kérem az első számot:");
            int c = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második számot:");
            int d = int.Parse(Console.ReadLine());
            if (c > d)
            {
                Console.WriteLine($"{c} a nagyobb");
            }
            else
            {
                Console.WriteLine($"{d} a nagyobb");
            }
        }

        static void F6()
        {
            Console.Write("Kérem az első számot:");
            int szam1 = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második számot:");
            int szam2 = int.Parse(Console.ReadLine());
            Console.Write("Kérem a harmadik számot:");
            int szam3 = int.Parse(Console.ReadLine());
            if (szam1 < szam2 && szam1 < szam3)
            {
                Console.WriteLine(szam1);
            }
            else if (szam2 < szam1 && szam2 < szam3)
            {
                Console.WriteLine(szam2);
            }
            else
            {
                Console.WriteLine(szam3);
            }
        }
        
        static void F7()
        {
            Console.Write("Kérem az első számot:");
            int oldal1 = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második számot:");
            int oldal2 = int.Parse(Console.ReadLine());
            Console.Write("Kérem a harmadik számot:");
            int oldal3 = int.Parse(Console.ReadLine());
            if ((oldal1 + oldal2) > oldal3 && (oldal1 + oldal3) > oldal2 && (oldal2 + oldal3) > oldal1)
            {
                Console.WriteLine("A haromszog szerkesztheto");
            }
            else
            {
                Console.WriteLine("A haromszog nem szerkesztheto");
            }
        }

        static void F8()
        {
            Console.Write("Kérem az első számot:");
            int a1 = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második számot:");
            int b1 = int.Parse(Console.ReadLine());

            double szamtanikozep = (a1 + b1) / 2;

            double mertanikozep = Math.Sqrt(a1 * b1);

            Console.WriteLine(szamtanikozep);
            Console.WriteLine(mertanikozep);
        }

        static void F9()
        {
            Console.Write("Kérem az első számot:");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második számot:");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Kérem a harmadik számot:");
            int c = int.Parse(Console.ReadLine());
            double keplet  =  b * b - 4 * a * c;

            if (keplet == 0)
            {
                Console.WriteLine("Van megoldása.");
            }
            else
            {
                Console.WriteLine("Nincs megoldása.");
            }
        }

        static void F10()
        {
            Console.Write("Kérem az első számot:");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második számot:");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Kérem a harmadik számot:");
            int c = int.Parse(Console.ReadLine());

            double keplet = b * b - 4 * a * c;

            if (keplet == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"x: {x}");
            }
            else
            {
                Console.WriteLine("Nincs megoldása.");
            }
        }
        static void F11()
        {
            Console.Write("Kérem az első befogót:");
            int befogo1 = int.Parse(Console.ReadLine());
            Console.Write("Kérem az második befogót:");
            int befogo2 = int.Parse(Console.ReadLine());

            double c = Math.Sqrt(befogo1 * befogo1 + befogo2 * befogo2);

            Console.WriteLine("Az átfogó: {0:F2}", c);
        }

        static void F12()
        {
            Console.Write("Kérem az első élt:");
            int el = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második élt:");
            int el2 = int.Parse(Console.ReadLine());
            Console.Write("Kérem a harmadik élt :");
            int el3 = int.Parse(Console.ReadLine());

            double felszin = 2 * (el * el2 + el * el3 + el2 * el3);

            double terfogat = el * el2 * el3;

            Console.WriteLine($"téglatest felszíne: {felszin}");
            Console.WriteLine($"téglatest terfogata: {terfogat}");
        }
        static void F13()
        {
            Console.Write("Kérem a kör átmérőjét");
            int atmero = int.Parse(Console.ReadLine());

            double kerulet = Math.PI * atmero;
            double terulet = Math.PI * (atmero / 2) * (atmero / 2);

            Console.WriteLine($"A kör kerülete: {kerulet}");
            Console.WriteLine($"A kör területe: {terulet}");
        }

        static void F14()
        {
            Console.Write("Kérem a körív sugarát:");
            int sugar = int.Parse(Console.ReadLine());
            Console.Write("Kérem a középponti szöget:");
            int szog = int.Parse(Console.ReadLine());

            double terulet = (Math.PI * sugar * sugar * szog) / 360;

            double hatarolo = (2 * Math.PI * sugar * szog) / 360;

            Console.WriteLine($"A körív területe: {terulet}");
            Console.WriteLine($"A határoló ív hossza: {hatarolo}");
        }
        static void Main(string[] args)
        {
            F1();
            F2();
            F3();
            F4();
            F5();
            F6();
            F7();
            F8();
            F9();
            F10();
            F11();
            F12();
            F13();
            F14();
        }
    }
}
