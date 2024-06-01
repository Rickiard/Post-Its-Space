using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Trabalho_LAB
{
    /// <summary>
    /// Lógica interna para View_Arquivados.xaml
    /// </summary>
    public partial class View_Arquivados : Window
    {
        private App app;
        public List<Post_It> arquivados;

        public View_Arquivados()
        {
            app = App.Current as App;
            arquivados = new List<Post_It>();

            InitializeComponent();

            app.model.ArquivarPostIt += Model_ArquivarPostIt;
            app.model.AplicarFiltroArquivados += Model_AplicarFiltroArquivados;
            app.model.AtualizarCalendarioArquivados += Model_AtualizarCalendarioArquivados;
            app.model.RemoverFromList += Model_RemoverFromList;
        }

        private void Model_RemoverFromList(List<Post_It> selecionados)
        {
            foreach (var postItToRemove in selecionados)
            {
                foreach(var arquivado in arquivados)
                {
                    if (arquivado.data.Id == postItToRemove.data.Id)
                    {
                        arquivados.Remove(arquivado);
                        break;
                    }
                }
            }

            lbPostItsArquivados.ItemsSource = null;
            lbPostItsArquivados.ItemsSource = arquivados;
        }

        public void Model_AtualizarCalendarioArquivados(List<Post_It> post_Its)
        {
            foreach (Post_It post_It in post_Its)
            {
                calendar.BlackoutDates.Add(new(DateTime.Parse(post_It.data.DataHoraAtual)));
            }
        }

        private void Model_AplicarFiltroArquivados(string importancia, string estado, string lembrete, string titulo, string dataDe, string dataAte)
        {
            List<Post_It> filtrado = new List<Post_It>();

            // Parse dates
            DateTime.TryParse(dataDe, out DateTime dateFrom);
            DateTime.TryParse(dataAte, out DateTime dateTo);

            // Add items that match the filter criteria
            foreach (Post_It post_It in arquivados)
            {
                bool match = true;

                // Check importance
                if (!string.IsNullOrEmpty(importancia))
                {
                    var PerIm = post_It.data.PeriodicidadeImportancia.Split(" - ");
                    match &= PerIm[1].Equals(importancia, StringComparison.OrdinalIgnoreCase);
                }

                // Check estado
                if (!string.IsNullOrEmpty(estado))
                {
                    switch (estado)
                    {
                        case "Por Iniciar":
                            match &= post_It.data.Estado == 0;
                            break;
                        case "Em Execução":
                            match &= post_It.data.Estado == 1;
                            break;
                        case "Terminada":
                            match &= post_It.data.Estado == 2;
                            break;
                    }
                }

                // Check lembrete
                if (!string.IsNullOrEmpty(lembrete))
                {
                    if (lembrete == "Não")
                    {
                        if (post_It.data.Notificacao == "Nada")
                            match &= true;
                        else
                            match &= false;
                    }
                    else
                    {
                        if (post_It.data.Notificacao == "EmailNotificacao" || post_It.data.Notificacao == "Notificacao" || post_It.data.Notificacao == "Email")
                            match &= true;
                        else
                            match &= false;
                    }
                }

                // Check titulo
                if (!string.IsNullOrEmpty(titulo))
                {
                    match &= post_It.data.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase);
                }
                // Check date range
                if (dateFrom != DateTime.MinValue)
                {
                    DateTime postDateTo = DateTime.Parse(post_It.data.DataHoraFim).Date; // Use only the date part
                    match &= postDateTo <= dateTo.Date; // Compare with the date part of dateTo
                }
                if (dateTo != DateTime.MinValue)
                {
                    DateTime postDateFrom = DateTime.Parse(post_It.data.DataHoraInicio).Date; // Use only the date part
                    match &= postDateFrom >= dateFrom.Date; // Compare with the date part of dateFrom
                }

                if (match)
                {
                    filtrado.Add(post_It);
                }
            }

            lbPostItsArquivados.ItemsSource = null;
            lbPostItsArquivados.ItemsSource = filtrado;
        }

        private void Model_ArquivarPostIt(Post_It post_It)
        {
            post_It.BtnEditarVisibility = Visibility.Collapsed;
            post_It.BtnFavoritoVisibility = Visibility.Collapsed;

            arquivados.Add(post_It);
           
            arquivados = app.model.OrdenarPostIts(arquivados);

            lbPostItsArquivados.ItemsSource = null;
            lbPostItsArquivados.ItemsSource = arquivados;
        }
    }
}
