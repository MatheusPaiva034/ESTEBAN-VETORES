int[] vetor1 = new int[10];
int[] vetor2 = new int[10];
int[] vetorSoma = new int[10];

// Leitura do primeiro vetor
Console.WriteLine("Digite os valores do primeiro vetor:");
for (int i = 0; i < 10; i++)
{
    Console.Write($"Posição {i}: ");
    vetor1[i] = int.Parse(Console.ReadLine());
}

// Leitura do segundo vetor
Console.WriteLine("\nDigite os valores do segundo vetor:");
for (int i = 0; i < 10; i++)
{
    Console.Write($"Posição {i}: ");
    vetor2[i] = int.Parse(Console.ReadLine());
}

// Soma dos vetores
for (int i = 0; i < 10; i++)
{
    vetorSoma[i] = vetor1[i] + vetor2[i];
}

// Exibição do vetor resultante
Console.WriteLine("\nVetor resultante da soma:");
for (int i = 0; i < 10; i++)
{
    Console.WriteLine($"Posição {i}: {vetorSoma[i]}");
}