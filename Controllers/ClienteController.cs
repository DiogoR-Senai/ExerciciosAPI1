using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AulaAPI2.Models;
using Microsoft.AspNetCore.Mvc;
using AulaAPI2.Services;

namespace AulaAPI2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClienteController : ControllerBase
    {
        private static List<Cliente> Clientes = new List<Cliente>()
        {
            new Cliente
            {
                Id = 1,
                Nome = "Diogo",
            },
            new Cliente
            {
                Id = 2,
                Nome = "Thiago",
            }
        };
        private readonly ClienteService _clienteService = new ClienteService();

        [HttpGet("BuscarPorId/{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var Cliente = Clientes.FirstOrDefault(p => p.Id == id);

            if (Cliente == null)
            {
                return NotFound(new { mensagem = "Cliente não encontrado." });
            }

            return Ok(Cliente);
        }

        ///////////////////////////////////////////////////////// POST ///////////////////////////////////////////////////////////

        [HttpPost("CadastrarCliente")]

        public IActionResult CadastrarCliente([FromBody] Cliente novoCliente)
        {
            if (novoCliente == null)
            {
                return BadRequest(new { mensagem = "Dados inválidos." });
            }

            novoCliente.Id = Clientes.Any() ? Clientes.Max(c => c.Id) + 1 : 1;

            Clientes.Add(novoCliente);

            return Created($"/Cliente/BuscarPorId/{novoCliente.Id}", novoCliente);
        }

        ///////////////////////////////////////////////////////// PUT ///////////////////////////////////////////////////////////

        [HttpPut("AtualizarCliente/{id}")]
        public IActionResult AtualizarCliente(int id, [FromBody] AtualizarClienteRequest request)
        {
            var cliente = Clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null)
            {
                return NotFound(new { mensagem = "Cliente não encontrado." });
            }

            string erroValidacao = _clienteService.ValidarEAtualizarCliente(cliente, request.Nome);

            if (!string.IsNullOrEmpty(erroValidacao))
            {
                return BadRequest(new { mensagem = erroValidacao });
            }

            return NoContent();
        }

        ///////////////////////////////////////////////////////// DELETE ///////////////////////////////////////////////////////////

        [HttpDelete("ExcluirCliente/{id}")]
        public IActionResult ExcluirCliente(int id)
        {
            var cliente = Clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound(new { mensagem = "Cliente não encontrado." });
            }

            Clientes.Remove(cliente);

            return Ok(new { mensagem = $"Cliente '{cliente.Nome}' excluído com sucesso." });
        }

        public class AtualizarClienteRequest
        {
            public string Nome { get; set; } = string.Empty;
        }

    }
}