using Microsoft.Toolkit;
using Microsoft.Win32;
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
        private App app;
        private ImageBrush brush;

        public View_Perfil()
        {
            InitializeComponent();
            ImageBrush();
            app = App.Current as App;
        }

        private void ImageBrush()
        {
            while (!File.Exists(tempPath))
            {
                iconPath = (Directory.GetParent(iconPath.ToString())).ToString();
                tempPath = iconPath + "\\Assets\\Rectangle18.png";
            }

            Uri iconUri = new Uri(tempPath, UriKind.RelativeOrAbsolute);
            brush = new ImageBrush();
            brush.ImageSource = new BitmapImage(iconUri);
            btnUpload.Background = brush;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            app.model.Cancelar();
        }

        private void btnUpload_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Todos os Arquivos|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                string imagePath = openFileDialog.FileName;
                Uri iconUri = new Uri(imagePath, UriKind.RelativeOrAbsolute);
                ImageBrush brush = new ImageBrush();
                brush.ImageSource = new BitmapImage(iconUri);
                btnUpload.Background = brush;
            }
        }

        private void btnAlterarDados_Click(object sender, RoutedEventArgs e)
        {
            if (tbEmail.Text.IsEmail())
            {
                if(btnUpload.Background == brush)
                    app.model.AlterarDados(null, tbNome.Text, tbEmail.Text);
                else
                    app.model.AlterarDados(btnUpload.Background, tbNome.Text, tbEmail.Text);

                app.perfil = new View_Perfil();
            }
            else
                MessageBox.Show("Email Inválido!", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
