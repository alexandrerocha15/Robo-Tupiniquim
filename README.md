## Introdução

![](.docs\RoboTupiniquim.gif)

O Robô Tupiniquim é uma aplicação de console desenvolvida em C# que simula a movimentação de um robô. 
O programa recebe uma posição inicial e uma sequência de comandos, processando cada instrução para alterar a direção e a posição do robô.

## Funcionalidades

- **Leitura de comandos**: O robô interpreta instruções de movimentação e rotação.
- **Rotação para esquerda e direita**: Altera a orientação do robô conforme os comandos recebidos.
- **Exibição da posição final**: Ao término da execução, o programa mostra a posição final do robô.

## Comandos aceitos

- **E** = Girar para a esquerda
- **D** = Girar para a direita
- **M** = Mover para frente

## Como utilizar o programa

1. Clone o repositório ou baixe o código em `.zip`.
2. Abra o terminal e navegue até a pasta raiz do projeto.
3. Execute o comando abaixo para restaurar as dependências:

    ```
    dotnet restore
    ```

4. Depois, execute o projeto com:

    ```
    dotnet run --project RoboTupiniquim.ConsoleApp
    ```

5. Informe os dados solicitados pelo programa e acompanhe a simulação do robô.

## Requisitos

- .NET SDK 10.0