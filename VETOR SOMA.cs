//Crie um algoritmo que leia um vetor de 10 números inteiros. Em seguida, calcule e escreva o somatório dos valores deste vetor.
//Matheus Paiva Batista 032064

int[] vetor = new int [10];
int soma = 0;

for (int i = 0; i < 10; i++)
{
    Console.Write($"Digite o valor {i + 1}: ");
    vetor[i] = int.Parse(Console.ReadLine());
    soma += vetor[i];
}
Console.WriteLine($"O somatório é: {soma}");