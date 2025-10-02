using Provah1API.Models;

using Provah1API.Models;
using System.Collections.Generic;
using System.Linq;

namespace Provah1API.Repositories
{
    public class ProjetoRepository : IProjetoRepository
    {
        private static List<Projeto> projetos = new();

        public bool Adicionar(Projeto projeto)
        {
            if (projetos.Any(p => p.NumeroProjeto == projeto.NumeroProjeto))
                return false; 

            projetos.Add(projeto);
            return true;
        }

        public List<Projeto> Listar()
        {
            return projetos;
        }

        public Projeto ObterPorNumero(int numero)
        {
            return projetos.FirstOrDefault(p => p.NumeroProjeto == numero);
        }
    }
}
