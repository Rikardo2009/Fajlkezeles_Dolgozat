using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace _3.feladat
{
    internal class Program
    {
        static List<int> intSzamok = new List<int>();
        static List<int> parosSzamok = new List<int>();
        static List<int> paratlanSzamok = new List<int>();
        static List<int> negativSzamok = new List<int>();
        static List<int> pozitivSzamok = new List<int>();
        static string[] strSzamok = new string[100];

        static void Main(string[] args)
        {
            FajlLetrehoz();
            FajlBeolvas();
            StrToInt();

            Console.Write("A fájl tartalma: ");
            ListaKiir(intSzamok);

            Console.WriteLine($"\nA számok átlaga: {intSzamok.Average()}");

            //Console.WriteLine($"A páros számok: {string.Join(", ", Paros(intSzamok))}");

            Console.Write("\nPáros számok: ");
            ListaKiir(Paros(intSzamok));

            Console.Write("\nPáratlan számok: ");
            ListaKiir(Paratlan(intSzamok));

            Console.WriteLine($"\nA számok összege: {intSzamok.Sum()}");

            Console.Write("\nNegatív számok: ");
            ListaKiir(Negativ(intSzamok));

            Console.Write("\nPozitív számok: ");
            ListaKiir(Pozitiv(intSzamok));

            File.WriteAllText("darab.txt",  );
            Console.WriteLine($"Számok mennyisége: {intSzamok}");


            Console.ReadKey();
        }
        private static List<int> Pozitiv(List<int> lista)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] >= 0)
                {
                    pozitivSzamok.Add(lista[i]);
                }
            }
            return pozitivSzamok;
        }

        private static List<int> Negativ(List<int> lista)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] < 0)
                {
                    negativSzamok.Add(lista[i]);
                }
            }
            return negativSzamok;
        }

        private static List<int> Paratlan(List<int> lista)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] % 2 != 0)
                {
                    paratlanSzamok.Add(lista[i]);
                }
            }
            return paratlanSzamok;
        }
        private static List<int> Paros(List<int> lista)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] % 2 == 0)
                {
                    parosSzamok.Add(lista[i]);
                }
            }
            return parosSzamok;
        }

        private static void ListaKiir(List<int> lista)
        {
            Console.WriteLine(String.Join(", ", lista));
        }

        private static void StrToInt()
        {
            for (int i = 0; i < strSzamok.Length; i++)
            {
                int szam = int.Parse(strSzamok[i]);
                intSzamok.Add(szam);
            }
        }

        private static void FajlBeolvas()
        {
            using (StreamReader olvas = new StreamReader("szamok.txt"))
            {
                strSzamok = olvas.ReadLine().Split(',');
            }
        }

        private static void FajlLetrehoz()
        {
            using (StreamWriter ir = new StreamWriter("szamok.txt"))
            {
                Random rnd = new Random();
                int[] tomb = new int[100];
                for (int i = 0; i < 100; i++)
                {
                    int vSzam = rnd.Next(-500, 500);
                    tomb[i] = vSzam;
                }
                ir.Write(String.Join(",", tomb));
            }
        }
    }
}
      
