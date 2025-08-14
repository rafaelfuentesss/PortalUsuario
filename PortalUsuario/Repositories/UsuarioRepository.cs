using PortalUsuario.Entitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalUsuario.Repositories
{
    public class UsuarioRepository
    {
        public void SalvarUsuario(Usuario usuario)
        {
            var streamWriter = new StreamWriter("C:\\temp\\usuarios.txt", true);
            streamWriter.WriteLine(usuario.Id);
            streamWriter.WriteLine(usuario.Nome);
            streamWriter.WriteLine(usuario.Senha);
            streamWriter.WriteLine(usuario.DataDeCriacao);

            streamWriter.Close();
        }
    }
}
