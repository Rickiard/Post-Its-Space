using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_LAB.Models
{
    public class Tarefa
    {
        public int id { get; set; }
        public string titulo { get; set; }
        public string descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public string NivelImportancia { get; set; } // fazer com class enum 
        public string estado { get; set; }
        public Periodicidade periodicidade { get; set; }
        public Alerta alertaAtencipacao { get; set; }
        public Alerta alertaExecucao { get; set; }



        public Tarefa() { }
    }
}
