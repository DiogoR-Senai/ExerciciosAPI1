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
    public class StatusController : ControllerBase
    {
        private static List<Status> Status = new List<Status>()
        {
            new Status
            {
                StatusM = "Online"
            }
        };
        [HttpGet]
        public IActionResult ListaStatus()
        {
            return Ok(Status);
        }
    }
}