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
    /// Lógica interna para View_Favoritos.xaml
    /// </summary>
    public partial class View_Favoritos : Window
    {
        private App app;
        public List<Post_It> favoritos;

        public View_Favoritos()
        {
            app = App.Current as App;
            favoritos = new List<Post_It>();

            InitializeComponent();

            app.model.AdicionarFavorito += Model_AdicionarFavorito;
            app.model.RemoverFavorito += Model_RemoverFavorito;
            app.model.AplicarFiltroFavoritos += Model_AplicarFiltroFavoritos;
            app.model.AtualizarCalendarioFavoritos += Model_AtualizarCalendarioFavoritos;
            app.model.RemoverFromList += Model_RemoverFromList;
            app.model.EditarPostItFavoritos += Model_EditarPostItFavoritos;
        }

        private void Model_EditarPostItFavoritos(Post_It post_It)
        {
            PostItData postItData = null;

            if (DateTime.Parse(app.editar.data_inicio.Text) > DateTime.Parse(app.editar.data_fim.Text))
            {
                MessageBox.Show("Intervalo Inválido!", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (app.editar.cbImportancia.Text != "" && app.editar.cbEstado.Text != "" && app.editar.Titulo.Text != "" && app.editar.Nota.Text != "")
            {
                if (app.editar.Diaria.IsChecked == true)
                {
                    if (app.editar.email.IsChecked == true && app.editar.notificaçao.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_inicio.Text, app.editar.data_fim.Text, "Diária - " + app.editar.cbImportancia.Text, "EmailNotificacao");
                    else if (app.editar.email.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_inicio.Text, app.editar.data_fim.Text, "Diária - " + app.editar.cbImportancia.Text, "Email");
                    else if (app.editar.notificaçao.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_inicio.Text, app.editar.data_fim.Text, "Diária - " + app.editar.cbImportancia.Text, "Notificacao");
                    else
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_inicio.Text, app.editar.data_fim.Text, "Diária - " + app.editar.cbImportancia.Text, "Nada");
                }
                else if (app.editar.Semanal.IsChecked == true)
                {
                    if (app.editar.email.IsChecked == true && app.editar.notificaçao.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_inicio.Text, app.editar.data_fim.Text, "Semanal - " + app.editar.cbImportancia.Text, "EmailNotificacao");
                    else if (app.editar.email.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_inicio.Text, app.editar.data_fim.Text, "Semanal - " + app.editar.cbImportancia.Text, "Email");
                    else if (app.editar.notificaçao.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_inicio.Text, app.editar.data_fim.Text, "Semanal - " + app.editar.cbImportancia.Text, "Notificacao");
                    else
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_inicio.Text, app.editar.data_fim.Text, "Semanal - " + app.editar.cbImportancia.Text, "Nada");
                }
                else
                {
                    if (app.editar.email.IsChecked == true && app.editar.notificaçao.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Uma vez - " + app.editar.cbImportancia.Text, "EmailNotificacao");
                    else if (app.editar.email.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Uma vez - " + app.editar.cbImportancia.Text, "Email");
                    else if (app.editar.notificaçao.IsChecked == true)
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Uma vez - " + app.editar.cbImportancia.Text, "Notificacao");
                    else
                        postItData = new PostItData(app.editar.Titulo.Text, app.editar.Nota.Text, app.editar.cbEstado.SelectedIndex, "★", app.editar.data_inicio.Text, app.editar.data_fim.Text, "Uma vez - " + app.editar.cbImportancia.Text, "Nada");
                }
            }
            else
                MessageBox.Show("Itens necessários ao Post-It em falta.", "Falta de informação!", MessageBoxButton.OK, MessageBoxImage.Exclamation);

            List<Post_It> selectedPostIts = new List<Post_It>();

            foreach (Post_It post in favoritos)
            {
                if (post_It.data.Id == post.data.Id)
                {
                    selectedPostIts.Add(post);
                }
            }

            app.model.RemoverPostIts(selectedPostIts);

            Post_It _post = new Post_It(postItData);

            app.remover.post_Its.Add(_post);
            favoritos.Add(_post);

            app.remover.post_Its = app.model.OrdenarPostIts(app.remover.post_Its);
            favoritos = app.model.OrdenarPostIts(favoritos);

            app.remover.lbPostIts.ItemsSource = null;
            app.remover.lbPostIts.ItemsSource = app.remover.post_Its;
            lbPostItsFavoritos.ItemsSource = null;
            lbPostItsFavoritos.ItemsSource = favoritos;
        }

        private void Model_RemoverFromList(List<Post_It> selecionados)
        {
            foreach (var postItToRemove in selecionados)
            {
                foreach (var post in favoritos)
                {
                    if (post.data.Id == postItToRemove.data.Id)
                    {
                        favoritos.Remove(post);
                        break;
                    }
                }
            }

            lbPostItsFavoritos.ItemsSource = null;
            lbPostItsFavoritos.ItemsSource = favoritos;
        }

        public void Model_AtualizarCalendarioFavoritos(List<Post_It> post_Its)
        {
            foreach (Post_It post_It in favoritos)
            {
                calendar.BlackoutDates.Add(new(DateTime.Parse(post_It.data.DataHoraAtual)));
            }
        }

        private void Model_RemoverFavorito(Post_It post_It)
        {
            calendar.BlackoutDates.Remove(new(DateTime.Parse(post_It.data.DataHoraAtual)));
            favoritos.Remove(post_It);

            lbPostItsFavoritos.ItemsSource = null;
            lbPostItsFavoritos.ItemsSource = favoritos;
        }

        private void Model_AdicionarFavorito(Post_It post_It)
        {
            favoritos.Add(post_It);

            favoritos = app.model.OrdenarPostIts(favoritos);

            lbPostItsFavoritos.ItemsSource = null;
            lbPostItsFavoritos.ItemsSource = favoritos;
        }

        private void Model_AplicarFiltroFavoritos(string importancia, string estado, string lembrete, string titulo, string dataDe, string dataAte)
        {
            List<Post_It> filtrado = new List<Post_It>();

            // Parse dates
            DateTime.TryParse(dataDe, out DateTime dateFrom);
            DateTime.TryParse(dataAte, out DateTime dateTo);

            // Add items that match the filter criteria
            foreach (Post_It post_It in favoritos)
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

            lbPostItsFavoritos.ItemsSource = null;
            lbPostItsFavoritos.ItemsSource = filtrado;
        }

        private void ListBoxItem_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is ListBoxItem listBoxItem)
            {
                listBoxItem.IsSelected = true;
            }
        }

        private void ListBoxItem_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is ListBoxItem listBoxItem)
            {
                listBoxItem.IsSelected = false;
            }
        }

        private void lbPostItsFavoritos_MouseMove(object sender, MouseEventArgs e)
        {
            // Remove seleção dos itens que o mouse não está sobre eles
            Point point = e.GetPosition(lbPostItsFavoritos);
            IInputElement element = lbPostItsFavoritos.InputHitTest(point);

            if (element is ListBoxItem itemUnderMouse)
            {
                foreach (var item in lbPostItsFavoritos.Items)
                {
                    var container = lbPostItsFavoritos.ItemContainerGenerator.ContainerFromItem(item) as ListBoxItem;
                    if (container != null && container != itemUnderMouse)
                    {
                        container.IsSelected = false;
                    }
                }
            }
        }
    }
}
