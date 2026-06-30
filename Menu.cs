public class Menu
{
    public static void Exibir()
    {
        int opcao;

        do
        {
            Console.Clear();

            Console.WriteLine("===== MENU PRINCIPAL =====");
            Console.WriteLine("1 - Média de notas");
            Console.WriteLine("2 - Controle de idade da turma");
            Console.WriteLine("3 - Gastos da semana");
            Console.WriteLine("4 - Horas de estudo");
            Console.WriteLine("5 - Temperaturas registradas");
            Console.WriteLine("6 - Análise de números inteiros");
            Console.WriteLine("7 - Produtos e preços");
            Console.WriteLine("8 - Pesquisa de preferência");
            Console.WriteLine("9 - Lista de tarefas");
            Console.WriteLine("10 - Busca de estudante");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine()!);

            switch (opcao)
            {
                      case 1:
                    Atividade3.Atividade01();
                    break;

                     case 2:
                    Atividade3.Atividade02();
                    break;

                     case 3:
                    Atividade3.Atividade03();
                    break;

                     case 4:
                    Atividade3.Atividade04();;
                    break;

                     case 5:
                    Atividade3.Atividade05();;
                    break;

                     case 6:
                    Atividade3s.Atividade06();;
                    break;

                     case 7:
                    Atividade3.Atividade07();;
                    break;

                     case 8:
                    Atividade3.Atividade08();;
                    break;

                     case 9:
                    Atividade3.Atividade09();;
                    break;

                     case 10:
                    Atividade3s.Atividade10();
                    break;
                    
                     

                case 0:
                    Console.WriteLine("Encerrando...");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (opcao != 0)
            {
                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }

        } while (opcao != 0);
    }
}