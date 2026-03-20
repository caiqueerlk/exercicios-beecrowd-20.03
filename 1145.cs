namespace _1145
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] partes = Console.ReadLine().Split(' ');
            int x = int.Parse(partes[0]);
            int y = int.Parse(partes[1]);

            int contador = 0;

            for (int i = 1; i <= y; i++)
            {
                contador = contador + 1;

                if (contador == x || i == y)
                {
                    Console.Write(i);
                    Console.WriteLine();
                    contador = 0;
                }
                else
                {
                    Console.Write(i + " ");
                }
            }
        }
    }
}