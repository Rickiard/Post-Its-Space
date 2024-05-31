using System;
using System.Collections.Generic;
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
            if (Nota.Text == string.Empty)
            {
                PostItPreview.Nota.Text = "Nota";
                PostItPreview.Nota.Opacity = 0.5;
            }
            else
            {
                PostItPreview.Nota.Opacity = 1;
                PostItPreview.Nota.Text = Nota.Text;
            }
        }

        private void Titulo_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(Titulo.Text == string.Empty)
            {
                PostItPreview.tbTitulo.Text = "Título";
                PostItPreview.tbTitulo.Opacity = 0.5;
            }
            else
            {
                PostItPreview.tbTitulo.Opacity = 1;
                PostItPreview.tbTitulo.Text = Titulo.Text;
            }
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Obtenha o item selecionado como um ComboBoxItem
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
                if(Diaria.IsChecked == true)
                {
                    if (email.IsChecked == true && notificaçao.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Diária - " + cbImportancia.Text, "EmailNotificacao");
                    else if (email.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Diária - " + cbImportancia.Text, "Email");
                    else if (notificaçao.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Diária - " + cbImportancia.Text, "Notificacao");
                    else
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Diária - " + cbImportancia.Text, "Nada");
                }
                else if(Semanal.IsChecked == true)
                {
                    if(email.IsChecked == true && notificaçao.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Semanal - " + cbImportancia.Text, "EmailNotificacao");
                    else if (email.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Semanal - " + cbImportancia.Text, "Email");
                    else if(notificaçao.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Semanal - " + cbImportancia.Text, "Notificacao");
                    else
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Semanal - " + cbImportancia.Text, "Nada");
                }
                else
                {
                    if (email.IsChecked == true && notificaçao.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Uma vez - " + cbImportancia.Text, "EmailNotificacao");
                    else if (email.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Uma vez - " + cbImportancia.Text, "Email");
                    else if (notificaçao.IsChecked == true)
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Uma vez - " + cbImportancia.Text, "Notificacao");
                    else
                        postItData = new PostItData(Titulo.Text, Nota.Text, cbEstado.SelectedIndex, "☆", data_inicio.Text, data_fim.Text, "Uma vez - " + cbImportancia.Text, "Nada");
                }

                app.model.Adicionar(postItData);
                app.novo = new View_Novo();
            }
            else
                MessageBox.Show("Itens necessários à criação por preencher.", "Falta de informação!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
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
    }
}
