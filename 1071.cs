namespace _1071
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                int x, y, soma = 0;

                x = int.Parse(Console.ReadLine());
                y = int.Parse(Console.ReadLine());

                int menor = Math.Min(x, y);
                int maior = Math.Max(x, y);

                for (int i = menor + 1; i < maior; i++)
                {
                    if (i % 2 != 0)
                    {
                        soma += i;
                    }
                }
                Console.WriteLine(soma);
            }
        }
    }