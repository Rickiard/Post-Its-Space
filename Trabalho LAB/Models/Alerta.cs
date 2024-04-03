using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_LAB.Models
{

    public class Alerta
    {
        public int Id { get; set; }
        public string Mensagem { get; set; }
        public DateTime DataHora { get; set; }
        public TipoAlerta Tipo { get; set; } // nao faço ideia do que é o tipo ou a que se refere
        public bool desligado { get; set; }

        public Alerta() { }

        public enum TipoAlerta
        {
            Email,
            Notificacao
        }

    }
}