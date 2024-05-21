using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

namespace Trabalho_LAB
{
    /// <summary>
    /// Interação lógica para Post_It.xaml
    /// </summary>
    public partial class Post_It : UserControl
    {
        private App app;

        public Post_It()
        {
            app = App.Current as App;

            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (btnFavorito.Content == "★")
            {
                btnFavorito.Content = "☆";
                app.model.desfavoritar(this);
            }    
            else
            {
                btnFavorito.Content = "★";
                app.model.favoritar(this);
            }
        }

        // Propriedades de Dependência para os componentes que você deseja ocultar
        public static readonly DependencyProperty CbPostItVisibilityProperty =
            DependencyProperty.Register("CbPostItVisibility", typeof(Visibility), typeof(Post_It), new PropertyMetadata(Visibility.Visible));

        public static readonly DependencyProperty BtnEditarVisibilityProperty =
            DependencyProperty.Register("BtnEditarVisibility", typeof(Visibility), typeof(Post_It), new PropertyMetadata(Visibility.Visible));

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

        private void cbPostIt_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            object terminado = "Terminado";

            if(cbPostIt.SelectedItem == terminado)
            {
                app.model.arquivar(this);
                List<Post_It> post_itRemove = new List<Post_It>();
                post_itRemove.Add(this);
                app.model.RemoverPostIts(post_itRemove);
            }
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            //Alterar a estrutura de visualização esta é só de teste para ver se recebe as alterações do utilizador 
            View_editar editar = new View_editar();
            editar.Show();

            app.model.Editar();
            app.editar = new View_editar();


        }
    }
}
