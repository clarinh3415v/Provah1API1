using Provah1API.Models;
using System.Collections.Generic;
using System.Linq;

namespace Provah1API.Repositories
{
    public class VisitaRepository : IVisitaRepository
    {
        private static List<Visita> visitas = new();

        public void Adicionar(Visita visita)
        {
            visitas.Add(visita);
        }

        public List<Visita> ListarPorProjeto(int numeroProjeto)
        {
            return visitas.Where(v => v.NumeroProjeto == numeroProjeto).ToList();
        }
    }
}
