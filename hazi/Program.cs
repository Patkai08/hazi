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

        static void F15()
        {
        Console.Write("Kérem a számot:");
        int szam = int.Parse(Console.ReadLine());
            for(int i = 0; i <= szam; i++)
            {
                Console.Write(i);
                if(i < szam)
                {
                    Console.Write(" ");
                }
            }
        }

        static void F16()
        {
            Console.Write("Kérem a számot: ");
            string input = (Console.ReadLine());
            if (int.TryParse(input, out int szam) && szam > 0)
            {
                for (int i = 1; i <= szam; i++)
                {
                    Console.WriteLine(i);
                }
            }
        }

        static void F17()
        {
            Console.Write("Kérem a számot:");
            int szam = int.Parse(Console.ReadLine());
            for (int i = 1;i <= szam; i++)
            {
                if (szam % i == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }

        static void F18()
        {
            Console.Write("Kérem a számot:");
            int szam = int.Parse(Console.ReadLine());
            int osszeg = 0;
            for (int i = 1;i <= szam; i++)
            {
                if (szam % i == 0)
                {
                    osszeg += i;
                }
            }
            Console.WriteLine(osszeg);
        }
        static void F19()
        {
            Console.Write("Kérem a számot:");
            int szam = int.Parse(Console.ReadLine());
            int tokeletes = 0;
            for (int i = 1;i <= szam; i++)
            {
                if ((szam % i) == 0)
                {
                    tokeletes += i;
                }
                
            }
            if (szam * 2 == tokeletes)
            {
                Console.WriteLine("Tökéletes a szám");
            }
            else
            {
                Console.WriteLine("Nem tökéletes szám");
            }
        }

        static void F20()
        {
            Console.WriteLine("Kérem a hatványalapot:");
            int alap = int.Parse(Console.ReadLine());
            Console.WriteLine("Kérem a kitevőt:");
            int kitevo = int.Parse(Console.ReadLine());
            double ertek = Math.Pow(alap, kitevo);
            Console.WriteLine($"Hatványalap: {alap}");
            Console.WriteLine($"Kitevő: {kitevo}");
            Console.WriteLine($"Hatványérték: {ertek}");
        }
        
        static void F21()
        {
            Console.WriteLine("Kérem a számot:");
            int pozitiv = int.Parse(Console.ReadLine());
            while (pozitiv <= 0)
            {
                Console.WriteLine("Kérem a számot:");
                pozitiv = int.Parse(Console.ReadLine());
            }
            Console.WriteLine($"A szám pozitív: {pozitiv}");
        }

        static void F22()
        {
            int szam = 0;
            int osszeg = 0;
            while (szam < 10)
            {
                Console.WriteLine("Kérem a számokat:");
                szam = int.Parse(Console.ReadLine());
                if (szam < 10)
                {
                    osszeg += szam;
                }
            }
            Console.WriteLine($"A számok összege: {osszeg}");
        }

        static void F23()
        {
            Console.Write("Kérek egy egész számot: ");
            int szam = int.Parse(Console.ReadLine());

            int eredeti = szam;
            Console.Write($"{eredeti} = ");


            while (szam % 2 == 0)
            {
                Console.Write("2*");
                szam = szam / 2;
            }


            Console.WriteLine(szam);
        }
        static void F24()
        {
            Console.WriteLine("Kérem az alma szót:");
            string alma = Console.ReadLine();
            if (alma == "alma")
            {
                Console.WriteLine("Az alma gyümölcs!");
            }
            else
            {
                Console.WriteLine("Nem az alma szót írta!");
            }
        }
        static void F25()
        {
            Console.Write("Kérek egy egész számot: ");
            int szam = int.Parse(Console.ReadLine());

            int eredeti = szam;

            while (szam >= 3)
            {
                szam -= 3;
            }

            int maradek = szam;
            int osztas = (eredeti - maradek) / 3;

            Console.WriteLine($"{eredeti} = {osztas} * 3 + {maradek}");
        }

        static void F26()
        {
            Console.WriteLine("Kérem a számot:");
            int prim = int.Parse(Console.ReadLine());
            int szam = 0;
            for(int i = 0; i < prim; i++)
            {
                if(szam % i == 0)
                {
                    prim++;
                }
            }
            if (szam == 2)
            {
                Console.WriteLine("A szám prím.");
            }
            else
            {
                Console.WriteLine("A szám nem prím.");
            }
        }
        static void F27()
        {
            Console.Write("Adj meg egy számot: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 2; i <= n; i++)
            {
                bool prim = true;

                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        prim = false;
                    }
                }

                if (prim)
                {
                    Console.WriteLine(i);
                }
            }
        }

        static void F28()
        {
            Console.Write("Adj meg egy számot: ");
            int szam = int.Parse(Console.ReadLine());

            Console.WriteLine($"{szam} prímosztói:");

            for (int i = 2; i <= szam; i++)
            {
                bool prim = true;

                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        prim = false;
                        break;
                    }
                }

                if (prim && szam % i == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }

        static void F29()
        {
            Console.Write("Adj meg egy számot: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine($"{n} prímtényezős felbontása:");

            int eredeti = n;

            for (int i = 2; i <= n; i++)
            {
                bool prim = true;
                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        prim = false;
                        break;
                    }
                }

                while (prim && n % i == 0)
                {
                    Console.Write(i + " ");
                    n /= i;
                }
            }

            Console.WriteLine();
        }

        static void F30()
        {
            Console.Write("Adj meg az első számot: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Adj meg a második számot: ");
            int b = int.Parse(Console.ReadLine());

            int kisebb = (a < b) ? a : b;
            int lnko = 1;

            for (int i = 1; i <= kisebb; i++)
            {
                if (a % i == 0 && b % i == 0)
                {
                    lnko = i;
                }
            }

            Console.WriteLine($"A két szám legnagyobb közös osztója: {lnko}");
        }

        static void F31()
        {
            Console.Write("Adj meg az első számot: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Adj meg a második számot: ");
            int b = int.Parse(Console.ReadLine());

            int max = (a > b) ? a : b;
            int lkkt = max;

            while (lkkt % a != 0 || lkkt % b != 0)
            {
                lkkt++;
            }

            Console.WriteLine($"A két szám legkisebb közös többszöröse: {lkkt}");
        }


        static void Main(string[] args)
        {

        }
    }
}
