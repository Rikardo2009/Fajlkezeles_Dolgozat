using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fajlNev = "gyumolcs.txt";
            string[] sorok = File.ReadAllLines(fajlNev);

            Console.WriteLine("A sorok száma: " + sorok.Length);

            Console.ReadKey();
        }
    }
}
