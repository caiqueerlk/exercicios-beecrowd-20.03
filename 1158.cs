namespace _1158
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

                if (x % 2 == 0)
                {
                    x = x + 1;
                }

                int soma = 0;
                int contagem = 0;

                while (contagem < y)
                {
                    soma = soma + x;
                    x = x + 2;
                    contagem = contagem + 1;
                }

                Console.WriteLine(soma);
            }
        }
    }
}