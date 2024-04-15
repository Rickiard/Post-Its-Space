using Microsoft.Win32;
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

namespace Trabalho_LAB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            // Obter a resolução da tela primária
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;
            //string userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string currentDirectory = Directory.GetCurrentDirectory(); //obtem a path atual
            DirectoryInfo projectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(currentDirectory).ToString()).ToString()); //obtem a pasta do projeto

            WindowState = WindowState.Maximized; //coloca a janela maximizada

            InitializeComponent();
            
            this.MinHeight = screenHeight; //define o minimo de largura para se adaptar à resolucao do pc
            this.MinWidth = screenWidth; //define o minimo de comprimento para se adaptar à resolucao do pc
            vbCabecalho.Width = screenWidth; //ajuste do cabecalho

            string path = projectDirectory + "\\Assets\\645771.png"; //path do icon

            Uri iconUri = new Uri(path, UriKind.RelativeOrAbsolute); //obter icon
            this.Icon = BitmapFrame.Create(iconUri); //define o icon
        }
    }
} 