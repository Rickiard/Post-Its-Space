using System;
using System.Collections;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Serialization;
using System.Windows.Markup;
using System.Windows.Media.TextFormatting;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Trabalho_LAB;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;
using System.Security.Permissions;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;

namespace Trabalho_LAB
{
    /// <summary>
    /// Interação lógica para Post_It.xam
    /// </summary>
    public partial class Post_It : UserControl
    {
        private App app;

        public PostItData data { get; private set; }

        public Post_It()
        {
            app = App.Current as App;

            InitializeComponent();
        }

        public Post_It(PostItData Data)
        {
            app = App.Current as App;

            InitializeComponent();

            this.data = Data;
            DataContext = Data;

            btnFavorito.Content = "☆";
        }

        public Post_It(Post_It post_It)
        {
            app = App.Current as App;

            InitializeComponent();

            this.data = new PostItData(post_It.data);
            DataContext = this.data;

            btnFavorito.Content = "☆";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button.Content.ToString() == "★")
            {
                List<Post_It> selectedPostIts = app.favoritos.lbPostItsFavoritos.SelectedItems.Cast<Post_It>().ToList();

                // Realiza ação de desfavoritar
                app.model.desfavoritar(selectedPostIts[0]);
            }
            else
            {
                List<Post_It> selectedPostIts = app.ver.lbPostIts.SelectedItems.Cast<Post_It>().ToList();

                // Realiza ação de favoritar
                app.model.favoritar(selectedPostIts[0]);
            }
        }


        // Propriedades de Dependência para os componentes que você deseja ocultar
        public static readonly DependencyProperty CbPostItVisibilityProperty =
            DependencyProperty.Register("CbPostItVisibility", typeof(Visibility), typeof(Post_It), new PropertyMetadata(Visibility.Visible));

        public static readonly DependencyProperty BtnEditarVisibilityProperty =
            DependencyProperty.Register("BtnEditarVisibility", typeof(Visibility), typeof(Post_It), new PropertyMetadata(Visibility.Visible));

        public static readonly DependencyProperty BtnFavoritoVisibilityProperty =
            DependencyProperty.Register("BtnFavoritoVisibility", typeof(Visibility), typeof(Post_It), new PropertyMetadata(Visibility.Visible));

        public Visibility CbPostItVisibility
        {
            get { return (Visibility)GetValue(CbPostItVisibilityProperty); }
            set { SetValue(CbPostItVisibilityProperty, value); }
        }

        public Visibility BtnEditarVisibility
        {
            get { return (Visibility)GetValue(BtnEditarVisibilityProperty); }
            set { SetValue(BtnEditarVisibilityProperty, value); }
        }

        public Visibility BtnFavoritoVisibility
        {
            get { return (Visibility)GetValue(BtnFavoritoVisibilityProperty); }
            set { SetValue(BtnFavoritoVisibilityProperty, value); }
        }

        private void cbPostIt_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            foreach (Post_It item in app.ver.post_Its)
            {
                if (item.data.Estado == 2)
                {
                    var periodicidade = item.data.PeriodicidadeImportancia.Split(" - ");

                    if (periodicidade[0] == "Diária")
                    {

                        string dateString = item.data.DataHoraAtual;
                        DateTime date = DateTime.Parse(dateString);

                        date = date.AddDays(1);

                        string dateString1 = item.data.DataHoraFim;
                        DateTime date1 = DateTime.Parse(dateString1);

                        if (date <= date1)
                        {
                            string novadata = date.ToString("d 'de' MMMM 'de' yyyy HH:mm:ss");

                            PostItData novo = new PostItData(item.data.Titulo, item.data.Nota, 0, item.data.Favorito, item.data.DataHoraInicio, novadata, item.data.DataHoraFim, item.data.PeriodicidadeImportancia, item.data.Notificacao);
                            app.model.Adicionar(novo);
                        }
                    }

                    if (periodicidade[0] == "Semanal")
                    {
                        string dateString = item.data.DataHoraAtual;
                        DateTime date = DateTime.Parse(dateString);

                        date = date.AddDays(7);

                        string dateString1 = item.data.DataHoraFim;
                        DateTime date1 = DateTime.Parse(dateString1);

                        if (date <= date1)
                        {
                            string novadata = date.ToString("d 'de' MMMM 'de' yyyy HH:mm:ss");

                            PostItData novo = new PostItData(item.data.Titulo, item.data.Nota, 0, item.data.Favorito, item.data.DataHoraInicio, novadata, item.data.DataHoraFim, item.data.PeriodicidadeImportancia, item.data.Notificacao);
                            app.model.Adicionar(novo);
                        }
                    }

                    Post_It arquivado = new Post_It(item);
                    app.model.arquivar(arquivado);

                    app.ver.post_Its.Remove(item);

                    app.ver.post_Its = app.model.OrdenarPostIts(app.ver.post_Its);

                    app.ver.lbPostIts.ItemsSource = null;
                    app.ver.lbPostIts.ItemsSource = app.ver.post_Its;
                    break;
                }
            }
            
            foreach (Post_It item in app.favoritos.favoritos)
            {
                if (item.data.Estado == 2)
                {
                    var periodicidade = item.data.PeriodicidadeImportancia.Split(" - ");

                    if (periodicidade[0] == "Diária")
                    {
                        string dateString = item.data.DataHoraAtual;
                        DateTime date = DateTime.Parse(dateString);

                        date = date.AddDays(1);

                        string dateString1 = item.data.DataHoraFim;
                        DateTime date1 = DateTime.Parse(dateString1);

                        if (date <= date1)
                        {
                            string novadata = date.ToString("d 'de' MMMM 'de' yyyy HH:mm:ss");

                            PostItData novo = new PostItData(item.data.Titulo, item.data.Nota, 0, item.data.Favorito, item.data.DataHoraInicio, novadata, item.data.DataHoraFim, item.data.PeriodicidadeImportancia, item.data.Notificacao);
                            Post_It newPost = new Post_It(novo);

                            app.model.favoritar(newPost);
                        }
                    }

                    if (periodicidade[0] == "Semanal")
                    {
                        string dateString = item.data.DataHoraAtual;
                        DateTime date = DateTime.Parse(dateString);

                        date = date.AddDays(7);

                        string dateString1 = item.data.DataHoraFim;
                        DateTime date1 = DateTime.Parse(dateString1);

                        if (date <= date1)
                        {
                            string novadata = date.ToString("d 'de' MMMM 'de' yyyy HH:mm:ss");

                            PostItData novo = new PostItData(item.data.Titulo, item.data.Nota, 0, item.data.Favorito, item.data.DataHoraInicio, novadata, item.data.DataHoraFim, item.data.PeriodicidadeImportancia, item.data.Notificacao);
                            Post_It newPost = new Post_It(novo);

                            app.model.favoritar(newPost);
                        }
                    }

                    app.model.arquivar(item);

                    app.favoritos.favoritos.Remove(item);

                    app.favoritos.favoritos = app.model.OrdenarPostIts(app.favoritos.favoritos);

                    app.favoritos.lbPostItsFavoritos.ItemsSource = null;
                    app.favoritos.lbPostItsFavoritos.ItemsSource = app.favoritos.favoritos;
                    break;
                }
            }

            foreach (Post_It item in app.arquivo.arquivados)
            {
                if (item.data.Estado != 2)
                {
                    if (item.data.Favorito == "★")
                    {
                        app.model.AdicionarDesarquivarFavorito(item.data);    
                        app.favoritos.favoritos = app.model.OrdenarPostIts(app.favoritos.favoritos);
                        app.favoritos.lbPostItsFavoritos.ItemsSource = null;
                        app.favoritos.lbPostItsFavoritos.ItemsSource = app.favoritos.favoritos;
                    }
                    else
                    {
                        app.model.AdicionarDesarquivarVer(item.data);
                        app.ver.post_Its = app.model.OrdenarPostIts(app.ver.post_Its);
                        app.ver.lbPostIts.ItemsSource = null;
                        app.ver.lbPostIts.ItemsSource = app.ver.post_Its;
                    }

                    app.arquivo.arquivados.Remove(item);
                    app.arquivo.lbPostItsArquivados.ItemsSource = null;
                    app.arquivo.lbPostItsArquivados.ItemsSource = app.arquivo.arquivados;

                    break;
                }
            }
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            List<Post_It> selectedPostItsFavoritos = app.favoritos.lbPostItsFavoritos.SelectedItems.Cast<Post_It>().ToList();
            List<Post_It> selectedPostIts = app.ver.lbPostIts.SelectedItems.Cast<Post_It>().ToList();

            if (selectedPostIts.Count > 0)
            {
                Post_It post_It = new Post_It(selectedPostIts[0]);

                app.model.Editar(post_It, app.ver);
                app.editar.DataContext = post_It;

                var PerIm = selectedPostIts[0].data.PeriodicidadeImportancia.Split(" - ");

                switch (PerIm[0])
                {
                    case "Uma vez":
                        app.editar.UmaVez.IsChecked = true;
                        break;
                    case "Diária":
                        app.editar.Diaria.IsChecked = true;
                        break;
                    case "Semanal":
                        app.editar.Semanal.IsChecked = true;
                        break;
                }

                switch (PerIm[1])
                {
                    case "Pouco Importante":
                        app.editar.cbImportancia.SelectedIndex = 3;
                        break;
                    case "Normal":
                        app.editar.cbImportancia.SelectedIndex = 2;
                        break;
                    case "Importante":
                        app.editar.cbImportancia.SelectedIndex = 1;
                        break;
                    case "Prioritária":
                        app.editar.cbImportancia.SelectedIndex = 0;
                        break;
                }

                switch (selectedPostIts[0].data.Notificacao)
                {
                    case "Nada":
                        break;
                    case "Email":
                        app.editar.email.IsChecked = true;
                        break;
                    case "Notificacao":
                        app.editar.notificaçao.IsChecked = true;
                        break;
                    case "EmailNotificacao":
                        app.editar.notificaçao.IsChecked = true;
                        app.editar.email.IsChecked = true;
                        break;
                }
            }
            else if (selectedPostItsFavoritos.Count > 0)
            {
                Post_It post_It = new Post_It(selectedPostItsFavoritos[0]);

                app.model.Editar(post_It, app.favoritos);
                app.editar.DataContext = post_It;

                var PerIm = selectedPostItsFavoritos[0].data.PeriodicidadeImportancia.Split(" - ");

                switch (PerIm[0])
                {
                    case "Uma vez":
                        app.editar.UmaVez.IsChecked = true;
                        break;
                    case "Diária":
                        app.editar.Diaria.IsChecked = true;
                        break;
                    case "Semanal":
                        app.editar.Semanal.IsChecked = true;
                        break;
                }

                switch (PerIm[1])
                {
                    case "Pouco Importante":
                        app.editar.cbImportancia.SelectedIndex = 3;
                        break;
                    case "Normal":
                        app.editar.cbImportancia.SelectedIndex = 2;
                        break;
                    case "Importante":
                        app.editar.cbImportancia.SelectedIndex = 1;
                        break;
                    case "Prioritária":
                        app.editar.cbImportancia.SelectedIndex = 0;
                        break;
                }

                switch (selectedPostItsFavoritos[0].data.Notificacao)
                {
                    case "Nada":
                        break;
                    case "Email":
                        app.editar.email.IsChecked = true;
                        break;
                    case "Notificacao":
                        app.editar.notificaçao.IsChecked = true;
                        break;
                    case "EmailNotificacao":
                        app.editar.notificaçao.IsChecked = true;
                        app.editar.email.IsChecked = true;
                        break;
                }
            }
        }
    }
}