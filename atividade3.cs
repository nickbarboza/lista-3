using System;

class Program
{
    static void Main()
    {
        double[] notas = new double[5];
        double soma = 0;
        double media;

        // Entrada das notas
        for (int i = 0; i < 5; i++)
        {
            Console.Write("Informe a nota: ");
            notas[i] = Convert.ToDouble(Console.ReadLine());
        }

        // Cálculo da soma
        for (int i = 0; i < 5; i++)
        {
            soma += notas[i];
        }

        // Cálculo da média
        media = soma / 5;

        // Saída
        Console.WriteLine("Soma das notas: " + soma);
        Console.WriteLine("Média final: " + media);
    }
}
