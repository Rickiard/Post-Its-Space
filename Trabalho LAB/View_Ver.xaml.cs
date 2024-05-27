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
using System.Xml;
using Microsoft.Toolkit.Uwp.Notifications; // Namespace para notificações de toast

namespace Trabalho_LAB
{
    /// <summary>
    /// Lógica interna para View_Ver.xaml
    /// </summary>
    public partial class View_Ver : Window
    {
        private App app;
        public List<Post_It> post_Its;

        public View_Ver()
        {
            InitializeComponent();

            app = App.Current as App;
            post_Its = new List<Post_It>();

            app.model.AdicionarPostIt += Model_AdicionarPostIt;
            app.model.AplicarFiltro += Model_AplicarFiltro;
            app.model.EditarPostIt += Model_EditarPostIt;
        }

        private void Model_EditarPostIt(Post_It post_It)
        {
            PostItData postItData = null;
            Post_It Atual; 

            foreach(Post_It post in post_Its)
            {
                if(post == post_It)
                {
                    if (app.editar.Diaria.IsChecked == true)
                    {
                        if (app.editar.email.IsChecked == true && app.editar.notificaçao.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Diaria - " + app.editar.cbImportancia.Text, "EmailNotificacao");
                        else if (app.editar.email.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Diaria - " + app.editar.cbImportancia.Text, "Email");
                        else if (app.editar.notificaçao.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Diaria - " + app.editar.cbImportancia.Text, "Notificacao");
                        else
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Diaria - " + app.editar.cbImportancia.Text, "Nada");
                    }
                    else if (app.editar.Semanal.IsChecked == true)
                    {
                        if (app.editar.email.IsChecked == true && app.editar.notificaçao.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Semanal - " + app.editar.cbImportancia.Text, "EmailNotificacao");
                        else if (app.editar.email.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Semanal - " + app.editar.cbImportancia.Text, "Email");
                        else if (app.editar.notificaçao.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Semanal - " + app.editar.cbImportancia.Text, "Notificacao");
                        else
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Semanal - " + app.editar.cbImportancia.Text, "Nada");
                    }
                    else
                    {
                        if (app.editar.email.IsChecked == true && app.editar.notificaçao.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Uma vez - " + app.editar.cbImportancia.Text, "EmailNotificacao");
                        else if (app.editar.email.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Uma vez - " + app.editar.cbImportancia.Text, "Email");
                        else if (app.editar.notificaçao.IsChecked == true)
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Uma vez - " + app.editar.cbImportancia.Text, "Notificacao");
                        else
                            postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "☆", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Uma vez - " + app.editar.cbImportancia.Text, "Nada");
                    }

                    Atual = post;
                }
            }

            Post_It novo = new Post_It(postItData);

            Atual = novo;
        }

        private void Model_AplicarFiltro(string importancia, string estado, string lembrete, string titulo, string dataDe, string dataAte)
        {
            List<Post_It> filtrado = new List<Post_It>();

            // Parse dates
            DateTime.TryParse(dataDe, out DateTime dateFrom);
            DateTime.TryParse(dataAte, out DateTime dateTo);

            // Add items that match the filter criteria
            foreach (Post_It post_It in post_Its)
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
                    switch(estado)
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

            lbPostIts.ItemsSource = null;
            lbPostIts.ItemsSource = filtrado;
        }

        private void Model_AdicionarPostIt(Post_It post_It)
        {
            post_Its.Add(post_It);

            post_Its = app.model.OrdenarPostIts(post_Its);

            lbPostIts.ItemsSource = null;
            lbPostIts.ItemsSource = post_Its;
        }
    }
}
