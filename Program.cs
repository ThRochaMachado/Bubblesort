using System;

class Program
{
    static void Main()
    {
        string[] nomes = { "Isa", "Ana", "Pedro", "Tito", "Bruna" };

        BubbleSort(nomes);

        Console.WriteLine("Vetor ordenado:");
        foreach (var nome in nomes)
        {
            Console.WriteLine(nome);
        }
    }

    static void BubbleSort(string[] vetor)
    {
        int n = vetor.Length;
        string temp;
        bool trocou;

        for (int i = 0; i < n - 1; i++)
        {
            trocou = false;

            for (int j = 0; j < n - i - 1; j++)
            {
                if (string.Compare(vetor[j], vetor[j + 1], StringComparison.OrdinalIgnoreCase) > 0)
                {
                    temp = vetor[j];
                    vetor[j] = vetor[j + 1];
                    vetor[j + 1] = temp;
                    trocou = true;
                }
            }

            if (!trocou)
                break;
        }
    }
}