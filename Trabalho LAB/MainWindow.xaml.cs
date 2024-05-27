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
            app.model.AtualizarCores += Model_AtualizarCores;
            app.model.AplicarFiltro += Model_AplicarFiltro;
            app.model.EditarPostIt += Model_EditarPostIt;
            app.model.MudarCC += Model_MudarCC;
            app.model.MudarCCFavoritos += Model_MudarCCFavoritos;
            app.model.MudarCCArquivados += Model_MudarCCArquivados;
            app.model.MudarCCVer += Model_MudarCCVer;
        }

        private void Model_MudarCCFavoritos(View_Favoritos favoritos)
        {
            ccWindow.Content = favoritos.MainGrid;
        }

        private void Model_MudarCCVer(View_Ver ver)
        {
            ccWindow.Content = ver.MainGrid;
        }

        private void Model_MudarCCArquivados(View_Arquivados arquivados)
        {
            ccWindow.Content = arquivados.Content;
        }

        private void Model_MudarCC()
        {
            ccWindow.Content = app.editar.MainGrid;
        }

        private void Model_EditarPostIt(Post_It post_It)
        {
            post_Its.Add(post_It);

            post_Its = app.model.OrdenarPostIts(post_Its);

            lbPostIts.ItemsSource = null;
            lbPostIts.ItemsSource = post_Its;
        }


        private void Model_AplicarFiltro(string importancia, string estado, string lembrete, string titulo, string dataDe, string dataAte)
        {
            List<Post_It> filtrado = new List<Post_It>();

            // Parse dates
            DateTime.TryParse(dataDe, out DateTime dateFrom);
            DateTime.TryParse(dataAte, out DateTime dateTo);

            // Add items that match the filter criteria
            foreach (Post_It post_It in post_Its)
            {
                bool match = true;

                // Check importance
                if (!string.IsNullOrEmpty(importancia))
                {
                    var PerIm = post_It.data.PeriodicidadeImportancia.Split(" - ");
                    match &= PerIm[1].Equals(importancia, StringComparison.OrdinalIgnoreCase);
                }

                // Check estado
                if (!string.IsNullOrEmpty(estado))
                {
                    switch (estado)
                    {
                        case "Por Iniciar":
                            match &= post_It.data.Estado == 0;
                            break;
                        case "Em Execução":
                            match &= post_It.data.Estado == 1;
                            break;
                        case "Terminada":
                            match &= post_It.data.Estado == 2;
                            break;
                    }
                }

                // Check lembrete
                if (!string.IsNullOrEmpty(lembrete))
                {
                    if (lembrete == "Não")
                    {
                        if (post_It.data.Notificacao == "Nada")
                            match &= true;
                        else
                            match &= false;
                    }
                    else
                    {
                        if (post_It.data.Notificacao == "EmailNotificacao" || post_It.data.Notificacao == "Notificacao" || post_It.data.Notificacao == "Email")
                            match &= true;
                        else
                            match &= false;
                    }
                }

                // Check titulo
                if (!string.IsNullOrEmpty(titulo))
                {
                    match &= post_It.data.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase);
                }
                // Check date range
                if (dateFrom != DateTime.MinValue)
                {
                    DateTime postDateTo = DateTime.Parse(post_It.data.DataHoraFim).Date; // Use only the date part
                    match &= postDateTo <= dateTo.Date; // Compare with the date part of dateTo
                }
                if (dateTo != DateTime.MinValue)
                {
                    DateTime postDateFrom = DateTime.Parse(post_It.data.DataHoraInicio).Date; // Use only the date part
                    match &= postDateFrom >= dateFrom.Date; // Compare with the date part of dateFrom
                }

                if (match)
                {
                    filtrado.Add(post_It);
                }
            }

            lbPostIts.ItemsSource = null;
            lbPostIts.ItemsSource = filtrado;
        }

        private void Model_AtualizarCores()
        {
            foreach(Post_It post_It in post_Its)
            {
                var cor = post_It.data.PeriodicidadeImportancia.Split(" - ");
                switch (cor[1])
                {
                    case "Pouco Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(144, 238, 144)); // Verde Claro
                        break;
                    case "Normal":
                        post_It.background.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99)); // Dourado/Amarelo Escuro
                        break;
                    case "Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0)); // Amarelo
                        break;
                    case "Muito Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 165, 0)); // Laranja
                        break;
                }
            }

            foreach (Post_It post_It in app.ver.post_Its)
            {
                var cor = post_It.data.PeriodicidadeImportancia.Split(" - ");
                switch (cor[1])
                {
                    case "Pouco Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(144, 238, 144)); // Verde Claro
                        break;
                    case "Normal":
                        post_It.background.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99)); // Dourado/Amarelo Escuro
                        break;
                    case "Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0)); // Amarelo
                        break;
                    case "Muito Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 165, 0)); // Laranja
                        break;
                }
            }

            foreach (Post_It post_It in app.remover.post_Its)
            {
                var cor = post_It.data.PeriodicidadeImportancia.Split(" - ");
                switch (cor[1])
                {
                    case "Pouco Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(144, 238, 144)); // Verde Claro
                        break;
                    case "Normal":
                        post_It.background.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99)); // Dourado/Amarelo Escuro
                        break;
                    case "Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0)); // Amarelo
                        break;
                    case "Muito Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 165, 0)); // Laranja
                        break;
                }
            }

            foreach (Post_It post_It in app.arquivo.arquivados)
            {
                var cor = post_It.data.PeriodicidadeImportancia.Split(" - ");
                switch (cor[1])
                {
                    case "Pouco Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(144, 238, 144)); // Verde Claro
                        break;
                    case "Normal":
                        post_It.background.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99)); // Dourado/Amarelo Escuro
                        break;
                    case "Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0)); // Amarelo
                        break;
                    case "Muito Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 165, 0)); // Laranja
                        break;
                }
            }

            foreach (Post_It post_It in app.favoritos.favoritos)
            {
                var cor = post_It.data.PeriodicidadeImportancia.Split(" - ");
                switch (cor[1])
                {
                    case "Pouco Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(144, 238, 144)); // Verde Claro
                        break;
                    case "Normal":
                        post_It.background.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99)); // Dourado/Amarelo Escuro
                        break;
                    case "Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0)); // Amarelo
                        break;
                    case "Muito Importante":
                        post_It.background.Background = new SolidColorBrush(Color.FromRgb(255, 165, 0)); // Laranja
                        break;
                }
            }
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
            if(brush != null)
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
            ccWindow.Content = app.ver.MainGrid;
        }

        private void Window_Closing(object sender, EventArgs e)
        {
            app.model.SaveButtonBackgroundToFile(iFoto, "perfilImage.xml"); // guardar botão do perfil
            app.model.SaveStringToFile(tbDados.Text, "dados.xml"); // guardar dados do perfil
            if(app.ver.post_Its != null)
                app.model.SaveListToFile(app.ver.post_Its, "lista.xml"); // guardar lista de post-its
            if(app.favoritos.favoritos != null)
                app.model.SaveListToFile(app.favoritos.favoritos, "favoritos.xml"); // guardar lista de post-its favoritos
            if(app.arquivo.arquivados != null)
                app.model.SaveListToFile(app.arquivo.arquivados, "arquivados.xml"); // guardar lista de post-its arquivados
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
            string[] dados = tbDados.Text.Split('\n');
            app.perfil.tbNome.Text = dados[0];
            app.perfil.tbEmail.Text = dados[1];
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

            post_Its = app.model.OrdenarPostIts(post_Its);

            lbPostIts.ItemsSource = null;
            lbPostIts.ItemsSource = post_Its;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Load para cabeçalho
            if ((iFoto.Background = app.model.LoadButtonBackgroundFromFile("perfilImage.xml")) == null)
                DefinirImagemPerfilComoBrush();

            if ((tbDados.Text = app.model.LoadStringFromFile("dados.xml")) == null)
                carregaDados();

            // Load para MainWindow
            this.post_Its = app.model.LoadListFromFile("lista.xml");
            if (this.post_Its != null)
            {
                lbPostIts.ItemsSource = null;
                lbPostIts.ItemsSource = this.post_Its;
            }

            // Load para View_Ver
            app.ver.post_Its = app.model.LoadListFromFile("lista.xml");
            if (app.ver.post_Its != null)
            {
                app.ver.lbPostIts.ItemsSource = null;
                app.ver.lbPostIts.ItemsSource = app.ver.post_Its;
            }

            // Load para View_Remover
            app.remover.post_Its = app.model.LoadListFromFile("lista.xml");
            if (app.remover.post_Its != null)
            {
                app.remover.lbPostIts.ItemsSource = null;
                app.remover.lbPostIts.ItemsSource = app.remover.post_Its;
            }

            // Load para favoritos
            app.favoritos.favoritos = app.model.LoadListFromFile("favoritos.xml");
            if (app.favoritos.favoritos != null)
            {
                app.favoritos.lbPostItsFavoritos.ItemsSource = null;
                app.favoritos.lbPostItsFavoritos.ItemsSource = app.favoritos.favoritos;
            }

            // Load para arquivados
            app.arquivo.arquivados = app.model.LoadListFromFile("arquivados.xml");
            if (app.arquivo.arquivados != null)
            {
                app.arquivo.lbPostItsArquivados.ItemsSource = null;
                app.arquivo.lbPostItsArquivados.ItemsSource = app.arquivo.arquivados;
            }
        }
    }
} 