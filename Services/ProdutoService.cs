using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AulaAPI2.Services
{
    public class ProdutoService
    {
        public string ValidarEAtualizarProduto(Produto produtoExistente, string novoNome, decimal novoPreco, int novoEstoque)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
            {
                return "O nome do produto não pode ser vazio.";
            }

            if (novoPreco <= 0)
            {
                return "O preço do produto deve ser maior que zero.";
            }

            if (novoEstoque <= 0)
            {
                return "O estoque do produto deve ser maior que zero.";
            }

            produtoExistente.Nome = novoNome;
            produtoExistente.Preco = novoPreco;
            produtoExistente.Estoque = novoEstoque;

            return string.Empty;
        }
    }
}