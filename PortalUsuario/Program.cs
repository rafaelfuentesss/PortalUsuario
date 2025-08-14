using PortalUsuario.Controllers;

class Program
{
    static void Main()
    {
        MenuPrincipal();
    }

    public static void MenuPrincipal()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==== BEM VINDO AO PORTAL DO USUÁRIO ====");
            Console.WriteLine("(1) - Manutenção do usuário");
            Console.WriteLine("(2) - Operações do usuário");

            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    new ControladorUsuario().ManutencaoDeUsuario();
                    break;
                case "2":
                    new ControladorUsuario().OperacoesDeUsuario();
                    break;
                default:
                    Console.WriteLine("Opção inválida! Pressione uma tecla...");
                    Console.ReadKey(true);
                    break;
            }
        }
    }

    // método que sempre volta ao menu principal
    public static void VoltarAoMenu()
    {
        Console.WriteLine("\nPressione qualquer tecla para voltar ao menu principal...");
        Console.ReadKey(true);
        MenuPrincipal();
    }
}
