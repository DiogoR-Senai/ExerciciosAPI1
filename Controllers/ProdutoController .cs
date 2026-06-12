using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AulaAPI2.Services;

namespace AulaAPI2
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> Produtos = new List<Produto>()
        {
            new Produto { Id = 1, Nome = "TV", Preco = 1600, Estoque = 0},
            new Produto { Id = 2, Nome = "Mouse", Preco = 300, Estoque = 0 },
            new Produto { Id = 3, Nome = "Caneta", Preco = 3, Estoque = 0 }
        };

        // >>> A LINHA FALTANTE ENTRA BEM AQUI: <<<
        private readonly ProdutoService _produtoService = new ProdutoService();


        // Busca Todos os Produtos
        [HttpGet]
        public IActionResult ListaProdutos()
        {
            return Ok(Produtos);
        }

        //Busca o Produto por Id
        [HttpGet("BuscarPorId/{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var produto = Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound(new { mensagem = "Produto não encontrado." });
            }

            return Ok(produto);
        }

        // Busca produtos acima de 100 Reais!
        [HttpGet("BuscarProdutoAcimaDe100")]
        public IActionResult BuscarProdutoAcimaDe100()
        {
            var produtosFiltrados = Produtos.Where(p => p.Preco > 100).ToList();

            if (!produtosFiltrados.Any())
            {
                return NotFound(new { mensagem = "Nenhum produto acima de 100 reais foi encontrado." });
            }

            return Ok(produtosFiltrados);
        }

        // Busca produtos pelo Nome!
        [HttpGet("BuscarPorNome/{nome}")]
        public IActionResult BuscarPorNome(string nome)
        {
            var produto = Produtos.FirstOrDefault(p => p.Nome == nome);

            if (produto == null)
            {
                return NotFound(new { mensagem = "Produto não encontrado." });
            }

            return Ok(produto);
        }

        ///////////////////////////////////////////////////////// POST ///////////////////////////////////////////////////////////

        [HttpPost("CadastrarProduto")]
        public IActionResult CadastrarProduto([FromBody] Produto novoProduto)
        {
            if (novoProduto == null)
            {
                return BadRequest(new { mensagem = "Dados inválidos." });
            }

            novoProduto.Id = Produtos.Any() ? Produtos.Max(p => p.Id) + 1 : 1;

            Produtos.Add(novoProduto);

            return CreatedAtAction(nameof(BuscarPorId), new { id = novoProduto.Id }, novoProduto);
        }

        ///////////////////////////////////////////////////////// PUT ///////////////////////////////////////////////////////////

        [HttpPut("AtualizarProduto/{id}")]
        public IActionResult AktualizarProduto(int id, [FromBody] AtualizarProdutoRequest request)
        {
            var produto = Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return NotFound(new { mensagem = "Produto não encontrado." });
            }

            string erroValidacao = _produtoService.ValidarEAtualizarProduto(produto, request.Nome, request.Preco, request.Estoque);

            if (!string.IsNullOrEmpty(erroValidacao))
            {
                return BadRequest(new { mensagem = erroValidacao });
            }

            return Ok(produto);

        }

        // ///////////////////////////////////////////////////////// DELETE ///////////////////////////////////////////////////////////

        [HttpDelete("RemoverProduto/{id}")]
        public IActionResult RemoverProduto(int id)
        {
            var produto = Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound(new { mensagem = "Produto não encontrado." });
            }

            Produtos.Remove(produto);

            return Ok(new { mensagem = $"Produto '{produto.Nome}' removido com sucesso." });
        }

        // ///////////////////////////////////////////////////////// DELETE ALL ///////////////////////////////////////////////////////////

        [HttpDelete("ApagarTodosProdutos")]
        public IActionResult ApagarTodosProdutos()
        {
            // Verifica se a lista já está vazia antes de tentar limpar
            if (!Produtos.Any())
            {
                return BadRequest(new { mensagem = "A lista de produtos já está vazia." });
            }

            // Remove todos os elementos da lista estática
            Produtos.Clear();

            // Retorna sucesso confirmando a limpeza
            return Ok(new { mensagem = "Todos os produtos foram removidos com sucesso." });
        }
    }

    public class AtualizarProdutoRequest
    {
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
    }
}