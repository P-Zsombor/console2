using System.Threading.Tasks;

namespace console2
{
    internal class Program
    {
        public static ServerConnection connection;
        static void Main(string[] args)
        {
            connection = new ServerConnection("http://localhost:3000");

            while (true)
            {
                ManageMenu();
            }
        }

        static void ManageMenu()
        {
            WriteMenu();
            int num = GetNumber(1, 6);
            //Console.WriteLine("Siker: " + num);
            SwitchMenu(num);
            Console.ReadKey();
        }

        static void WriteMenu()
        {
            Console.Clear();
            Console.WriteLine("1. adatok listázása");
            Console.WriteLine("2. adat létrehozása");
            Console.WriteLine("3. legnagyobb adat");
            Console.WriteLine("4. legkisebb adat");
            Console.WriteLine("5. adat törlése");
            Console.WriteLine("6. kilépés");
            Console.WriteLine();
        }

        static int GetNumber(int min = int.MinValue, int max = int.MaxValue)
        {
            Console.Write("Add meg a számot: ");
            string line = Console.ReadLine().Trim(' ', ',', '.');
            int result = 0;
            if (int.TryParse(line, out result))
                if (result <= max && result >= min)
                    return result;
                else Console.WriteLine("A szám a határokon kívül van");
            else Console.WriteLine("Nem szám lett megadva");
            result = GetNumber(min, max);
            return result;
        }

        static async Task SwitchMenu(int num)
        {
            switch (num)
            {
                case 1:
                    await funcOne();
                    break;
                case 2:
                    await funcTwo();
                    break;
                case 3:
                    await funcThree();
                    break;
                case 4:
                    await funcFour();
                    break;
                case 5:
                    await funcFive();
                    break;
                case 6:
                    funcSix();
                    break;
                default:
                    Console.WriteLine("Rossz menupont");
                    break;
            }
        }

        static async Task funcOne()
        {
            List<Subject> list = await connection.GetSubjects();
            foreach (var item in list)
            {
                Console.WriteLine(item.name);
            }
        }

        static async Task funcTwo()
        {
            Console.WriteLine("Mi legyen a neve?");
            string input = Console.ReadLine();
            await connection.PostSubject(input);
        }

        static async Task funcThree()
        {
            List<Subject> list = await connection.GetSubjects();
            Console.WriteLine(list.Order().Last());
        }

        static async Task funcFour()
        {
            List<Subject> list = await connection.GetSubjects();
            Console.WriteLine(list.Order().First());
        }

        static async Task funcFive()
        {
            Console.Write("Addj meg egy ID-t:");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int num))
            {
                await connection.DeleteSubject(num);
            }
            else Console.WriteLine("Nem szám lett megadva");
        }

        static void funcSix()
        {
            Environment.Exit(0);
        }
    }
}
