using PortalUsuario.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalUsuario.Entitites
{
    public class Usuario
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public DateTime DataDeCriacao { get; set; } = DateTime.Now;
        public StatusEnum Status { get; set; } = StatusEnum.TrocarDeSenha;
    }
}
