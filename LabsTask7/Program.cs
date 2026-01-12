


using System.Collections.Generic;

namespace LabsTask7
{
    class Program
    {
        static void Main(string[] args)
        {
            #region task1
            //string name = "Brus";
            //File.WriteAllText("data.txt",name);
            //Console.WriteLine($"{name} ad data.txt faylina kocuruldu");

            //string read = File.ReadAllText("data.txt");

            //Console.WriteLine(read);
            #endregion


            #region task 2
            //Console.WriteLine("3 setr metin daxil et:");
            //List<string> list = new List<string>();
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write("Setir: ");
            //    string set = Console.ReadLine();
            //    list.Add(set);
            //}
            //File.WriteAllLines("info.txt", list);
            //Console.WriteLine("Metnler info.txt fayline yazildi.");
            //string[] readLin = File.ReadAllLines("info.txt");
            //foreach (string line in readLin)
            //{
            //    Console.WriteLine(line);
            //}
            //Console.WriteLine($"faylde cemi: {readLin.Length} setr var");
            #endregion

            #region task 3
            string[] exp = {
                "Salam Necesen",
                "Aleykum Salam ",
                "Salamda ala Salam"
            };

            File.WriteAllLines("exp.txt",exp);
            Console.WriteLine("Numuneler exp.txt fayilna yazildi.");
            string[] readlin = File.ReadAllLines("exp.txt");

            readlin.ToList().ForEach(x => Console.WriteLine(x.ToUpper()));
            int count= readlin.Sum(x => x.ToLower().Split("salam").Length-1);
            Console.WriteLine($"Salam Sozu {count} defe kecir");
            //foreach (string line in readlin)
            //{
            //    Console.WriteLine(line.ToUpper());
            //}
            

            #endregion
        }
    }


}

