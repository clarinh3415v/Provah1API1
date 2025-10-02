using Provah1API.Models;
using System.Collections.Generic;

namespace Provah1API.Repositories
{
    public interface IVisitaRepository
    {
        void Adicionar(Visita visita);
        List<Visita> ListarPorProjeto(int numeroProjeto);
    }
}
