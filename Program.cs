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

Console.Write("Digite o nome do produto: ");
string? produto = Console.ReadLine();

Console.Write("Digite a quantidade comprada: ");
int quantidadeProduto = int.Parse(Console.ReadLine()!);

Console.Write("Digite o valor unitário do produto: ");
decimal valorProduto = decimal.Parse(Console.ReadLine()!);

decimal valorTotal = valorProduto * quantidadeProduto;

Console.WriteLine($"Produto: {produto}");
Console.WriteLine($"Quantidade: {quantidadeProduto}");
Console.WriteLine($"Valor unitário do produto: {valorProduto}");
Console.WriteLine($"Valor total da compra: {valorTotal}");

//***************** Atividade 3 **********************




