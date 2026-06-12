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
    public class UsuarioController : ControllerBase
    {
        private static List<Usuario> Usuarios = new List<Usuario>()
        {
            new Usuario
            {
                Nome = "Diogo",
                Idade = 21,
            },
            new Usuario
            {
                Nome = "Lulu",
                Idade = 18
            }
        };
        [HttpGet]
        public IActionResult ListaUsuarios()
        {
            return Ok(Usuarios);
        }
    }
}