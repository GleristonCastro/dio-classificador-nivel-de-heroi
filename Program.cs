using System;

namespace ClassificadorHeroi
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variáveis para armazenar nome e XP do herói
            string nomeHeroi;
            int xpHeroi;
            string nivelHeroi = "";
            bool continuar = true;

            Console.WriteLine("=== Classificador de Nível de Herói ===\n");

            // Laço de repetição para permitir classificar múltiplos heróis
            while (continuar)
            {
                // Entrada do nome do herói
                Console.Write("Digite o nome do herói: ");
                nomeHeroi = Console.ReadLine();

                // Entrada da quantidade de XP
                Console.Write("Digite a quantidade de XP do herói: ");
                while (!int.TryParse(Console.ReadLine(), out xpHeroi) || xpHeroi < 0)
                {
                    Console.Write("Por favor, digite um valor numérico válido para XP: ");
                }

                // Estrutura de decisão para classificar o nível do herói
                if (xpHeroi < 1000)
                {
                    nivelHeroi = "Ferro";
                }
                else if (xpHeroi >= 1001 && xpHeroi <= 2000)
                {
                    nivelHeroi = "Bronze";
                }
                else if (xpHeroi >= 2001 && xpHeroi <= 5000)
                {
                    nivelHeroi = "Prata";
                }
                else if (xpHeroi >= 5001 && xpHeroi <= 7000)
                {
                    nivelHeroi = "Ouro";
                }
                else if (xpHeroi >= 7001 && xpHeroi <= 8000)
                {
                    nivelHeroi = "Platina";
                }
                else if (xpHeroi >= 8001 && xpHeroi <= 9000)
                {
                    nivelHeroi = "Ascendente";
                }
                else if (xpHeroi >= 9001 && xpHeroi <= 10000)
                {
                    nivelHeroi = "Imortal";
                }
                else if (xpHeroi >= 10001)
                {
                    nivelHeroi = "Radiante";
                }

                // Saída da mensagem
                Console.WriteLine($"\nO Herói de nome {nomeHeroi} está no nível de {nivelHeroi}\n");

                // Pergunta se deseja classificar outro herói
                Console.Write("Deseja classificar outro herói? (S/N): ");
                string resposta = Console.ReadLine().ToUpper();
                continuar = (resposta == "S" || resposta == "SIM");
                
                if (continuar)
                {
                    Console.WriteLine("\n" + new string('-', 40) + "\n");
                }
            }

            Console.WriteLine("\nPrograma finalizado. Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
