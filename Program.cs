//Screen Sound

//List<string> listaDasBandas = new List<string>{"Linkin Park", "Coldplay", "Imagine Dragons"};
Dictionary<string, List<int>> bandasAvaliacoes = new Dictionary<string, List<int>>();
bandasAvaliacoes.Add("Linkin Park", new List<int>{9, 10, 8});
bandasAvaliacoes.Add("Coldplay", new List<int>());
void ExibirLogo()
{
   string logo =(@"\r 
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░");
    Console.WriteLine($"\n {logo} \n");
}

void RegistrarBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao("Registro de Bandas");
    Console.WriteLine("Digite o nome da banda que deseja registrar:\n");
    string nomeBanda = Console.ReadLine()!;
    Console.WriteLine($"Banda {nomeBanda} registrada com sucesso!");
    //listaDasBandas.Add(nomeBanda);
    bandasAvaliacoes.Add(nomeBanda, new List<int>());
    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu principal...");
    Console.ReadKey();
    Thread.Sleep(2000);
    Console.Clear();
    ExibirOpcoesMenu();
}

void MostrarTodasBandas()
{
    Console.Clear();
    ExibirTituloDaOpcao("Bandas Registradas");
    Console.WriteLine("Exibindo todas as bandas registradas:\n");
  /*   for (int i=0; i<listaDasBandas.Count; i++)
    {
        Console.WriteLine($"Banda {i+1}: {listaDasBandas[i]}");
    foreach (string banda in listaDasBandas)
    {
        Console.WriteLine($"Banda: {banda}");
    }} */
    foreach (string banda in bandasAvaliacoes.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    


    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu principal...");
    Console.ReadKey();
    Console.Clear();
    ExibirOpcoesMenu();
}

void AvaliarBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao("Avaliar Bandas");
    Console.WriteLine("Digite o nome da banda que deseja avaliar:\n");
    string nomeBanda = Console.ReadLine()!;
    if (bandasAvaliacoes.ContainsKey(nomeBanda))
    {
        Console.WriteLine($"Qual a nota você deseja dar para a banda {nomeBanda}?");
        int nota = int.Parse(Console.ReadLine()!);
        bandasAvaliacoes[nomeBanda].Add(nota);
        Console.WriteLine($"\nA nota {nota} foi registrada com sucesso para a banda {nomeBanda}!");
        Console.WriteLine("\nPressione qualquer tecla para voltar ao menu principal...");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesMenu();
    }
    else
    {
        Console.WriteLine($"\nA banda {nomeBanda} não foi encontrada!");
        Console.WriteLine("\nPressione qualquer tecla para voltar ao menu principal...");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesMenu();
    }
}

void ExibirMediaBandas()
{
    Console.Clear();
    ExibirTituloDaOpcao("Média de Avaliações das Bandas");
    Console.WriteLine("Digite o nome da banda que deseja ver a média de avaliações:\n");
    string nomeBanda = Console.ReadLine()!;
    if (bandasAvaliacoes.ContainsKey(nomeBanda)){
        List<int> avaliacoes = bandasAvaliacoes[nomeBanda];
        if (avaliacoes.Count() > 0)
        {
            double media = avaliacoes.Average();
            Console.WriteLine($"\nA média de avaliações da banda {nomeBanda} é {media:F2}!");
            Console.WriteLine("\nPressione qualquer tecla para voltar ao menu principal...");
            Console.ReadKey();
            Console.Clear();
            ExibirOpcoesMenu();
        }
        else
        {
            Console.WriteLine($"\nA banda {nomeBanda} ainda não possui avaliações!");
            Console.WriteLine("\nPressione qualquer tecla para voltar ao menu principal...");
            Console.ReadKey();
            Console.Clear();
            ExibirOpcoesMenu();
        }
    }
}


void ExibirOpcoesMenu()
{
    ExibirLogo();
    Console.WriteLine("Digite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para mostrar todas as bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir a média de avaliações de uma banda");
    Console.WriteLine("Digite 0 para sair");

    Console.Write("\nOpção: ");

    int opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1:
            RegistrarBanda();
            break;
        case 2:
            MostrarTodasBandas();
            break;
        case 3:
            AvaliarBanda();
            break;
        case 4:
            ExibirMediaBandas();
            break;
        case 0:
            Console.WriteLine("Saindo..."); 
            break;
        default:
            Console.WriteLine("Opção inválida! Tente novamente.");
            ExibirOpcoesMenu(); 
            break;
    }

}

void ExibirTituloDaOpcao(string titulo)
{
    int quantidadeDeLetras = titulo.Length;
    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*');
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n");
}

ExibirOpcoesMenu();