using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AulaAPI2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LivroController : ControllerBase
    {
        private static List<Livro> Livros = new List<Livro>()
        {
            new Livro { Id = 1, Nome = "Clean Code" },
            new Livro { Id = 2, Nome = "Dom Casmurro" },
            new Livro { Id = 3, Nome = "O Hobbit" }
        };

        // ///////////////////////////////////////////////////////// GET (READ) ///////////////////////////////////////////////////////////

        // Busca todos os livros
        [HttpGet("ListarLivros")]
        public IActionResult Listalivros()
        {
            return Ok(Livros);
        }

        // Busca um livro por Id
        [HttpGet("BuscarPorId/{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var livro = Livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
            {
                return NotFound(new { mensagem = "Livro não encontrado." });
            }

            return Ok(livro);
        }

        // ///////////////////////////////////////////////////////// POST (CREATE) ///////////////////////////////////////////////////////////

        // Cadastra um novo livro
        [HttpPost("CadastrarLivros")]
        public IActionResult Cadastrarlivros([FromBody] Livro novoLivro)
        {
            if (novoLivro == null)
            {
                return BadRequest(new { mensagem = "Dados inválidos." });
            }

            // Garante a geração do ID automático sequencial
            novoLivro.Id = Livros.Any() ? Livros.Max(l => l.Id) + 1 : 1;

            Livros.Add(novoLivro);

            return CreatedAtAction(nameof(BuscarPorId), new { id = novoLivro.Id }, novoLivro);
        }

        // ///////////////////////////////////////////////////////// PUT (UPDATE) ///////////////////////////////////////////////////////////

        // Edita um livro existente pelo Id
        [HttpPut("AtualizarLivro/{id}")]
        public IActionResult AtualizarLivro(int id, [FromBody] AtualizarLivroRequest request)
        {
            var livro = Livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
            {
                return NotFound(new { mensagem = "Livro não encontrado." });
            }

            if (string.IsNullOrEmpty(request.Nome))
            {
                return BadRequest(new { mensagem = "O nome do livro é obrigatório." });
            }

            // Atualiza o nome do livro encontrado
            livro.Nome = request.Nome;

            return Ok(livro);
        }

        // ///////////////////////////////////////////////////////// DELETE ///////////////////////////////////////////////////////////

        // Remove um livro pelo Id
        [HttpDelete("ExcluirLivro/{id}")]
        public IActionResult ExcluirLivro(int id)
        {
            var livro = Livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
            {
                return NotFound(new { refinement = "Livro não encontrado." });
            }

            Livros.Remove(livro);

            return Ok(new { mensagem = $"Livro '{livro.Nome}' excluído com sucesso." });
        }
    }

    public class Livro
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
    }

    public class AtualizarLivroRequest
    {
        public string Nome { get; set; } = string.Empty;
    }
}