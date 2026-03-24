int[] vetor = new int[10];


Console.WriteLine("Digite 10 números:");
for (int i = 0; i < 10; i++)
{
    Console.Write($"Posição {i}: ");
    vetor[i] = int.Parse(Console.ReadLine());
}


Console.WriteLine("\nVetor original:");
for (int i = 0; i < 10; i++)
{
    Console.Write(vetor[i] + " ");
}


for (int i = 0; i < 5; i++)
{
    int temp = vetor[i];
    vetor[i] = vetor[9 - i];
    vetor[9 - i] = temp;
}


Console.WriteLine("\n\nVetor após a troca:");
for (int i = 0; i < 10; i++)
{
    Console.Write(vetor[i] + " ");
}