using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Mail;
using System.Net;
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
using System.Net.Mail.Abstractions;
using System.Reflection;
using SmtpClient = System.Net.Mail.SmtpClient;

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

            InitializeComponent();

            Titulo.MaxLength = 12;
            Nota.MaxLength = 100;
        }

        private void Nota_TextChanged(object sender, TextChangedEventArgs e)
        {
            PostItPreview.Nota.Opacity = 1;
            PostItPreview.Nota.Text = Nota.Text;
        }

        private void Titulo_TextChanged(object sender, TextChangedEventArgs e)
        {
            PostItPreview.tbTitulo.Opacity = 1;
            PostItPreview.tbTitulo.Text = Titulo.Text;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Obtenha o item selecionado como um ComboBoxposItem
            ComboBoxItem itemSelecionado = (ComboBoxItem)cbImportancia.SelectedItem;
            // Obtenha o texto do item selecionado
            string textoSelecionado = itemSelecionado.Content.ToString();

            switch (cbImportancia.SelectedIndex)
            {
                case 3:
                    PostItPreview.background.Background = new SolidColorBrush(Color.FromRgb(144, 238, 144)); // Verde Claro
                    if (email != null)
                    {
                        email.IsChecked = false;
                        email.IsEnabled = true;
                    }
                    if (notificaçao != null)
                    {
                        notificaçao.IsChecked = false;
                        notificaçao.IsEnabled = true;
                    }

                    break;
                case 2:
                    PostItPreview.background.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xFF, 0x99)); // Dourado/Amarelo Escuro
                    if (email != null)
                    {
                        email.IsChecked = false;
                        email.IsEnabled = true;
                    }
                    if (notificaçao != null)
                    {
                        notificaçao.IsChecked = false;
                        notificaçao.IsEnabled = true;
                    }
                    break;
                case 1:
                    PostItPreview.background.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0)); // Amarelo
                    if (email != null)
                    {
                        email.IsChecked = false;
                        email.IsEnabled = true;
                    }
                    if (notificaçao != null)
                    {
                        notificaçao.IsChecked = false;
                        notificaçao.IsEnabled = true;
                    }
                    break;
                case 0:
                    PostItPreview.background.Background = new SolidColorBrush(Color.FromRgb(255, 165, 0)); // Laranja
                    if (email != null)
                    {
                        email.IsChecked = true;
                        email.IsEnabled = false;
                    }
                    if (notificaçao != null)
                    {
                        notificaçao.IsChecked = true;
                        notificaçao.IsEnabled = false;
                    }
                    break; 
            }

            PostItPreview.tbDados.Opacity = 1;

            if (Diaria.IsChecked == true)
                PostItPreview.tbDados.Text = "Diária - " + textoSelecionado;
            else if (Semanal.IsChecked == true)
                PostItPreview.tbDados.Text = "Semanal - " + textoSelecionado;
            else if (UmaVez.IsChecked == true)
                PostItPreview.tbDados.Text = "Uma vez - " + textoSelecionado;
            else
                PostItPreview.tbDados.Text = " - " + textoSelecionado;
        }

        private void Diaria_Checked(object sender, RoutedEventArgs e)
        {
            PostItPreview.tbDados.Opacity = 1;
            PostItPreview.tbDados.Text = "Diária - " + cbImportancia.Text;
        }

        private void Semanal_Checked(object sender, RoutedEventArgs e)
        {
            PostItPreview.tbDados.Opacity = 1;
            PostItPreview.tbDados.Text = "Semanal - " + cbImportancia.Text;
        }

        private void UmaVez_Checked(object sender, RoutedEventArgs e)
        {
            PostItPreview.tbDados.Opacity = 1;
            if (cbImportancia != null)
                PostItPreview.tbDados.Text = "Uma vez - " + cbImportancia.Text;
            else
                PostItPreview.tbDados.Text = "Uma vez - ";
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            app.model.Cancelar();
            app.novo = new View_Novo();
        }

        private void btnCriar_Click(object sender, RoutedEventArgs e)
        {
            PostItData postItData = null;

            if (DateTime.Parse(data_inicio.Text) > DateTime.Parse(data_fim.Text))
            {
                MessageBox.Show("Intervalo Inválido!", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (cbImportancia.Text != "" && cbEstado.Text != "" && Titulo.Text != "" && Nota.Text != "")
            {
                string importancia = Diaria.IsChecked == true ? "Diária" :
                                     Semanal.IsChecked == true ? "Semanal" :
                                     "Uma vez";
                importancia += " - " + cbImportancia.Text;

                string notificacaoTipo = (email.IsChecked == true && notificaçao.IsChecked == true) ? "EmailNotificacao" :
                                         (email.IsChecked == true) ? "Email" :
                                         (notificaçao.IsChecked == true) ? "Notificacao" :
                                         "Nada";

                postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, importancia, notificacaoTipo);

                app.model.Adicionar(postItData);
                app.novo = new View_Novo();

                // Adicionar lógica para notificação por email
                if (notificacaoTipo.Contains("Email"))
                {
                    DateTime dataInicio = DateTime.Parse(data_inicio.Text);
                    DateTime dataAtual = DateTime.Now;
                    TimeSpan diferenca = dataInicio - dataAtual;

                    // Subtrai 30 minutos da diferença
                    diferenca = diferenca.Add(new TimeSpan(0, -30, 0));

                    if (diferenca.TotalMilliseconds > 0)
                    {
                        System.Timers.Timer timer = new System.Timers.Timer(diferenca.TotalMilliseconds);
                        timer.Elapsed += async (s, args) =>
                        {
                            // Para o timer após a execução do evento
                            timer.Stop();
                            timer.Dispose();

                            string fromMail = "post.it.appv2@gmail.com";
                            string fromPassword = "dvev jwwb smgv etex";
                            string toMail = app.model.stringEmail(); // Certifique-se de que isso retorna um email válido
                            string subject = "Lembrete";
                            string body = $"Tem uma tarefa prestes a começar: \n Título: {Titulo.Text},\n Data: {data_inicio.Text}, \n Importância: {cbImportancia.Text}";

                            MailMessage messagetouser = new MailMessage(fromMail, toMail)
                            {
                                Subject = subject,
                                Body = body,
                            };

                            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
                            {
                                Port = 587,
                                Credentials = new NetworkCredential(fromMail, fromPassword),
                                EnableSsl = true,
                            };
                            try
                            {
                                await smtpClient.SendMailAsync(messagetouser);
                                MessageBox.Show("Email enviado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            catch (Exception ex)
                            {
                                // Trate a exceção aqui
                                MessageBox.Show($"Erro ao enviar email: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        };
                        timer.Start();
                    }
                    else
                    {
                        MessageBox.Show("O horário definido para a tarefa já passou ou é muito próximo para enviar um lembrete.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Itens necessários à criação por preencher.", "Falta de informação!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
        }


        private void cbEstado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PostItPreview.cbPostIt.SelectedItem = cbEstado.SelectedItem;
        }

        private void data_fim_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            PostItPreview.tbDataHora.Opacity = 1;
            PostItPreview.tbDataHora.Text = data_fim.Text;
        }

        private void email_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
