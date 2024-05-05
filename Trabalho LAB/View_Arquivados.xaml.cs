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
        private List<Post_It> arquivados;

        public View_Arquivados()
        {
            app = App.Current as App;
            arquivados = new List<Post_It>();

            InitializeComponent();

            app.model.ArquivarPostIt += Model_ArquivarPostIt;
        }

        private void Model_ArquivarPostIt(Post_It post_It)
        {
            arquivados.Add(post_It);

            lbPostItsArquivados.ItemsSource = null;
            lbPostItsArquivados.ItemsSource = arquivados;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            app.Shutdown();
        }
    }
}
