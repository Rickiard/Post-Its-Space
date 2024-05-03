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
using System.Windows.Shapes;
using System.Windows.Shell;

namespace Trabalho_LAB
{
    /// <summary>
    /// Lógica interna para View_Perfil.xaml
    /// </summary>
    public partial class View_Perfil : Window
    {
        string iconPath = Directory.GetCurrentDirectory();
        string tempPath = String.Empty;

        public View_Perfil()
        {
            btnUpload = new Button();
            
            defImage();

            // Obter a resolução da tela primária
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;

            InitializeComponent();

            Left = 0;

            this.MinHeight = screenHeight; //define o minimo de largura para se adaptar à resolucao do pc
            this.MinWidth = screenWidth;
        }

        private void defImage()
        {
            while (!File.Exists(tempPath))
            {
                iconPath = (Directory.GetParent(iconPath.ToString())).ToString();
                tempPath = iconPath + "\\Assets\\Rectangle18.png";
            }

            Uri iconUri = new Uri(tempPath, UriKind.RelativeOrAbsolute);
            ImageBrush brush = new ImageBrush();
            brush.ImageSource = new BitmapImage(iconUri);
            btnUpload.Background = brush;
        }
    }
}
