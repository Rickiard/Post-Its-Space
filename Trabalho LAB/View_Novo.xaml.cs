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
    /// Lógica interna para View_Novo.xaml
    /// </summary>
    public partial class View_Novo : Window
    {
        private App app;

        public View_Novo()
        {
            app = App.Current as App;
        
            PostItPreview = new Post_It();
            PostItPreview.cbPostIt.Visibility = Visibility.Collapsed;
            PostItPreview.btnEditar.Visibility = Visibility.Collapsed;
            
            //InitializeComponent();
        }

        private void Nota_TextChanged(object sender, TextChangedEventArgs e)
        {
            return;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            return;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            app.Shutdown();
        }
    }
}
