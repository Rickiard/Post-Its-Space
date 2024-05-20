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
        }

        private void Model_RemoverFavorito(Post_It post_It)
        {
            post_It = new Post_It(post_It.data);
            favoritos.Remove(post_It);

            lbPostItsFavoritos.ItemsSource = null;
            lbPostItsFavoritos.ItemsSource = favoritos;
        }

        private void Model_AdicionarFavorito(Post_It post_It)
        {
            post_It = new Post_It(post_It.data);

            foreach (Post_It favorito in favoritos)
            {
                if (favorito == post_It)
                    return;
            }

            favoritos.Add(post_It);

            lbPostItsFavoritos.ItemsSource = null;
            lbPostItsFavoritos.ItemsSource = favoritos;
        }
    }
}
