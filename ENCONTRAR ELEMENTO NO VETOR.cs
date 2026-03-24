//Matheus Paiva Batista 032064

int[] vetor = new int[8];
for (int i = 0; i < 8; i++) vetor[i] = int.Parse(Console.ReadLine());

Console.Write("Digite o valor para busca: ");
int busca = int.Parse(Console.ReadLine());
bool encontrado = false;

for (int i = 0; i < 8; i++)
{
    if (vetor[i] == busca)
    {
        Console.WriteLine($"O número está na posição: {i}");
        encontrado = true;
        break;
    }
}
if (!encontrado) Console.WriteLine("O número não se encontra no vetor");