using ead_04._12;

Produto produto = new Produto();

produto = null;
int escolha = 0;

while (escolha != 4)
{

    Console.WriteLine("escolha uma opçao do menu abaixo: ");
    Console.WriteLine("1 - Cadastrar produto");
    Console.WriteLine("2 - Exibir produto");
    Console.WriteLine("3 - Exibir valor total em estoque");
    Console.WriteLine("4 - Sair");

    escolha = int.Parse(Console.ReadLine());

    switch (escolha)
    {
        case 1:

            produto = new Produto();

            Console.WriteLine("Insira o nome do produto: ");
            produto.Nome = Console.ReadLine();

            Console.WriteLine("Insira o preço do produto: ");
            produto.Preco = double.Parse(Console.ReadLine());

            Console.WriteLine("Insira a quantidade que deseja em estoque: ");
            produto.Quantidade = int.Parse(Console.ReadLine());
            break;

        case 2:
            if (produto == null)
            {
                Console.WriteLine("Produto ainda nao cadastrado!");
            }
            else
            {
                Console.WriteLine($"Você quer: {produto.Nome}, {produto.Quantidade} em estoque, R$ {produto.Preco}");
            }
            break;

        case 3:
            if (produto == null)
            {
                Console.WriteLine("Produto ainda nao cadastrado!");
            }
            else
            {
                Console.WriteLine($"O valor total da sua compra é: {produto.ValorTotal()}");
            }
            break;

        case 4:
        default:
            Console.WriteLine("programa encerrado.");
            break;

    }
}