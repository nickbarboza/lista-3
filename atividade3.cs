using System;

public static class Atividade3
{
    public static void Atividade01()
    {
        double[] notas = new double[5];
        double soma = 0;

        for (int i = 0; i < notas.Length; i++)
        {
            Console.Write("Informe a nota: ");
            notas[i] = Convert.ToDouble(Console.ReadLine()!);
            soma += notas[i];
        }

        double media = soma / notas.Length;

        Console.WriteLine("Soma das notas: " + soma);
        Console.WriteLine("Média final: " + media);
    }

    public static void Atividade02()
    {
        int[] idades = new int[8];
        int menores = 0;
        int maiores = 0;

        for (int i = 0; i < idades.Length; i++)
        {
            Console.Write("Informe a idade do estudante: ");
            idades[i] = int.Parse(Console.ReadLine()!);

            if (idades[i] < 18)
                menores++;
            else
                maiores++;
        }

        Console.WriteLine("Quantidade de menores de idade: " + menores);
        Console.WriteLine("Quantidade de maiores de idade: " + maiores);
    }

    public static void Atividade03()
    {
        double[] gastos = new double[7];
        double total = 0;

        for (int i = 0; i < gastos.Length; i++)
        {
            Console.Write("Informe o gasto do dia: ");
            gastos[i] = Convert.ToDouble(Console.ReadLine()!);
            total += gastos[i];
        }

        double media = total / gastos.Length;
        double maior = gastos[0];
        double menor = gastos[0];

        for (int i = 1; i < gastos.Length; i++)
        {
            if (gastos[i] > maior) maior = gastos[i];
            if (gastos[i] < menor) menor = gastos[i];
        }

        Console.WriteLine("Total gasto na semana: R$ " + total);
        Console.WriteLine("Média diária de gastos: R$ " + media);
        Console.WriteLine("Maior gasto: R$ " + maior);
        Console.WriteLine("Menor gasto: R$ " + menor);
    }

    public static void Atividade04()
    {
        double[] horas = new double[7];
        double total = 0;
        int atingidos = 0;
        int naoAtingidos = 0;

        for (int i = 0; i < horas.Length; i++)
        {
            Console.Write("Informe as horas estudadas no dia: ");
            horas[i] = Convert.ToDouble(Console.ReadLine()!);
            total += horas[i];

            if (horas[i] >= 2)
                atingidos++;
            else
                naoAtingidos++;
        }

        Console.WriteLine("Total de horas estudadas: " + total);
        Console.WriteLine("Dias com meta atingida: " + atingidos);
        Console.WriteLine("Dias com meta não atingida: " + naoAtingidos);
    }

    public static void Atividade05()
    {
        double[] temperaturas = new double[6];
        double soma = 0;

        for (int i = 0; i < temperaturas.Length; i++)
        {
            Console.Write("Informe a temperatura registrada: ");
            temperaturas[i] = Convert.ToDouble(Console.ReadLine()!);
            soma += temperaturas[i];
        }

        double media = soma / temperaturas.Length;
        int acimaMedia = 0;
        double maior = temperaturas[0];
        double menor = temperaturas[0];

        for (int i = 0; i < temperaturas.Length; i++)
        {
            if (temperaturas[i] > media)
                acimaMedia++;

            if (temperaturas[i] > maior) maior = temperaturas[i];
            if (temperaturas[i] < menor) menor = temperaturas[i];
        }

        Console.WriteLine("Média das temperaturas: " + media);
        Console.WriteLine("Dias acima da média: " + acimaMedia);
        Console.WriteLine("Maior temperatura: " + maior);
        Console.WriteLine("Menor temperatura: " + menor);
    }

    public static void Atividade07()
    {
        string[] produtos = new string[5];
        double[] precos = new double[5];

        for (int i = 0; i < produtos.Length; i++)
        {
            Console.Write("Informe o nome do produto: ");
            produtos[i] = Console.ReadLine()!;
            Console.Write("Informe o preço do produto: ");
            precos[i] = Convert.ToDouble(Console.ReadLine()!);
        }

        int indiceMaior = 0;
        int indiceMenor = 0;
        double total = 0;

        for (int i = 0; i < precos.Length; i++)
        {
            total += precos[i];
            if (precos[i] > precos[indiceMaior]) indiceMaior = i;
            if (precos[i] < precos[indiceMenor]) indiceMenor = i;
        }

        Console.WriteLine("Produto mais caro: " + produtos[indiceMaior]);
        Console.WriteLine("Preço do produto mais caro: R$ " + precos[indiceMaior]);
        Console.WriteLine("Produto mais barato: " + produtos[indiceMenor]);
        Console.WriteLine("Preço do produto mais barato: R$ " + precos[indiceMenor]);
        Console.WriteLine("Total dos preços: R$ " + total);
    }

    public static void Atividade08()
    {
        int[] votos = new int[12];
        int pizza = 0;
        int hamburguer = 0;
        int pastel = 0;

        for (int i = 0; i < votos.Length; i++)
        {
            Console.Write("Informe o voto do estudante: ");
            votos[i] = int.Parse(Console.ReadLine()!);

            if (votos[i] == 1) pizza++;
            else if (votos[i] == 2) hamburguer++;
            else if (votos[i] == 3) pastel++;
        }

        Console.WriteLine("Votos para Pizza: " + pizza);
        Console.WriteLine("Votos para Hambúrguer: " + hamburguer);
        Console.WriteLine("Votos para Pastel: " + pastel);
    }

    public static void Atividade09()
    {
        string[] tarefas = new string[5];
        int[] prioridades = new int[5];
        int baixa = 0;
        int media = 0;
        int alta = 0;

        for (int i = 0; i < tarefas.Length; i++)
        {
            Console.Write("Informe o nome da tarefa: ");
            tarefas[i] = Console.ReadLine()!;
            Console.Write("Informe a prioridade da tarefa: ");
            prioridades[i] = int.Parse(Console.ReadLine()!);

            if (prioridades[i] == 1) baixa++;
            else if (prioridades[i] == 2) media++;
            else if (prioridades[i] == 3) alta++;
        }

        Console.WriteLine("Tarefas de baixa prioridade: " + baixa);
        Console.WriteLine("Tarefas de média prioridade: " + media);
        Console.WriteLine("Tarefas de alta prioridade: " + alta);
        Console.WriteLine("Tarefas de alta prioridade:");

        for (int i = 0; i < tarefas.Length; i++)
        {
            if (prioridades[i] == 3)
                Console.WriteLine("- " + tarefas[i]);
        }
    }
}

public static class Atividade3s
{
    public static void Atividade06()
    {
        int[] numeros = new int[10];
        int positivos = 0;
        int negativos = 0;
        int zeros = 0;
        int pares = 0;
        int impares = 0;

        for (int i = 0; i < numeros.Length; i++)
        {
            Console.Write("Informe um número inteiro: ");
            numeros[i] = int.Parse(Console.ReadLine()!);

            if (numeros[i] > 0) positivos++;
            else if (numeros[i] < 0) negativos++;
            else zeros++;

            if (numeros[i] % 2 == 0) pares++;
            else impares++;
        }

        Console.WriteLine("Quantidade de positivos: " + positivos);
        Console.WriteLine("Quantidade de negativos: " + negativos);
        Console.WriteLine("Quantidade de zeros: " + zeros);
        Console.WriteLine("Quantidade de pares: " + pares);
        Console.WriteLine("Quantidade de ímpares: " + impares);
    }

    public static void Atividade10()
    {
        string[] estudantes = new string[8];

        for (int i = 0; i < estudantes.Length; i++)
        {
            Console.Write("Informe o nome do estudante: ");
            estudantes[i] = Console.ReadLine()!;
        }

        Console.Write("Informe o nome para busca: ");
        string busca = Console.ReadLine()!;
        int posicao = -1;

        for (int i = 0; i < estudantes.Length; i++)
        {
            if (estudantes[i] == busca)
            {
                posicao = i + 1;
                break;
            }
        }

        if (posicao > 0)
            Console.WriteLine("Estudante encontrado na posição " + posicao + ".");
        else
            Console.WriteLine("Estudante não encontrado.");
    }
}
