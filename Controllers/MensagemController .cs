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
    public class MensagemController : ControllerBase
    {
        private static List<Mensagem> mensagems = new List<Mensagem>()
        {
            new Mensagem
            {
                MensagemEscrita = "Bem-vindo à API .NET 8"
            }
        };
        [HttpGet]
        public IActionResult ListaMensagens()
        {
            return Ok(mensagems);
        }
    }
}