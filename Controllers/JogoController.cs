using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AulaAPI2.Models;
using Microsoft.AspNetCore.Mvc;

namespace AulaAPI2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JogoController : ControllerBase
    {
        private static List<Jogo> Jogos = new List<Jogo>()
        {
            new Jogo { Id = 1, Titulo = "The Witcher 3", Plataforma = "PC/PS5/Xbox", AnoLancamento = 2015 },
            new Jogo { Id = 2, Titulo = "Elden Ring", Plataforma = "PC/PS5/Xbox", AnoLancamento = 2022 },
            new Jogo { Id = 3, Titulo = "Minecraft", Plataforma = "Multiplataforma", AnoLancamento = 2011 }
        };

        // ///////////////////////////////////////////////////////// GET (READ) ///////////////////////////////////////////////////////////

        // Lista todos os jogos cadastrados
        [HttpGet("ListaJogos")]
        public IActionResult ListaJogos()
        {
            return Ok(Jogos);
        }

        // Busca um jogo específico pelo Id
        [HttpGet("BuscarPorId/{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var jogo = Jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
            {
                return NotFound(new { mensagem = "Jogo não encontrado." });
            }

            return Ok(jogo);
        }

        // ///////////////////////////////////////////////////////// POST (CREATE) ///////////////////////////////////////////////////////////

        // Cadastra um novo jogo na lista
        [HttpPost("CadastrarJogo")]
        public IActionResult CadastrarJogo([FromBody] Jogo novoJogo)
        {
            if (novoJogo == null)
            {
                return BadRequest(new { mensagem = "Dados inválidos." });
            }

            // Atribui o ID de forma incremental e automática
            novoJogo.Id = Jogos.Any() ? Jogos.Max(j => j.Id) + 1 : 1;

            Jogos.Add(novoJogo);

            return CreatedAtAction(nameof(BuscarPorId), new { id = novoJogo.Id }, novoJogo);
        }

        // ///////////////////////////////////////////////////////// PUT (UPDATE) ///////////////////////////////////////////////////////////

        // Atualiza os dados de um jogo existente
        [HttpPut("AtualizarJogo/{id}")]
        public IActionResult AtualizarJogo(int id, [FromBody] AtualizarJogoRequest request)
        {
            var jogo = Jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
            {
                return NotFound(new { mensagem = "Jogo não encontrado." });
            }

            // Validação dos dados enviados no corpo da requisição
            if (string.IsNullOrEmpty(request.Titulo) || string.IsNullOrEmpty(request.Plataforma) || request.AnoLancamento <= 0)
            {
                return BadRequest(new { mensagem = "Título, Plataforma e Ano de Lançamento válidos são obrigatórios." });
            }

            // Modifica as propriedades do jogo encontrado na lista
            jogo.Titulo = request.Titulo;
            jogo.Plataforma = request.Plataforma;
            jogo.AnoLancamento = request.AnoLancamento;

            return Ok(jogo);
        }

        // ///////////////////////////////////////////////////////// DELETE ///////////////////////////////////////////////////////////

        // Remove o jogo da lista utilizando o Id
        [HttpDelete("ExcluirJogo/{id}")]
        public IActionResult ExcluirJogo(int id)
        {
            var jogo = Jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
            {
                return NotFound(new { mensagem = "Jogo não encontrado." });
            }

            Jogos.Remove(jogo);

            return Ok(new { mensagem = $"Jogo '{jogo.Titulo}' excluído com sucesso." });
        }
    }

    // DTO / Request para transferir os dados de atualização com segurança
    public class AtualizarJogoRequest
    {
        public string Titulo { get; set; } = string.Empty;
        public string Plataforma { get; set; } = string.Empty;
        public int AnoLancamento { get; set; }
    }
}