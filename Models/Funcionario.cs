using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AulaAPI2.Models
{
    public class Funcionario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Salario { get; set; }
    }
}