using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Soru_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Lütfen Excel sütun başlığını girin (BÜYÜK HARFLERLE):");
            string sutunBasligi = Console.ReadLine().ToUpper();

            int sonuc = TitleToNumber(sutunBasligi);
            Console.WriteLine($"'{sutunBasligi}' sütunu, {sonuc} numaralı sütundur.");
        }

        static int TitleToNumber(string title)
        {
            int toplam = 0;

            for (int i = 0; i < title.Length; i++)
            {
                int harfDegeri = title[i] - 'A' + 1;

                toplam = toplam * 26 + harfDegeri;
            }

            return toplam;

        }
    }
}