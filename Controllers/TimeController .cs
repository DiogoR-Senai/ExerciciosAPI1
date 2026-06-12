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
    public class TimeController : ControllerBase
    {
        private static List<Time> Times = new List<Time>()
        {
            new Time
            {
                Nome = "Grêmio"
            },
            new Time
            {
                Nome = "Internacional"
            },
            new Time
            {
                Nome = "juventude"
            }
        };
        [HttpGet]
        public IActionResult ListaTimes()
        {
            return Ok(Times);
        }
    }
}