using Microsoft.Toolkit.Uwp.Notifications;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shell;
using System.Windows.Threading;
using System.Xml;
using System;
using System.Runtime.InteropServices;
using Notification.Wpf;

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
        private NotificationManager _notificationManager;

        public MainWindow()
        {
            app = App.Current as App;

            // Load para notificações
            postItsNotificados1Dia = app.model.LoadListFromFile("notificados1Dia.xml");
            postItsNotificados1Hora = app.model.LoadListFromFile("notificados1Hora.xml");
            postItsNotificados30Minutos = app.model.LoadListFromFile("notificados30Minutos.xml");
            postItsNotificadosPassado = app.model.LoadListFromFile("notificadosPassado.xml");

            defResolution(); // Define a resolução e inicializa os componentes gráficos
            defIcon(); // Define o Icon da Aplicação

            // Inicializar o NotificationManager
            _notificationManager = new NotificationManager();

            // Inicializa o temporizador para atualizar a data e hora a cada segundo
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            // Inicia o temporizador
            timer.Start();

            app.model.cancelar += Model_cancelar;
            app.model.AtualizarImagemPerfil += Model_AtualizarImagemPerfil;
            app.model.AtualizarDados += Model_AtualizarDados;
            app.model.QualCCWindow += Model_QualCCWindow;
            app.model.MudarCC += Model_MudarCC;
            app.model.MudarCCFavoritos += Model_MudarCCFavoritos;
        }

        private void Model_MudarCCFavoritos(View_Favoritos favoritos)
        {
            ccWindow.Content = app.favoritos.MainGrid;
        }

        private void Model_MudarCC()
        {
            app.editar = new View_Editar();
            ccWindow.Content = app.editar.MainGrid;
        }

        private bool Model_QualCCWindow(Grid grid)
        {
            if(ccWindow.Content == grid)
                return true;
            else 
                return false;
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
            AtualizarCalendars();
            VerificarLembretes(app.ver.post_Its);
            VerificarLembretes(app.favoritos.favoritos);
        }

        private List<Post_It> postItsNotificados1Dia = new List<Post_It>();
        private List<Post_It> postItsNotificados1Hora = new List<Post_It>();
        private List<Post_It> postItsNotificados30Minutos = new List<Post_It>();
        private List<Post_It> postItsNotificadosPassado = new List<Post_It>();

        private void VerificarLembretes(IEnumerable<Post_It> posts)
        {
            foreach (Post_It post in posts)
            {
                DateTime postDateTime = DateTime.Parse(post.data.DataHoraAtual);
                TimeSpan diferenca = postDateTime - DateTime.Now;

                if (diferenca.TotalHours <= 24 && diferenca.TotalHours > 23)
                {
                    foreach (Post_It notificado in postItsNotificados1Dia)
                    {
                        if (notificado.data.Id == post.data.Id)
                            return;
                    }
                    HandleNotification(post.data, "Falta 1 dia até chegar ao prazo.");
                    postItsNotificados1Dia.Add(post);
                }
                else if (diferenca.TotalHours <= 1 && diferenca.TotalHours > 0)
                {
                    foreach (Post_It notificado in postItsNotificados1Hora)
                    {
                        if (notificado.data.Id == post.data.Id)
                            return;
                    }
                    HandleNotification(post.data, "Falta menos de 1 hora até chegar ao prazo.");
                    postItsNotificados1Hora.Add(post);
                }
                else if (diferenca.TotalMinutes <= 30 && diferenca.TotalMinutes > 0)
                {
                    foreach (Post_It notificado in postItsNotificados30Minutos)
                    {
                        if (notificado.data.Id == post.data.Id)
                            return;
                    }
                    HandleNotification(post.data, "Faltam menos de 30 minutos até chegar ao prazo.");
                    postItsNotificados30Minutos.Add(post);
                }
                else if (diferenca.TotalSeconds <= 0)
                {
                    foreach(Post_It notificado in postItsNotificadosPassado)
                    {
                        if (notificado.data.Id == post.data.Id)
                            return;
                    }
                    HandleNotification(post.data, "Passou do prazo!");
                    postItsNotificadosPassado.Add(post);
                }
            }
        }

        private void HandleNotification(PostItData data, string message)
        {
            switch (data.Notificacao)
            {
                case "Nada":
                    break;
                case "Email":
                    EnviarEmail(data, message);
                    break;
                case "Notificacao":
                    EnviarNotificacao(data, message);
                    break;
                case "EmailNotificacao":
                    EnviarEmail(data, message);
                    EnviarNotificacao(data, message);
                    break;
            }
        }

        public void EnviarEmail(PostItData data, string msg)
        {
            string senderEmail = "postits_space@outlook.pt";
            string senderPassword = "PostIt123";
            string recipientEmail = tbDados.Text.Split('\n')[1];
            string subject = msg;
            string body;

            if(subject == "Passou do prazo!")
                body = $"O Post-It \"{data.Titulo}\" de periodicidade/importância \"{data.PeriodicidadeImportancia}\" acabou dia \"{data.DataHoraAtual}\"";
            else
                body = $"O Post-It \"{data.Titulo}\" de periodicidade/importância \"{data.PeriodicidadeImportancia}\" acaba dia \"{data.DataHoraAtual}\"";

            try
            {
                var fromAddress = new MailAddress(senderEmail, "PostIts Space");
                var toAddress = new MailAddress(recipientEmail);

                var smtp = new SmtpClient
                {
                    Host = "smtp-mail.outlook.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, senderPassword)
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }
            }
            catch (SmtpException smtpEx)
            {
                MessageBox.Show($"Falha ao enviar o email. Erro de SMTP: {smtpEx.Message}");
            }
            catch (FormatException formatEx)
            {
                MessageBox.Show($"Falha ao enviar o email. Erro de formato: {formatEx.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao enviar o email. Erro: {ex.Message}");
            }
        }

        public void EnviarNotificacao(PostItData data, string msg)
        {
            try
            {
                var notification = new NotificationContent
                {
                    Title = "Título da Notificação",
                    Message = msg
                };

                // Certifique-se de que o _notificationManager está inicializado
                if (_notificationManager == null)
                {
                    throw new InvalidOperationException("NotificationManager não está inicializado.");
                }

                // Exibir a notificação usando o NotificationManager
                _notificationManager.Show(notification,
                                          areaName: "defaultArea",
                                          expirationTime: TimeSpan.FromSeconds(5),
                                          onClick: null,
                                          onClose: null);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                MessageBox.Show($"Erro ao enviar notificação: {ex.Message}");
            }
        }

        private void AtualizarCalendars()
        {
            app.ver.calendar.BlackoutDates.Clear();
            app.favoritos.calendar.BlackoutDates.Clear();
            app.arquivo.calendar.BlackoutDates.Clear();

            app.ver.Model_AtualizarCalendario(app.ver.post_Its);
            app.favoritos.Model_AtualizarCalendarioFavoritos(app.favoritos.favoritos);
            app.arquivo.Model_AtualizarCalendarioArquivados(app.arquivo.arquivados);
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
            if (app.remover.post_Its != null)
                app.model.SaveListToFile(app.remover.post_Its, "remover.xml");
            if(app.favoritos.favoritos != null)
                app.model.SaveListToFile(app.favoritos.favoritos, "favoritos.xml"); // guardar lista de post-its favoritos
            if(app.arquivo.arquivados != null)
                app.model.SaveListToFile(app.arquivo.arquivados, "arquivados.xml"); // guardar lista de post-its arquivados
            if (postItsNotificados1Dia != null)
                app.model.SaveListToFile(postItsNotificados1Dia, "notificados1Dia.xml");
            if (postItsNotificados1Hora != null)
                app.model.SaveListToFile(postItsNotificados1Hora, "notificados1Hora.xml");
            if (postItsNotificados30Minutos != null)
                app.model.SaveListToFile(postItsNotificados30Minutos, "notificados30Minutos.xml");
            if (postItsNotificadosPassado != null)
                app.model.SaveListToFile(postItsNotificadosPassado, "notificadosPassado.xml");
        }

        private void btnRemover_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(0);
            btnRemover.BorderThickness = new Thickness(5);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);
            app.remover.lbPostIts.SelectedItems.Clear();
            ccWindow.Content = app.remover.MainGrid;
        }

        private void btnNovo_Click(object sender, RoutedEventArgs e)
        {
            btnVer.BorderThickness = new Thickness(0);
            btnNovo.BorderThickness = new Thickness(5);
            btnRemover.BorderThickness = new Thickness(0);
            btnFavoritos.BorderThickness = new Thickness(0);
            btnArquivados.BorderThickness = new Thickness(0);

            app.ver.plFiltros.btnRemoverFiltros_Click(app.ver.plFiltros.btnRemoverFiltros, e);
            app.ver.lbPostIts.ItemsSource = null;
            app.ver.lbPostIts.ItemsSource = app.ver.post_Its;

            app.remover.lbPostIts.ItemsSource = null;
            app.remover.lbPostIts.ItemsSource = app.remover.post_Its;

            app.favoritos.plFiltros.btnRemoverFiltros_Click(app.favoritos.plFiltros.btnRemoverFiltros, e);
            app.favoritos.lbPostItsFavoritos.ItemsSource = null;
            app.favoritos.lbPostItsFavoritos.ItemsSource = app.favoritos.favoritos;

            app.arquivo.plFiltros.btnRemoverFiltros_Click(app.arquivo.plFiltros.btnRemoverFiltros, e);
            app.arquivo.lbPostItsArquivados.ItemsSource = null;
            app.arquivo.lbPostItsArquivados.ItemsSource = app.arquivo.arquivados;

            app.novo = new View_Novo();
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Load para cabeçalho
            if ((iFoto.Background = app.model.LoadButtonBackgroundFromFile("perfilImage.xml")) == null)
                DefinirImagemPerfilComoBrush();

            if ((tbDados.Text = app.model.LoadStringFromFile("dados.xml")) == null)
                carregaDados();

            // Load para View_Ver
            app.ver.post_Its = app.model.LoadListFromFile("lista.xml");
            if (app.ver.post_Its != null)
            {
                app.ver.lbPostIts.ItemsSource = null;
                app.ver.lbPostIts.ItemsSource = app.ver.post_Its;
            }

            // Load para View_Remover
            app.remover.post_Its = app.model.LoadListFromFile("remover.xml");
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