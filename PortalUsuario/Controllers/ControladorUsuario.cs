using PortalUsuario.Entitites;
using PortalUsuario.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalUsuario.Controllers
{
    public class ControladorUsuario
    {
        public void ManutencaoDeUsuario()
        {
            Console.Clear();
            Console.WriteLine("==== MANUTENÇÃO DO USUÁRIO ==== ");
            Console.WriteLine("(1) - Criar Usuário\n(2) - Editar Usuário\n(3) - Excluir Usuário\n(4) - Consultar Usuário\n(5) - Menu Anterior");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("==== Criar Usuário ====\n");

                    var usuario = new Usuario();

                    Console.Write("INSIRA O NOME DO USUARIO......:");
                    usuario.Nome = Console.ReadLine() ?? string.Empty;

                    Console.Write("INSIRA A SENHA DO USUARIO......:");
                    usuario.Senha = Console.ReadLine() ?? string.Empty;

                    var usuarioRepository = new UsuarioRepository();
                    usuarioRepository.SalvarUsuario(usuario);

                    Console.WriteLine("\n=========================================");
                    Console.WriteLine("USUARIO CRIADO COM SUCESSO.");
                    Console.WriteLine("=========================================\n");
                    Program.VoltarAoMenu();
                    break;
                case "2":
                    Console.WriteLine("Editar Usuário");
                    break;
                case "3":
                    Console.WriteLine("Excluir Usuário");
                    break;
                case "4":
                    Console.WriteLine("Consultar Usuário");
                    break;
                case "5":
                    Program.VoltarAoMenu();
                    break;
                default:
                    Console.WriteLine("Opção inválida, tente novamente.");
                    break;
            }
        }

        public void OperacoesDeUsuario()
        {
            Console.WriteLine("==== OPERAÇÃO DO USUÁRIO ==== ");
            
        }

    }
}
