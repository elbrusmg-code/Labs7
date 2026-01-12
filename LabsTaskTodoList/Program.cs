namespace LabsTaskTodoList
{
    internal class Program
    {
        static Dictionary<string, Action> menuActions;
        const string _path = "todolist.txt";
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            FileAdd();
            menuActions = new Dictionary<string, Action>()
            {
                { "1", AddTask },
                { "2", TaskList},
                { "3", Search },
                { "4", Exit }
             };

            while (true)
            {
                ShowMenu();
                 
                Console.Write("Seçiminiz (1-4): ");
                string secim = Console.ReadLine();

                if (menuActions.ContainsKey(secim))
                {
                    menuActions[secim].Invoke();
                }
                else
                {
                    Console.WriteLine("❌ Yanlış seçim! Yenidən cəhd edin.");
                }
            }

        }

        private static void FileAdd()
        {
            if(!File.Exists(_path))
            {
                File.Create(_path).Close();
                Console.WriteLine("Fayl Yaradildi");
            }
        }

        private static void Exit()
        {
            Console.WriteLine("Proqramdan çıxılır. Görüşənədək!");
            Environment.Exit(0);
        }

        private static void Search()
        {
            Console.Write("Axtarılacaq sözü daxil edin: ");
            string text = Console.ReadLine();

            string[] task = File.ReadAllLines(_path);
            var tas = task.Where(s => s.ToLower().Contains(text.ToLower())).ToList();

            if(tas.Count>0)
            {
                Console.WriteLine($"{text} sözü olan tapşırıqlar:");
                for (int i = 0; i < tas.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {tas[i]}");
                }
            }
            else
            {
                Console.WriteLine($"'{text}' sözü tapılmadı.");
            }
        }

        private static void TaskList()
        {
            string[] task = File.ReadAllLines(_path);
            if(task.Length == 0)
            {
                Console.WriteLine("Heç bir tapşırıq yoxdur.");
                return;
            }

            for(int i =0; i < task.Length; i++)
            {
                Console.WriteLine($"{i +1}: {task[i]}");
            }
        }

        private static void AddTask()
        {
            Console.Write("Tapşırığı daxil edin: ");
            string task = Console.ReadLine();
            string time = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            File.AppendAllText(
                _path,
                $"{task} | {time}{Environment.NewLine}"
            );

            Console.WriteLine($"✓ Tapşırıq əlavə olundu: {task}");
        }

        public static void ShowMenu()
        {
            Console.WriteLine("         TO-DO LIST SİSTEMİ");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("1. Add task     - Yeni tapşırıq əlavə et");
            Console.WriteLine("2. View all     - Hamısını göstər");
            Console.WriteLine("3. Search word  - Söz axtar");
            Console.WriteLine("4. Exit         - Çıxış");
            
        }
    }
}
