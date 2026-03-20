namespace _1150
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = int.Parse(Console.ReadLine());

            int z = int.Parse(Console.ReadLine());

            while (z <= x)
            {
                z = int.Parse(Console.ReadLine());
            }

            int soma = x;
            int contagem = 1;

            while (soma <= z)
            {
                contagem = contagem + 1;
                soma = soma + (x + contagem - 1);
            }

            Console.WriteLine(contagem);
        }
    }
}