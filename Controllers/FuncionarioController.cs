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
    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> Funcionarios = new List<Funcionario>()
        {
            new Funcionario
            {
                Id = 1,
                Nome = "Diogo",
                Salario = 1500
            },
            new Funcionario
            {
                Id = 2,
                Nome = "Thiago",
                Salario = 7000
            }
        };
        [HttpGet("BuscarPorId/{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var Funcionario = Funcionarios.FirstOrDefault(p => p.Id == id);

            if (Funcionario == null)
            {
                return NotFound(new { mensagem = "Funcionario não encontrado." });
            }

            return Ok(Funcionario);
        }

        ///////////////////////////////////////////////////////// POST ///////////////////////////////////////////////////////////

        [HttpPost("CadastrarFuncionario")]

        public IActionResult CadastrarFuncionario([FromBody] Funcionario novoFuncionario)
        {
            if (novoFuncionario == null)
            {
                return BadRequest(new { mensagem = "Dados inválidos." });
            }

            novoFuncionario.Id = Funcionarios.Any() ? Funcionarios.Max(f => f.Id) + 1 : 1;

            Funcionarios.Add(novoFuncionario);

            return Created($"/Funcionario/BuscarPorId/{novoFuncionario.Id}",novoFuncionario);
        }

    }
}