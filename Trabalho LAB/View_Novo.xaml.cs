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
        }

        private void Nota_TextChanged(object sender, TextChangedEventArgs e)
        {
            PostItPreview.Nota.Text = Nota.Text;
        }

        private void Titulo_TextChanged(object sender, TextChangedEventArgs e)
        {
            PostItPreview.tbTitulo.Text = Titulo.Text;
        }

        private void data_fim_LostFocus(object sender, RoutedEventArgs e)
        {
            PostItPreview.tbDataHora.Text = data_fim.Text;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Semanal.IsChecked == true)
                PostItPreview.tbDados.Text = "Semanal - " + cbImportancia.Text;
            else if (Diaria.IsChecked == true)
                PostItPreview.tbDados.Text = "Diária - " + cbImportancia.Text;
            else
                PostItPreview.tbDados.Text = "Periodicidade - " + cbImportancia.Text;
        }

        private void Diaria_Checked(object sender, RoutedEventArgs e)
        {
            PostItPreview.tbDados.Text = "Diária - " + cbImportancia.Text;
        }

        private void Semanal_Checked(object sender, RoutedEventArgs e)
        {
            PostItPreview.tbDados.Text = "Semanal - " + cbImportancia.Text;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            app.model.Cancelar();
            app.novo = new View_Novo();
        }

        private void btnCriar_Click(object sender, RoutedEventArgs e)
        {   
            app.model.Adicionar(PostItPreview);
            app.novo = new View_Novo();
        }

        private void cbEstado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PostItPreview.cbPostIt.SelectedItem = cbEstado.SelectedItem;
        }
    }
}
