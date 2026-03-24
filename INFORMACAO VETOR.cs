int[] vetor = new int[20];

int pares = 0;
int impares = 0;
int maioresQue50 = 0;
int menoresQue7 = 0;

Console.WriteLine("Digite 20 números:");
for (int i = 0; i < 20; i++)
{
    Console.Write($"Posição {i}: ");
    vetor[i] = int.Parse(Console.ReadLine());

    if (vetor[i] % 2 == 0)
        pares++;
    else
        impares++;

    if (vetor[i] > 50)
        maioresQue50++;

    if (vetor[i] < 7)
        menoresQue7++;
}

Console.WriteLine("\nResultados:");
Console.WriteLine($"Quantidade de números pares: {pares}");
Console.WriteLine($"Quantidade de números ímpares: {impares}");
Console.WriteLine($"Quantidade de números maiores que 50: {maioresQue50}");
Console.WriteLine($"Quantidade de números menores que 7: {menoresQue7}");