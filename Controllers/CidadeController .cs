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
    public class CidadeController : ControllerBase
    {
                private static List<Cidade> Cidades = new List<Cidade>()
        {
            new Cidade
            {
                Nome = "Caxias Do Sul",
                Populacao = 200000
            },
            new Cidade
            {
                Nome = "Porto Alegre",
                Populacao = 500000
            },
        };

        [HttpGet]
        public IActionResult ListaCidades()
        {
            return Ok(Cidades);
        }
    }
}