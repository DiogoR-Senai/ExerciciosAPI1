using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AulaAPI2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarroController : ControllerBase
    {
        private static List<Carro> Carros = new List<Carro>()
        {
            new Carro { Id = 1, Marca = "Ford", Modelo = "Focus", Ano = 2002 },
            new Carro { Id = 2, Marca = "Chevrolet", Modelo = "Astra", Ano = 2011 }
        };

        // ///////////////////////////////////////////////////////// GET (READ) ///////////////////////////////////////////////////////////

        // Lista todos os carros
        [HttpGet("ListaCarros")]
        public IActionResult ListaCarros()
        {
            return Ok(Carros);
        }

        // Busca um carro específico por Id
        [HttpGet("BuscarPorId/{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var carro = Carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
            {
                return NotFound(new { mensagem = "Carro não encontrado." });
            }

            return Ok(carro);
        }

        // ///////////////////////////////////////////////////////// POST (CREATE) ///////////////////////////////////////////////////////////

        // Cadastra um novo carro
        [HttpPost("CadastrarCarro")]
        public IActionResult CadastrarCarro([FromBody] Carro novoCarro)
        {
            if (novoCarro == null)
            {
                return BadRequest(new { mensagem = "Dados inválidos." });
            }

            // Gerencia o ID de forma automática e sequencial
            novoCarro.Id = Carros.Any() ? Carros.Max(c => c.Id) + 1 : 1;

            Carros.Add(novoCarro);

            return CreatedAtAction(nameof(BuscarPorId), new { id = novoCarro.Id }, novoCarro);
        }

        // ///////////////////////////////////////////////////////// PUT (UPDATE) ///////////////////////////////////////////////////////////

        // Atualiza os dados de um carro existente
        [HttpPut("AtualizarCarro/{id}")]
        public IActionResult AtualizarCarro(int id, [FromBody] AtualizarCarroRequest request)
        {
            var carro = Carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
            {
                return NotFound(new { mensagem = "Carro não encontrado." });
            }

            // Validação simples dos campos obrigatórios
            if (string.IsNullOrEmpty(request.Marca) || string.IsNullOrEmpty(request.Modelo) || request.Ano <= 0)
            {
                return BadRequest(new { mensagem = "Marca, Modelo e Ano válidos são obrigatórios." });
            }

            // Atualiza as propriedades do objeto encontrado
            carro.Marca = request.Marca;
            carro.Modelo = request.Modelo;
            carro.Ano = request.Ano;

            return Ok(carro);
        }

        // ///////////////////////////////////////////////////////// DELETE ///////////////////////////////////////////////////////////

        // Remove um carro da lista pelo Id
        [HttpDelete("ExcluirCarro/{id}")]
        public IActionResult ExcluirCarro(int id)
        {
            var carro = Carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
            {
                return NotFound(new { mensagem = "Carro não encontrado." });
            }

            Carros.Remove(carro);

            return Ok(new { mensagem = $"Carro '{carro.Modelo}' excluído com sucesso." });
        }
    }

    // Modelo da Entidade Carro atualizado com ID
    public class Carro
    {
        public int Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Ano { get; set; }
    }

    // Request de entrada (DTO) para isolar a atualização de dados
    public class AtualizarCarroRequest
    {
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Ano { get; set; }
    }
}