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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;            
        string iconPath = Directory.GetCurrentDirectory();
        string tempPath = String.Empty;

        public MainWindow()
        {
            defResolution(); // Define a resolução e inicializa os componentes gráficos

            //Atualização dos dados do utilizador na primeira utilização
            tbDados.Text = Environment.UserName + "\n" + stringEmail();

            defIcon(); // Define o icone da aplicação

            startTimer(); // Inicia o Timer para o relógio ao vivo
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
        }

        private string stringEmail()
        {
            string email = string.Empty;

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\IdentityCRL\UserExtendedProperties"))
            {
                if (key != null)
                {
                    // Obtendo os nomes das subchaves (pastas) dentro de UserExtendedProperties
                    string[] subKeyNames = key.GetSubKeyNames();

                    // Iterando sobre as subchaves para encontrar o nome da pasta que representa o endereço de e-mail
                    foreach (string subKeyName in subKeyNames)
                    {
                        if (subKeyName.Contains("@")) // Verificando se o nome da subchave contém um "@" (supondo que seja um endereço de e-mail)
                        {
                            email = subKeyName;
                            break; // Saindo do loop assim que encontramos o endereço de e-mail
                        }
                    }
                }
            }

            return email;
        }

        private void defResolution()
        {
            // Obter a resolução da tela primária
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;

            WindowState = WindowState.Maximized; //coloca a janela maximizada

            InitializeComponent();

            this.MinHeight = screenHeight; //define o minimo de largura para se adaptar à resolucao do pc
            this.MinWidth = screenWidth; //define o minimo de comprimento para se adaptar à resolucao do pc
            vbCabecalho.Width = screenWidth; //ajuste do cabecalho
            plFiltros.MaxHeight = screenHeight - 100;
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

        private void startTimer() 
        {
            // Inicializa o temporizador para atualizar a data e hora a cada segundo
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            // Inicia o temporizador
            timer.Start();
        }
    }
} 