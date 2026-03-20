using System.Globalization;

namespace _1160
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int t = int.Parse(Console.ReadLine());

            for (int i = 0; i < t; i++)
            {
                string[] partes = Console.ReadLine().Split(' ');
                long pa = long.Parse(partes[0]);
                long pb = long.Parse(partes[1]);
                double g1 = double.Parse(partes[2], CultureInfo.InvariantCulture);
                double g2 = double.Parse(partes[3], CultureInfo.InvariantCulture);

                int anos = 0;

                while (pa <= pb)
                {
                    pa = pa + (long)(pa * g1 / 100);
                    pb = pb + (long)(pb * g2 / 100);
                    anos = anos + 1;

                    if (anos > 100)
                    {
                        break;
                    }
                }

                if (anos > 100)
                {
                    Console.WriteLine("Mais de 1 seculo.");
                }
                else
                {
                    Console.WriteLine(anos + " anos.");
                }
            }
        }
    }
}