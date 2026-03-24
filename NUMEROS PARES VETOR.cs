//Escreva um algoritmo que leia um vetor com 15 posições de números inteiros. Em seguida, escreva somente os números positivos que se encontram no vetor
//Matheus Paiva Batista ,032064

int[] vetor = new int[15];
for (int i = 0; i < 15; i++)
{
    vetor[i] = int.Parse(Console.ReadLine());
}

Console.WriteLine("Números positivos:");
foreach (int num in vetor)
{
    if (num > 0) Console.WriteLine(num);
}
