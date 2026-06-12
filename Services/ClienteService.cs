using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AulaAPI2.Models;

namespace AulaAPI2.Services
{
    public class ClienteService
    {
        public string ValidarEAtualizarCliente(Cliente clienteExistente, string novoNome)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
            {
                return "O nome do cliente não pode ser vazio.";
            }

            clienteExistente.Nome = novoNome;

            return string.Empty;
        }
    }
}