namespace _1073
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Digite um número:");
            n = int.Parse(Console.ReadLine());
            for (int i = 1; i < n; i ++)
            {
                if (i % 2 == 0)
                {
                    int quadrado = i * i;
                    Console.WriteLine(i + "^2 = " + i * i);
                }
            }
        }
    }
}
