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

        int posX = 1;
        int posY = 2;
        string direcao = "N";

        Console.WriteLine("------------------");
        Console.WriteLine("Robô Tupiniquim");
        Console.WriteLine("------------------");

        Console.WriteLine("\nDigite o comando que deseja executar:");
        Console.WriteLine(" M - Mover para frente");
        Console.WriteLine(" E - Girar 90 para a esquerda");
        Console.WriteLine(" D - Girar 90 para a direita");
        string? comando = Console.ReadLine(); 

        foreach (char acao in comando.ToUpper())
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
            else if (acao == 'M') // Mover para frente
            {
                if (direcao == "N") posY++;
                else if (direcao == "S") posY--;
                else if (direcao == "L") posX++;
                else if (direcao == "O") posX--;
            }
        }
    Console.WriteLine($"Posição final: {posX} {posY} {direcao}");
    }
}