using Microsoft.Win32;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Trabalho_LAB
{
    /// <summary>
    /// Lógica interna para View_Remover.xaml
    /// </summary>
    public partial class View_Remover : Window
    {
        private App app;

        public View_Remover()
        {
            app = App.Current as App;

            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            app.model.Cancelar();
        }

        private void btnRemoverPostIts_Click(object sender, RoutedEventArgs e)
        {
            // Converta a lista selecionada em uma lista de Post_It
            var selectedPostIts = lbPostIts.SelectedItems.Cast<Post_It>().ToList();

            // Remova os itens selecionados da fonte de dados
            app.model.RemoverPostIts(selectedPostIts);
            app.model.Cancelar();
        }
    }
}
