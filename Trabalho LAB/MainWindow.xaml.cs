using Microsoft.Win32;
using System.Collections.ObjectModel;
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
using System.Windows.Shell;
using System.Windows.Threading;

namespace Trabalho_LAB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string iconPath = Directory.GetCurrentDirectory();
        string tempPath = string.Empty;
        string iFotoPath = Directory.GetCurrentDirectory();
        string tempPath2 = string.Empty;
        private DispatcherTimer timer;            
        private App app;
        public List<Post_It> post_Its;

        public MainWindow()
        {
            app = App.Current as App;

            defResolution(); // Define a resolução e inicializa os componentes gráficos
            defIcon(); // Define o Icon da Aplicação
            carregaDados(); // Carrega os dados do utilizador
            DefinirImagemPerfilComoBrush();

            // Inicializa o temporizador para atualizar a data e hora a cada segundo
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            // Inicia o temporizador
            timer.Start();

            app.model.cancelar += Model_cancelar;
            app.model.AtualizarImagemPerfil += Model_AtualizarImagemPerfil;
            app.model.AtualizarDados += Model_AtualizarDados;

            Post_It post_It = new Post_It(); // Instanciando o UserControl
            post_Its = new List<Post_It>();

            for (int i = 0; i < 8; i++)
                post_Its.Add(post_It);

            lbPostIts.ItemsSource = post_Its;
            app.remover.lbPostIts.ItemsSource = post_Its;
            app.ver.lbPostIts.ItemsSource = post_Its;

            app.model.RemoverFromList += Model_RemoverFromList;
        }

        private void Model_RemoverFromList(System.Collections.IList selecionados)
        {
            // Converta a lista selecionada em uma lista de Post_It
            List<Post_It> selectedPostIts = selecionados.Cast<Post_It>().ToList();

            // Remova os itens selecionados da fonte de dados (se post_Its é a fonte de dados)
            foreach (var postItToRemove in selectedPostIts)
            {
                post_Its.Remove(postItToRemove);
            }

            lbPostIts.ItemsSource = null;
            app.remover.lbPostIts.ItemsSource = null;
            app.ver.lbPostIts.ItemsSource = null;
            lbPostIts.ItemsSource = post_Its;
            app.remover.lbPostIts.ItemsSource = post_Its;
            app.ver.lbPostIts.ItemsSource = post_Its;
        }

        private void carregaDados()
        {
            //while (!Directory.Exists(tempPath))
            //{
            //    iconPath = Directory.GetParent(iconPath).ToString();
            //    tempPath = Path.Combine(iconPath, "Assets");
            //}

            //// Verificar se o diretório existe, se não, criar
            //if (!Directory.Exists(tempPath))
            //{
            //    Directory.CreateDirectory(tempPath);
            //}

            //// Gerar o caminho completo do arquivo
            //string filePath = Path.Combine(tempPath, "dados.txt");

            //if (!File.Exists(filePath))
            //{
                // Atualização dos dados do utilizador na primeira utilização
                tbDados.Text = Environment.UserName + "\n" + app.model.stringEmail();
                app.perfil.tbNome.Text = Environment.UserName;
                app.perfil.tbEmail.Text = app.model.stringEmail();
            //}
            //else
            //{
            //    // Carregar os dados salvos do arquivo
            //    using (StreamReader reader = new StreamReader(filePath))
            //    {
            //        string line;
            //        while ((line = reader.ReadLine()) != null)
            //        {
            //            // Processar cada linha do arquivo
            //            // Por exemplo, se as informações estiverem no formato "Chave: Valor", você pode separar a chave e o valor e agir de acordo
            //            string[] parts = line.Split(new char[] { ':' }, 2, StringSplitOptions.RemoveEmptyEntries);
            //            if (parts.Length == 2)
            //            {
            //                string key = parts[0].Trim();
            //                string value = parts[1].Trim();

            //                // Atualizar as informações conforme necessário
            //                switch (key)
            //                {
            //                    case "Nome":
            //                        app.perfil.tbNome.Text = value;
            //                        break;
            //                    case "Email":
            //                        app.perfil.tbEmail.Text = value;
            //                        break;
            //                        // Adicione mais casos conforme necessário para outras informações
            //                }
            //            }
            //        }
            //        string imagePath = Path.ChangeExtension(filePath, "png"); // Supondo que a imagem foi salva como PNG

            //        if (File.Exists(imagePath))
            //        {
            //            // Carregar a imagem de perfil
            //            BitmapImage bitmapImage = new BitmapImage();
            //            bitmapImage.BeginInit();
            //            bitmapImage.UriSource = new Uri(imagePath);
            //            bitmapImage.EndInit();

            //            // Atribuir a imagem carregada ao controle de imagem no perfil
            //            iFoto.Source = bitmapImage; // Substitua 'ImageControl' pelo nome do controle de imagem em seu aplicativo
            //        }
            //    }
            //}
        }

        private void Model_AtualizarDados(string strNome, string strEmail)
        {
            tbDados.Text = strNome + "\n" + strEmail;
        }

        private void Model_AtualizarImagemPerfil(Brush brush)
        {
            iFoto.Background = brush;
        }

        private void Model_cancelar()
        {
            btnVer.BorderThickness = new Thickness(5);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);
            ccWindow.Content = app.ver.MainGrid;
        }

        private void defIcon()
        {
            //definicao do icon
            while (!File.Exists(tempPath))
            {
                iconPath = (Directory.GetParent(iconPath.ToString())).ToString();
                tempPath = iconPath + "\\Assets\\645771.png";
            }

            Uri iconUri = new Uri(tempPath, UriKind.RelativeOrAbsolute); //obter icon
            this.Icon = BitmapFrame.Create(iconUri); //define o icon
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Atualiza a data e hora em tempo real
            AtualizarDataHora();
        }

        private void AtualizarDataHora()
        {
            // Obtém a data e hora atual
            DateTime agora = DateTime.Now;

            // Formata a data no formato "Dia DiaDoMes de Mes Ano - Hora:minuto"
            string dataFormatada = agora.ToString("dddd ',' dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR")); // "dddd" formata o dia da semana completo

            // Capitaliza a primeira letra da string
            dataFormatada = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dataFormatada);

            // Formata a hora no formato 24 horas
            string horaFormatada = agora.ToString("HH'h'mm'min'");

            // Combina os componentes formatados para criar a string final
            string resultado = $"{dataFormatada} - {horaFormatada}";

            // Define o texto do TextBlock com a string formatada
            tbData.Text = resultado;
            app.ver.tbData.Text = resultado;
            app.favoritos.tbData.Text = resultado;
            app.arquivo.tbData.Text = resultado;
        }

        private void defResolution()
        {
            // Obter a resolução da tela primária
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;

            InitializeComponent();

            this.MinHeight = screenHeight; //define o minimo de largura para se adaptar à resolucao do pc
            this.MinWidth = screenWidth; //define o minimo de comprimento para se adaptar à resolucao do pc
            ccWindow.MinHeight = screenHeight;
            ccWindow.MinWidth = screenWidth;
        }

        private void Window_Closing(object sender, EventArgs e)
        {
            app.Shutdown();
        }

        private void btnRemover_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(5);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);
            ccWindow.Content = app.remover.MainGrid;
        }

        private void btnNovo_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(5);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);
            ccWindow.Content = app.novo.MainGrid;
        }

        private void btnFavoritos_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(5);
            btnArquivados.BorderThickness = new Thickness(0);
            ccWindow.Content = app.favoritos.MainGrid;
        }

        private void btnArquivados_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(5);
            ccWindow.Content = app.arquivo.MainGrid;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            app.Shutdown();
        }

        private void iFoto_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);
            ccWindow.Content = app.perfil.MainGrid;
        }

        private void btnVer_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(5);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);
            ccWindow.Content = app.ver.MainGrid;
        }

        private void DefinirImagemPerfilComoBrush()
        {
            // Obtém o nome do usuário atualmente logado
            string userName = Environment.UserName;

            // Caminho para a pasta de fotos de perfil do usuário
            string profilePicturesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Microsoft\\Windows\\AccountPictures", userName);

            // Verifica se o diretório existe
            if (Directory.Exists(profilePicturesPath))
            {
                // Procura por arquivos de imagem no diretório
                string[] imageFiles = Directory.GetFiles(profilePicturesPath, "*", SearchOption.TopDirectoryOnly);

                // Verifica se foram encontrados arquivos de imagem
                if (imageFiles.Length > 0)
                {
                    // Escolhe o primeiro arquivo encontrado
                    string imagePath = imageFiles[0];

                    // Cria um brush de imagem a partir do arquivo de imagem
                    var imageBrush = new ImageBrush(new BitmapImage(new Uri(imagePath, UriKind.RelativeOrAbsolute)));

                    // Define o brush de imagem como fundo de algum elemento, como uma janela ou painel
                    iFoto.Background = imageBrush;

                    return;
                }
            }

            while (!File.Exists(tempPath2))
            {
                iFotoPath = (Directory.GetParent(iFotoPath.ToString())).ToString();
                tempPath2 = iFotoPath + "\\Assets\\4645949.png";
            }

            // Cria um brush de imagem a partir do ícone padrão
            var imageBrushGeneric = new ImageBrush(new BitmapImage(new Uri(tempPath2, UriKind.RelativeOrAbsolute)));

            // Define o brush de imagem como fundo de algum elemento, como um controle de imagem
            iFoto.Background = imageBrushGeneric;

            return;
        }
    }
} 