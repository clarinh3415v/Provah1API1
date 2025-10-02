using Provah1API.Models;
using System.Collections.Generic;

namespace Provah1API.Repositories
{
    public interface IProjetoRepository
    {
        bool Adicionar(Projeto projeto);
        List<Projeto> Listar();
        Projeto ObterPorNumero(int numero);
    }
}
