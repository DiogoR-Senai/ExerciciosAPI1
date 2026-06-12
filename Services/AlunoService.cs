using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AulaAPI2.Models;

namespace AulaAPI2.Services
{
    public class AlunoService
    {
        public string ValidarEAtualizarAluno(Aluno alunoExistente, string novoNome, int novaIdade)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
            {
                return "O nome do produto não pode ser vazio.";
            }

            if (novaIdade <= 0)
            {
                return "A idade do aluno deve ser maior que zero.";
            }

            alunoExistente.Nome = novoNome;
            alunoExistente.Idade = novaIdade;

            return string.Empty;
        }
    }
}