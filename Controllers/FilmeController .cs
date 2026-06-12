using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AulaAPI2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilmeController : ControllerBase
    {
        private static List<Filme> Filmes = new List<Filme>()
        {
            new Filme { Id = 1, Titulo = "Interestelar", Diretor = "Christopher Nolan" },
            new Filme { Id = 2, Titulo = "O Senhor dos Anéis", Diretor = "Peter Jackson" },
            new Filme { Id = 3, Titulo = "Matrix", Diretor = "Lana Wachowski, Lilly Wachowski" }
        };

        // ///////////////////////////////////////////////////////// GET ///////////////////////////////////////////////////////////
        // 24) Crie um endpoint GET para listar filmes.
        [HttpGet("ListarFilmes")]
        public IActionResult ListarFilmes()
        {
            return Ok(Filmes);
        }

        // ///////////////////////////////////////////////////////// POST ///////////////////////////////////////////////////////////
        // 25) Crie um endpoint POST para cadastrar filme.
        [HttpPost("CadastrarFilme")]
        public IActionResult CadastrarFilme([FromBody] Filme novoFilme)
        {
            if (novoFilme == null)
            {
                return BadRequest(new { mensagem = "Dados inválidos." });
            }

            // Gerencia o ID automaticamente
            novoFilme.Id = Filmes.Any() ? Filmes.Max(f => f.Id) + 1 : 1;

            Filmes.Add(novoFilme);

            // Retorna o status 201 Created indicando onde o recurso pode ser consultado (simulado)
            return Created($"/Filme/ListarFilmes", novoFilme);
        }

        // ///////////////////////////////////////////////////////// PUT ///////////////////////////////////////////////////////////
        // 26) Crie um endpoint PUT para editar filme.
        [HttpPut("EditarFilme/{id}")]
        public IActionResult EditarFilme(int id, [FromBody] EditarFilmeRequest request)
        {
            var filme = Filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
            {
                return NotFound(new { mensagem = "Filme não encontrado." });
            }

            // Validação simples para evitar campos vazios
            if (string.IsNullOrEmpty(request.Titulo) || string.IsNullOrEmpty(request.Diretor))
            {
                return BadRequest(new { mensagem = "Título e Diretor são obrigatórios." });
            }

            // Atualiza as propriedades do filme localizado
            filme.Titulo = request.Titulo;
            filme.Diretor = request.Diretor;

            return Ok(filme);
        }

        // ///////////////////////////////////////////////////////// DELETE ///////////////////////////////////////////////////////////
        // 27) Crie um endpoint DELETE para excluir filme.
        [HttpDelete("ExcluirFilme/{id}")]
        public IActionResult ExcluirFilme(int id)
        {
            var filme = Filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
            {
                return NotFound(new { mensagem = "Filme não encontrado." });
            }

            Filmes.Remove(filme);

            return Ok(new { mensagem = $"Filme '{filme.Titulo}' excluído com sucesso." });
        }
    }

    // Modelo Principal
    public class Filme
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Diretor { get; set; } = string.Empty;
    }

    // DTO / Request de entrada exclusivo para a edição do Filme
    public class EditarFilmeRequest
    {
        public string Titulo { get; set; } = string.Empty;
        public string Diretor { get; set; } = string.Empty;
    }
}