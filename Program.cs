//***************** Atividade 1 **********************

// Console.Write("Digite seu nome: ");
// string? nome = Console.ReadLine();

// Console.Write("Digite sua idade: ");
// string? idade = Console.ReadLine();

// Console.Write("Digite sua cidade: ");
// string? cidade = Console.ReadLine();

// Console.WriteLine($"nome: {nome}");
// Console.WriteLine($"idade: {idade}");
// Console.WriteLine($"cidade: {cidade}");

//***************** Atividade 2 **********************

// Console.Write("Digite o nome do produto: ");
// string? produto = Console.ReadLine();

// Console.Write("Digite a quantidade comprada: ");
// int quantidadeProduto = int.Parse(Console.ReadLine()!);

// Console.Write("Digite o valor unitário do produto: ");
// decimal valorProduto = decimal.Parse(Console.ReadLine()!);

// decimal valorTotal = valorProduto * quantidadeProduto;

// Console.WriteLine("||||||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");
// Console.WriteLine(" ");
// Console.WriteLine(" ");
// Console.WriteLine(" ");
// Console.WriteLine($"Produto: {produto}");
// Console.WriteLine($"Quantidade: {quantidadeProduto}");
// Console.WriteLine($"Valor unitário do produto: {valorProduto}");
// Console.WriteLine($"Valor total da compra: {valorTotal}");

//***************** Atividade 3 **********************

// Console.Write("Digite o nome do aluno: ");
// string? nome = Console.ReadLine();

// Console.Write("Digite a nota do aluno: ");
// decimal nota = decimal.Parse(Console.ReadLine()!);

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");
// Console.WriteLine(" ");

// if (nota >= 0 && nota < 5)
// {
//     Console.Write("Nome do Aluno: ");
//     Console.WriteLine(nome);
//     Console.WriteLine("Status: Reprovado");
// }
// else if (nota >= 5 && nota < 7)
// {
//     Console.Write("Nome do Aluno: ");
//     Console.WriteLine(nome);
//     Console.WriteLine("Status: Em recuperação");
// }
// else if (nota >= 7 && nota <= 10)
// {
//     Console.Write("Nome do Aluno: ");
//     Console.WriteLine(nome);
//     Console.WriteLine("Status: Aprovado");
// }
// else
// {
//     Console.WriteLine("Valor inválido. Digite um valor de 0 a 10.");
// }

//***************** Atividade 4 **********************

// Console.Write("Digite um número inteiro: ");
// int numeroTabuada = int.Parse(Console.ReadLine()!);

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");

// for (int multiplicador = 1; multiplicador <= 10; multiplicador++)
// {
//     Console.WriteLine($"{numeroTabuada} x {multiplicador} = {numeroTabuada * multiplicador}");
// }

//***************** Atividade 5 **********************

// int numeroSecreto = 42;
// int tentativas = 0;
// int palpite = 0;

// while (palpite != numeroSecreto)
// {
//     Console.Write("Tente adivinhar o número secreto: ");
//     palpite = int.Parse(Console.ReadLine()!);
//     tentativas++;

//     if (palpite < numeroSecreto)
//     {
//         Console.WriteLine("O número secreto é maior.");
//     }
//     else if (palpite > numeroSecreto)
//     {
//         Console.WriteLine("O número secreto é menor.");
//     }
// }

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");
// Console.WriteLine($"Parabéns! Você acertou o número {numeroSecreto}.");
// Console.WriteLine($"Quantidade de tentativas: {tentativas}");

//***************** Atividade 5 (Desafio - do while) **********************

// int numeroSecreto = 42;
// int tentativas = 0;
// int palpite;

// do
// {
//     Console.Write("Tente adivinhar o número secreto: ");
//     palpite = int.Parse(Console.ReadLine()!);
//     tentativas++;

//     if (palpite < numeroSecreto)
//     {
//         Console.WriteLine("O número secreto é maior.");
//     }
//     else if (palpite > numeroSecreto)
//     {
//         Console.WriteLine("O número secreto é menor.");
//     }
// } while (palpite != numeroSecreto);

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");
// Console.WriteLine($"Parabéns! Você acertou o número {numeroSecreto}.");
// Console.WriteLine($"Quantidade de tentativas: {tentativas}");

//***************** Atividade 6 **********************

// decimal Somar(decimal numeroA, decimal numeroB)
// {
//     return numeroA + numeroB;
// }

// decimal Multiplicar(decimal numeroA, decimal numeroB)
// {
//     return numeroA * numeroB;
// }

// Console.Write("Digite o primeiro número: ");
// decimal primeiroNumero = decimal.Parse(Console.ReadLine()!);

// Console.Write("Digite o segundo número: ");
// decimal segundoNumero = decimal.Parse(Console.ReadLine()!);

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");
// Console.WriteLine($"{primeiroNumero} + {segundoNumero} = {Somar(primeiroNumero, segundoNumero)}");
// Console.WriteLine($"{primeiroNumero} x {segundoNumero} = {Multiplicar(primeiroNumero, segundoNumero)}");

//***************** Atividade 7 **********************

// decimal[] notas = new decimal[3];

// for (int i = 0; i < notas.Length; i++)
// {
//     Console.Write($"Digite a nota {i + 1}: ");
//     notas[i] = decimal.Parse(Console.ReadLine()!);
// }

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");

// for (int i = 0; i < notas.Length; i++)
// {
//     Console.WriteLine($"Nota {i + 1}: {notas[i]}");
// }

// decimal somaNotas = 0;

// foreach (decimal nota in notas)
// {
//     somaNotas += nota;
// }

// decimal media = somaNotas / notas.Length;

// Console.WriteLine(" ");
// Console.WriteLine($"Média das notas: {media:F2}");

//***************** Atividade 8 **********************

// int[] numeros = new int[5];

// for (int i = 0; i < numeros.Length; i++)
// {
//     Console.Write($"Digite o número {i + 1}: ");
//     numeros[i] = int.Parse(Console.ReadLine()!);
// }

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");

// int quantidadePares = 0;
// int maiorNumero = numeros[0];

// for (int i = 0; i < numeros.Length; i++)
// {
//     Console.WriteLine($"Número {i + 1}: {numeros[i]}");

//     if (numeros[i] % 2 == 0)
//     {
//         quantidadePares++;
//     }

//     if (numeros[i] > maiorNumero)
//     {
//         maiorNumero = numeros[i];
//     }
// }

// Console.WriteLine(" ");
// Console.WriteLine($"Quantidade de números pares: {quantidadePares}");
// Console.WriteLine($"Maior número informado: {maiorNumero}");

//***************** Atividade 9 **********************

// List<string> produtos = new List<string>();

// for (int i = 1; i <= 3; i++)
// {
//     Console.Write($"Digite o nome do produto {i}: ");
//     string? novoProduto = Console.ReadLine();
//     produtos.Add(novoProduto!);
// }

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");
// Console.WriteLine("Produtos cadastrados:");

// foreach (string produto in produtos)
// {
//     Console.WriteLine($"- {produto}");
// }

// Console.WriteLine(" ");
// Console.Write("Digite o nome do produto que deseja procurar: ");
// string? produtoProcurado = Console.ReadLine();

// if (produtos.Contains(produtoProcurado!))
// {
//     Console.WriteLine($"O produto {produtoProcurado} está na lista.");
// }
// else
// {
//     Console.WriteLine($"O produto {produtoProcurado} não está na lista.");
// }

// Console.WriteLine(" ");
// Console.Write("Digite o nome do produto que deseja remover: ");
// string? produtoRemovido = Console.ReadLine();

// if (produtos.Remove(produtoRemovido!))
// {
//     Console.WriteLine($"O produto {produtoRemovido} foi removido.");
// }
// else
// {
//     Console.WriteLine($"O produto {produtoRemovido} não foi encontrado na lista.");
// }

// Console.WriteLine(" ");
// Console.WriteLine("Lista atualizada:");

// foreach (string produto in produtos)
// {
//     Console.WriteLine($"- {produto}");
// }

//***************** Atividade 10 **********************

// List<string> produtos = new List<string>
// {
//     "Notebook",
//     "Mouse",
//     "Teclado",
//     "Monitor",
//     "Webcam"
// };

// Console.Write("Digite o nome ou parte do nome do produto: ");
// string? busca = Console.ReadLine();

// string? produtoEncontrado = produtos.Find(produto => produto.Contains(busca!));

// Console.WriteLine("||||||||||||||||||||||||||||||||||");
// Console.WriteLine(" ");

// if (produtoEncontrado != null)
// {
//     Console.WriteLine($"Produto encontrado: {produtoEncontrado}");
// }
// else
// {
//     Console.WriteLine("Nenhum produto foi localizado.");
// }

//***************** Atividade 10 (Desafio - sem diferenciar maiúsculas de minúsculas) **********************

List<string> produtos = new List<string>
{
    "Notebook",
    "Mouse",
    "Teclado",
    "Monitor",
    "Webcam"
};

Console.Write("Digite o nome ou parte do nome do produto: ");
string? busca = Console.ReadLine();

string? produtoEncontrado = produtos.Find(produto => produto.Contains(busca!, StringComparison.OrdinalIgnoreCase));

Console.WriteLine("||||||||||||||||||||||||||||||||||");
Console.WriteLine(" ");

if (produtoEncontrado != null)
{
    Console.WriteLine($"Produto encontrado: {produtoEncontrado}");
}
else
{
    Console.WriteLine("Nenhum produto foi localizado.");
}
