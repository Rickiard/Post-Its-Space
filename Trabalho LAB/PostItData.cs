using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Trabalho_LAB
{
    public class PostItData
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; }
        public string Nota { get; set; }
        public int Estado { get; set; }
        public string Favorito { get; set; }
        public string DataHoraInicio { get; set; }
        public string DataHoraAtual {  get; set; }
        public string DataHoraFim { get; set; }
        public string PeriodicidadeImportancia { get; set; }
        public string Notificacao { get; set; }
        public SolidColorBrush Cor { get; set; }

        public PostItData(string _Titulo, string _Nota, int _Estado, string _Favorito, string _DataHoraInicio, string _DataHoraFim, string _PeriodicidadeImportancia, string _Notificacao)
        {
            Id = Guid.NewGuid(); 
            Titulo = _Titulo;
            Nota = _Nota;
            Estado = _Estado;
            Favorito = _Favorito;
            DataHoraInicio = _DataHoraInicio;
            DataHoraFim = _DataHoraFim;
            PeriodicidadeImportancia = _PeriodicidadeImportancia;
            
            var PerIm = PeriodicidadeImportancia.Split(" - ");

            switch(PerIm[0])
            {
                case "Uma vez":
                    DataHoraAtual = DataHoraFim;
                    break;
                case "Diária":
                    DataHoraAtual = DataHoraInicio;
                    break;
                case "Semanal":
                    DataHoraAtual = DataHoraInicio;
                    break;
            }

            Notificacao = _Notificacao;
            Cor = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99));
        }

        public PostItData(string _Titulo, string _Nota, int _Estado, string _Favorito, string _DataHoraInicio, string _DataHoraAtual, string _DataHoraFim, string _PeriodicidadeImportancia, string _Notificacao)
        {
            Id = Guid.NewGuid();
            Titulo = _Titulo;
            Nota = _Nota;
            Estado = _Estado;
            Favorito = _Favorito;
            DataHoraInicio = _DataHoraInicio;
            DataHoraFim = _DataHoraFim;
            PeriodicidadeImportancia = _PeriodicidadeImportancia;
            DataHoraAtual = _DataHoraAtual;
            Notificacao = _Notificacao;
            Cor = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99));
        }

        public PostItData(string _Id, string _Titulo, string _Nota, int _Estado, string _Favorito, string _DataHoraInicio, string _DataHoraAtual, string _DataHoraFim, string _PeriodicidadeImportancia, string _Notificacao)
        {
            Id = Guid.Parse(_Id);
            Titulo = _Titulo;
            Nota = _Nota;
            Estado = _Estado;
            Favorito = _Favorito;
            DataHoraInicio = _DataHoraInicio;
            DataHoraFim = _DataHoraFim;
            PeriodicidadeImportancia = _PeriodicidadeImportancia;
            DataHoraAtual = _DataHoraAtual;
            Notificacao = _Notificacao;
            Cor = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99));
        }

        public PostItData(PostItData data)
        {
            Id = data.Id;
            Titulo = data.Titulo;
            Nota = data.Nota;
            Estado = data.Estado;
            Favorito = data.Favorito;
            DataHoraInicio = data.DataHoraInicio;
            DataHoraFim = data.DataHoraFim;
            PeriodicidadeImportancia = data.PeriodicidadeImportancia;
            DataHoraAtual = data.DataHoraAtual;
            Notificacao = data.Notificacao;
            Cor = data.Cor;
        }
    }
}
