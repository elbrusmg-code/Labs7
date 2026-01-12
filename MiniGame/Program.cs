using System.Text;

namespace MiniGame
{
    internal class Program
    {
        const string _filePath = "record.txt";
        const string _filePathBest = "best_score.txt";

        static Dictionary<string, Action> menu;
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            FayllarYarat();
            MenuAdd();

            while (true)
            {
                Console.Clear();
                MenyuGoster();
                Console.Write("Seçiminiz (1-4): ");
                string secim = Console.ReadLine();

                if (menu.ContainsKey(secim))
                {
                    menu[secim].Invoke();
                }
                else
                {
                    Console.WriteLine("❌ Yanlış seçim!");
                    Console.ReadKey();
                }
            }
        }

        static void MenuAdd()
        {
            menu = new Dictionary<string, Action>()
            {
                { "1", StartGame },
                { "2", ShowAllRes },
                { "3", BestScore },
                { "4", Exit }
            };
        }

        static void Exit()
        {
            Console.WriteLine("Oyundan çıxılır. Görüşənədək!");
            Environment.Exit(0);
        }

        static void FayllarYarat()
        {
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(
                    _filePath,
                    "PlayerName | Attempts | DateTime\n" + new string('-', 50) + "\n"
                );
            }

            if (!File.Exists(_filePathBest))
            {
                File.WriteAllText(_filePathBest, "Hələ heç bir rekord yoxdur.\n");
            }
        }

        static int? BestScoreOxu()
        {
            string mezmun = File.ReadAllText(_filePathBest);

            if (mezmun.Contains("yoxdur"))
                return null;

            string[] hisseler = mezmun.Split('|');
            if (hisseler.Length >= 2 && int.TryParse(hisseler[1].Trim(), out int skor))
            {
                return skor;
            }

            return null;
        }

        static void BestScoreYenile(string name, int rep, string time)
        {
            File.WriteAllText(
                _filePathBest,
                $"{name} | {rep} | {time}\n"
            );
        }

        static void Result(string name, int repl)
        {
            string time = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            File.AppendAllText(
                _filePath,
                $"{name} | {repl
                } | {time}\n"
            );

            int? theBest = BestScoreOxu();
            if (theBest == null || repl < theBest)
            {
                BestScoreYenile(name, repl, time);
                Console.WriteLine($"\n🏆 YENİ REKORD! Təbriklər, {name}!");
            }
        }

        static void StartGame()
        {
            Console.Clear();
            Console.WriteLine("=== NUMBER GUESS OYUNU ===\n");

            Console.Write("Adınızı daxil edin: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
                name = "Anonim";

            Random random = new Random();
            int finalNum = random.Next(1, 101);
            int count = 0;

            Console.WriteLine("\nMən 1-100 arası bir rəqəm düşündüm.");

            while (true)
            {
                Console.Write("\nTəxmininiz: ");
                if (!int.TryParse(Console.ReadLine(), out int roug))
                {
                    Console.WriteLine("❌ Rəqəm daxil edin!");
                    continue;
                }

                count++;

                if (roug < finalNum)
                    Console.WriteLine("⬆️ Daha böyük!");
                else if (roug > finalNum)
                    Console.WriteLine("⬇️ Daha kiçik!");
                else
                {
                    Console.WriteLine($"\n🎉 Təbriklər, {name}!");
                    Console.WriteLine($"Rəqəm: {finalNum}");
                    Console.WriteLine($"Cəhd sayı: {count}");

                    Result(name, count);
                    break;
                }
            }

            Console.WriteLine("\nDavam etmək üçün bir düyməyə basın...");
            Console.ReadKey();
        }

        static void ShowAllRes()
        {
            Console.Clear();
            Console.WriteLine("=== BÜTÜN NƏTİCƏLƏR ===\n");

            string[] setirler = File.ReadAllLines(_filePath);
            foreach (var setir in setirler)
                Console.WriteLine(setir);

            Console.ReadKey();
        }

        static void BestScore()
        {
            Console.Clear();
            Console.WriteLine("=== ƏN YAXŞI SKOR ===\n");
            Console.WriteLine(File.ReadAllText(_filePathBest));
            Console.ReadKey();
        }

        static void MenyuGoster()
        {
            Console.WriteLine(new string('=', 50));
            Console.WriteLine("       NUMBER GUESS MINI OYUNU");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine("1. Oyuna başla");
            Console.WriteLine("2. Bütün nəticələri göstər");
            Console.WriteLine("3. Ən yaxşı skoru göstər");
            Console.WriteLine("4. Çıxış");
            Console.WriteLine(new string('=', 50));
        }
    }
    }

