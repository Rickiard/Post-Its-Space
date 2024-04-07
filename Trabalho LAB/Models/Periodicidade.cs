using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_LAB.Models
{
    public class Periodicidade
    {
        public int Id { get; set; }
        public Choice Tipo { get; set; }
        //public DateTime DiasSemana { get; set; }
        public DayOfWeek[] DiasSemana { get; set; }

        public enum Choice
        {
            Diaria,
            UmaVez,
            _2semanas,
            _3semanas,
            Semanal,
            Mensal,
            Anual
        }

        public Periodicidade() 
        {
            DiasSemana = new DayOfWeek[7]; //inicializar a variavel no construtor 
        }
    }
}
