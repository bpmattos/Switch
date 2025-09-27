// Importa a biblioteca System, que contém funções essenciais como o Console.
using System;

// Organiza nosso código em um "pacote" ou "projeto".
namespace ExemploSwitch
{
    // A classe principal do nosso programa.
    class Program
    {
        // O Main é o ponto de entrada. É aqui que a execução do programa começa.
        static void Main(string[] args)
        {
            // 1. Exibe um menu de opções para o usuário.
            Console.WriteLine("--- Escolha seu Prêmio ---");
            Console.WriteLine("Digite 1 para ganhar um Carro.");
            Console.WriteLine("Digite 2 para ganhar uma Moto.");
            Console.WriteLine("Digite 3 para ganhar uma Bicicleta.");
            Console.Write("Qual sua escolha? ");

            // 2. Lê a opção que o usuário digitou e guarda na variável 'opcao'.
            // Console.ReadLine() sempre lê o texto (string).
            string opcao = Console.ReadLine();

            Console.WriteLine("--------------------------"); // Linha para organizar a saída.

            // 3. A estrutura switch começa aqui. Ela vai avaliar o conteúdo da variável 'opcao'.
            switch (opcao)
            {
                // Caso o valor de 'opcao' seja "1"
                case "1":
                    Console.WriteLine("Parabéns! Você ganhou um Carro!");
                    break; // O 'break' é essencial. Ele encerra o switch.

                // Caso o valor de 'opcao' seja "2"
                case "2":
                    Console.WriteLine("Parabéns! Você ganhou uma Moto!");
                    break; // Encerra o switch.

                // Caso o valor de 'opcao' seja "3"
                case "3":
                    Console.WriteLine("Parabéns! Você ganhou uma Bicicleta!");
                    break; // Encerra o switch.

                // Se nenhum dos 'case' acima corresponder ao valor de 'opcao'.
                default:
                    Console.WriteLine("Opção inválida. Você não escolheu nenhum prêmio.");
                    break; // Encerra o switch.
            }

            // Mensagem final do programa.
            Console.WriteLine("Pressione qualquer tecla para sair.");
            Console.ReadKey(); // Espera o usuário pressionar uma tecla antes de fechar.
        }
    }
}
