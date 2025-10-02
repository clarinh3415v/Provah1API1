using Microsoft.AspNetCore.Mvc;
using Provah1API.Models;
using Provah1API.Repositories;

namespace Provah1API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjetoController : ControllerBase
    {
        private readonly IProjetoRepository _repo;

        public ProjetoController(IProjetoRepository repo)
        {
            _repo = repo;
        }

        
        [HttpPost]
        public IActionResult Cadastrar([FromBody] Projeto projeto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sucesso = _repo.Adicionar(projeto);

            if (!sucesso)
                return BadRequest("Já existe um projeto com este número!");

            return Ok("Projeto cadastrado com sucesso!");
        }

        
        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_repo.Listar());
        }
    }
}
