using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Threading.Tasks;
using AulaAPI2.Models;
using AulaAPI2.Services;
using Microsoft.AspNetCore.Mvc;

namespace AulaAPI2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> Alunos = new List<Aluno>()
        {
            new Aluno
            {
                Id = 1,
                Nome = "Diogo",
                Idade = 21,
            },
            new Aluno
            {
                Id = 2,
                Nome = "Sanches",
                Idade = 17,
            }
        };
        [HttpGet]
        public IActionResult ListaAlunos()
        {
            return Ok(Alunos);
        }

        private readonly AlunoService _AlunoService = new AlunoService();

        ///////////////////////////////////////////////////////// POST ///////////////////////////////////////////////////////////

        [HttpPost("CadastrarAluno")]
        public IActionResult CadastrarAluno([FromBody] Aluno novoAluno)
        {
            if (novoAluno == null)
            {
                return BadRequest(new { mensagem = "Dados inválidos." });
            }

            Alunos.Add(novoAluno);

            return Created($"/Aluno/ListaAlunos/{novoAluno.Nome}", novoAluno);
        }

        ///////////////////////////////////////////////////////// PUT ///////////////////////////////////////////////////////////

        [HttpPut("AtualizarAluno/{id}")]
        public IActionResult AtualizarAluno(int id, [FromBody] AtualizarAlunoRequest request)
        {
            // Certo: Compara o Id da URL com o Id do aluno na lista
            var aluno = Alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
            {
                return NotFound(new { mensagem = "Aluno não encontrado." });
            }

            // Passa o nome vindo do request para o seu serviço atualizar
            string erroValidacao = _AlunoService.ValidarEAtualizarAluno(aluno, request.Nome, request.Idade);

            if (!string.IsNullOrEmpty(erroValidacao))
            {
                return BadRequest(new { mensagem = erroValidacao });
            }

            // Atualiza a idade também
            aluno.Idade = request.Idade;

            return Ok(aluno);
        }

        public class AtualizarAlunoRequest
        {
            public string Nome { get; set; } = string.Empty;
            public int Idade { get; set; }
        }

        ///////////////////////////////////////////////////////// DELETE ///////////////////////////////////////////////////////////

        [HttpDelete("ExcluirAluno/{id}")]
        public IActionResult ExcluirAluno(int id)
        {
            var aluno = Alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
            {
                return NotFound(new { mensagem = "Aluno não encontrado." });
            }

            Alunos.Remove(aluno);

            return Ok(new { mensagem = $"Aluno '{aluno.Nome}' removido com sucesso." });
        }
        
    }
}