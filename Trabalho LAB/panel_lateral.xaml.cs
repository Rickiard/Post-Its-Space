using System;
using System.Collections.Generic;
using System.IO;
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
using System.Windows.Shell;

namespace Trabalho_LAB
{
    /// <summary>
    /// Interação lógica para panel_lateral.xam
    /// </summary>
    public partial class panel_lateral : UserControl
    {
        string iconFiltro = Directory.GetCurrentDirectory();
        string tempPath = String.Empty;

        public panel_lateral()
        {
            InitializeComponent();
            sidePanel.Visibility = Visibility.Collapsed;

            //definicao do icon
            while (!File.Exists(tempPath))
            {
                iconFiltro = (Directory.GetParent(iconFiltro.ToString())).ToString();
                tempPath = iconFiltro + "\\Assets\\Rectangle 24.png";
            }

            Uri icon = new Uri(tempPath, UriKind.RelativeOrAbsolute); //obter icon
            iFiltroIcon.Source = BitmapFrame.Create(icon); //define o icon
        }

        private void ToggleButton_Checked(object sender, RoutedEventArgs e)
        {
            // Mostrar o painel lateral
            sidePanel.Visibility = Visibility.Visible;
        }

        private void ToggleButton_Unchecked(object sender, RoutedEventArgs e)
        {
            // Ocultar o painel lateral
            sidePanel.Visibility = Visibility.Collapsed;
        }
    }
}
