namespace _1067
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x;
            Console.WriteLine("Digite um número inteiro: ");
            x = int.Parse(Console.ReadLine());
            for (int i = 1; i <= x; i++)
            { 
                Console.WriteLine();
                if (i % 2 != 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
