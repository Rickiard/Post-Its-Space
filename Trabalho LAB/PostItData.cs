using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_LAB
{
    public class PostItData
    {
        public string Titulo { get; set; }
        public string Nota { get; set; }
        public int Estado { get; set; }
        public string Favorito { get; set; }
        public string DataHoraInicio { get; set; }
        public string DataHoraFim { get; set; }
        public string PeriodicidadeImportancia { get; set; }
        public string Notificacao { get; set; }

        public PostItData(string _Titulo, string _Nota, int _Estado, string _Favorito, string _DataHoraInicio, string _DataHoraFim, string _PeriodicidadeImportancia, string _Notificacao)
        { 
            Titulo = _Titulo;
            Nota = _Nota;
            Estado = _Estado;
            Favorito = _Favorito;
            DataHoraInicio = _DataHoraInicio;
            DataHoraFim = _DataHoraFim;
            PeriodicidadeImportancia = _PeriodicidadeImportancia;
            Notificacao = _Notificacao;
        }

        public PostItData(string str)
        {
            string[] parts = str.Split(','); // Supondo que os atributos são separados por vírgulas

            if (parts.Length >= 8)
            {
                Titulo = parts[0];
                Nota = parts[1];
                Estado = int.Parse(parts[2]);
                Favorito = parts[3];
                DataHoraInicio = parts[4];
                DataHoraFim = parts[5];
                PeriodicidadeImportancia = parts[6];
                Notificacao = parts[7];
            }
        }
    }
}
