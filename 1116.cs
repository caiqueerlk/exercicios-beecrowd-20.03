namespace _1116
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                string[] partes = Console.ReadLine().Split(' ');
                int x = int.Parse(partes[0]);
                int y = int.Parse(partes[1]);

                if (y == 0)
                {
                    Console.WriteLine("divisao impossivel");
                }
                else
                {
                    double resultado = (double)x / (double)y;
                    Console.WriteLine(resultado.ToString("F1"));
                }
            }
        }
    }
}