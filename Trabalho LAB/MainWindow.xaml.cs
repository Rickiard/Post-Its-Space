using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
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
        private List<Post_It> post_Its;

        public MainWindow()
        {
            app = App.Current as App;
            post_Its = new List<Post_It>();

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
            app.model.RemoverFromList += Model_RemoverFromList;
            app.model.AdicionarPostIt += Model_AdicionarPostIt;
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
            tbDados.Text = Environment.UserName + "\n" + app.model.stringEmail();
            app.perfil.tbNome.Text = Environment.UserName;
            app.perfil.tbEmail.Text = app.model.stringEmail();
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
            // guardar dados do perfil
            SaveListToFile(app.ver.post_Its); // guardar lista de post-its
            SaveListToFile(app.favoritos.favoritos); // guardar lista de post-its favoritos
            SaveListToFile(app.arquivo.arquivados); // guardar lista de post-its arquivados
        }

        private void btnRemover_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(5);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);
            app.novo = new View_Novo();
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
            app.novo = new View_Novo();
            ccWindow.Content = app.favoritos.MainGrid;
        }

        private void btnArquivados_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(5);
            app.novo = new View_Novo();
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
            app.novo = new View_Novo();
            ccWindow.Content = app.perfil.MainGrid;
        }

        private void btnVer_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(5);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);
            app.novo = new View_Novo();
            ccWindow.Content = app.ver.MainGrid;
        }

        private void DefinirImagemPerfilComoBrush()
        {
            while (!File.Exists(tempPath2) && iFotoPath != "C:\\")
            {
                iFotoPath = (Directory.GetParent(iFotoPath.ToString())).ToString();
                tempPath2 = iFotoPath + "\\AppData\\Roaming\\Microsoft\\Windows\\AccountPictures\\" + Environment.UserName + ".png";
            }

            iFotoPath = Directory.GetCurrentDirectory();
            tempPath2 = string.Empty;

            while (!File.Exists(tempPath2) && iFotoPath != "C:\\")
            {
                iFotoPath = (Directory.GetParent(iFotoPath.ToString())).ToString();
                tempPath2 = iFotoPath + "\\AppData\\Roaming\\Microsoft\\Windows\\AccountPictures\\" + Environment.UserName + ".jpg";
            }

            if (File.Exists(tempPath2))
            {
                // Cria um brush de imagem a partir do ícone padrão
                var imageBrush = new ImageBrush(new BitmapImage(new Uri(tempPath2, UriKind.RelativeOrAbsolute)));

                // Define o brush de imagem como fundo de algum elemento, como um controle de imagem
                iFoto.Background = imageBrush;

                return;
            }

            iFotoPath = Directory.GetCurrentDirectory();
            tempPath2 = string.Empty;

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

        private void Model_AdicionarPostIt(Post_It post_It)
        {
            post_Its.Add(post_It);

            lbPostIts.ItemsSource = null;
            lbPostIts.ItemsSource = post_Its;
        }

        public static void SaveListToFile(List<Post_It> list)
        {
            string dataPath = Directory.GetCurrentDirectory();
            string tempPath3 = string.Empty;

            // Encontrar o diretório Data
            while (!Directory.Exists(tempPath3))
            {
                dataPath = Directory.GetParent(dataPath).ToString();
                tempPath3 = Path.Combine(dataPath, "Data");
            }

            // Caminho completo do arquivo
            string filePath = Path.Combine(tempPath3, "post_its.json");

            // Verificar permissões de acesso
            try
            {
                // Serializar a lista para JSON e salvar no arquivo
                string jsonString = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, jsonString);
                Console.WriteLine("Lista salva com sucesso.");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Acesso negado: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar a lista: {ex.Message}");
            }
        }

        List<Post_It> LoadListFromFile()
        {
            string dataPath = Directory.GetCurrentDirectory();
            string tempPath3 = string.Empty;

            // Find the Data directory
            while (!Directory.Exists(tempPath3))
            {
                dataPath = Directory.GetParent(dataPath).ToString();
                tempPath3 = Path.Combine(dataPath, "Data");
            }

            // Path to the file containing the list
            string filePath = Path.Combine(tempPath3, "post_its.json");

            // Read and deserialize the JSON file to a list of Post_It objects
            if (File.Exists(filePath))
            {
                string jsonString = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<Post_It>>(jsonString);
            }
            else
            {
                Console.WriteLine("File not found.");
                return new List<Post_It>();
            }
        }
    }
} 