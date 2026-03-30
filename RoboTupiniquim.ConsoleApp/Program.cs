using System.Diagnostics.Contracts;

namespace RoboTupiniquim.ConsoleApp;

/*
    1. A posição inicial, dada por 2 inteiros (X e Y) e uma letra (Orientação), separados por espaços.
    2. Uma série de instruções (E, D, M) que o robô deve seguir.

    (Norte - N / Sul - S / Leste - L / Oeste - O)
*/

class Program
{
    static void Main(string[] args)
    {   
        bool EstaEmExecusao = true;
        do
        {
            int posX = 1;
            int posY = 2;
            string direcao = "N";
            
            Console.Clear();
            string comando = ExecutarCabecalho();
            foreach (char acao in comando.ToUpper())
            {

                (posX, posY, direcao) = AlterarPosicao(acao, posX, posY, direcao);
                Console.Clear();
            }

            Console.WriteLine($"Posição inicial:    1 2 N");
            Console.WriteLine($"Posição final:      {posX} {posY} {direcao}");

            Console.WriteLine("\nDeseja jogar novamente? (s/N)");
            string? ContinuarJogando = Console.ReadLine();

            if (ContinuarJogando.ToUpper() == "S")
            {
                continue;
            }
            else
            {
                EstaEmExecusao = false;
            }
        }
        while(EstaEmExecusao);
    }
    
    static string ExecutarCabecalho()
    {
        Console.WriteLine("- = - = - = - = - = - = -");
        Console.WriteLine("     Robô Tupiniquim     ");
        Console.WriteLine("- = - = - = - = - = - = -");

        string? comando;

        while(true)
        {
            Console.WriteLine("\nMovimentação possíveis");
            Console.WriteLine(" M - Mover para frente");
            Console.WriteLine(" E - Girar 90 para a esquerda");
            Console.WriteLine(" D - Girar 90 para a direita");
            Console.WriteLine("- - - - - - - - - - - - - - - - -");
            Console.WriteLine("\nDigite o comando que deseja executar:");
            comando = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(comando))
            {
                Console.WriteLine("Digite um comando válido!!");
            }
            else
            {
                break;    
            }
        }
        return comando;
    }
    static (int, int, string) AlterarPosicao(char acao, int posX, int posY, string direcao)
    {
        if (acao == 'E')
        {
            if (direcao == "N") direcao = "O";
            else if (direcao == "O") direcao = "S";
            else if (direcao == "S") direcao = "L";
            else if (direcao == "L") direcao = "N";
        }
        else if (acao == 'D')
        {
            if (direcao == "N") direcao = "L";
            else if (direcao == "L") direcao = "S";
            else if (direcao == "S") direcao = "O";
            else if (direcao == "O") direcao = "N";
        }
        else if (acao == 'M')
        {
            if (direcao == "N") posY++;
            else if (direcao == "S") posY--;
            else if (direcao == "L") posX++;
            else if (direcao == "O") posX--;
        }

        return (posX, posY, direcao);
    }
}