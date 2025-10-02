using Microsoft.AspNetCore.Mvc;
using Provah1API.Models;
using Provah1API.Repositories;

namespace Provah1API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitaController : ControllerBase
    {
        private readonly IVisitaRepository _repoVisita;
        private readonly IProjetoRepository _repoProjeto;

        public VisitaController(IVisitaRepository repoVisita, IProjetoRepository repoProjeto)
        {
            _repoVisita = repoVisita;
            _repoProjeto = repoProjeto;
        }

        // c) POST - registrar visita
        [HttpPost]
        public IActionResult Registrar([FromBody] Visita visita)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var projeto = _repoProjeto.ObterPorNumero(visita.NumeroProjeto);

            if (projeto == null)
                return NotFound("Projeto não encontrado!");

            _repoVisita.Adicionar(visita);
            return Ok("Visita registrada com sucesso!");
        }

        // d) GET - visitas por projeto
        [HttpGet("{numeroProjeto}")]
        public IActionResult ListarPorProjeto(int numeroProjeto)
        {
            var visitas = _repoVisita.ListarPorProjeto(numeroProjeto);
            return Ok(visitas);
        }
    }
}
