using System.Text;

namespace MyFinalProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            ConsoleViewer c = new ConsoleViewer();
            c.CreateBomb();
            c.FillCells();
            c.Print();
           
            bool stop = false; 
            do
            {
                Console.WriteLine("Введіть номер рядка від 1-9");
                var s1 = Console.ReadLine();
                int i;
                int.TryParse(s1, out i);
                i = i - 1;

                Console.WriteLine("Введіть номер стовбця від 1-9");
                var s2 = Console.ReadLine();
                int j;
                int.TryParse(s2, out j);
                j = j - 1;


                switch (c.Open(i, j))
                {
                    case ResultOfOpen.GameOver:
                        Console.WriteLine("GameOver");
                        stop = true;
                        break;
                    case ResultOfOpen.Win:
                        Console.WriteLine("Win");
                        stop = true;
                        break;
                    case ResultOfOpen.Ok:
                        break;
                    case ResultOfOpen.Error:
                        break;
                    default:
                        break;
                }

     
            } while (stop == false);
            
            Console.ReadKey();
        }
    }
}

