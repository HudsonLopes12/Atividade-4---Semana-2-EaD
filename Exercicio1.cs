using System;

class Program
{
    static void gerarVetor(int[] vetor)
    {
        Random aleatorio = new Random();

        for (int i = 0; i < vetor.Length; i++)
        {
            vetor[i] = aleatorio.Next(1, 100);
        }
    }

    static void mostrarVetor(int[] vetor)
    {
        Console.WriteLine("[Funcao] Dados do vetor:");

        for (int i = 0; i < vetor.Length; i++)
            Console.Write("|" + vetor[i]);

        Console.WriteLine("|");
    }

    static int somarVetor(int[] vetor)
    {
        int soma = 0;

        for (int i = 0; i < vetor.Length; i++)
        {
            soma = soma + vetor[i];
        }

        return soma;
    }

    static void Main()
    {
        Console.Write("Digite a quantidade de elementos do vetor: ");
        int n = int.Parse(Console.ReadLine());

        int[] meuArray = new int[n];

        gerarVetor(meuArray);
        mostrarVetor(meuArray);

        int resultado = somarVetor(meuArray);

        Console.WriteLine("Soma dos elementos: " + resultado);
    }
}