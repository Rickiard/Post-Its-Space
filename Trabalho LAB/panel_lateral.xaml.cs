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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Shell;

namespace Trabalho_LAB
{
    /// <summary>
    /// Interação lógica para panel_lateral.xam
    /// </summary>
    public partial class panel_lateral : UserControl
    {
        private App app;
        string iconFiltro = Directory.GetCurrentDirectory();
        string tempPath = String.Empty;

        public panel_lateral()
        {
            app = App.Current as App;

            InitializeComponent();
            sidePanel.Visibility = Visibility.Collapsed;
            btnRemoverFiltros.Visibility = Visibility.Collapsed;

            //definicao do icon
            while (!File.Exists(tempPath))
            {
                iconFiltro = (Directory.GetParent(iconFiltro.ToString())).ToString();
                tempPath = iconFiltro + "\\Assets\\Rectangle 24.png";
            }

            Uri icon = new Uri(tempPath, UriKind.RelativeOrAbsolute); //obter icon
            iFiltroIcon.Source = BitmapFrame.Create(icon); //define o icon
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int count = 0;
            string filtrosAplicados = string.Empty;

            if (cbImportancia.Text != "")
            {
                count++;
                filtrosAplicados += cbImportancia.Text;
            }
                
            if (cbEstado.Text != "")
            {
                count++;
                if(filtrosAplicados == "")
                    filtrosAplicados += cbEstado.Text;
                else
                    filtrosAplicados += ", " + cbEstado.Text;
            }

            if (cbLembrete.Text != "")
            {
                count++;
                if (filtrosAplicados == "")
                    filtrosAplicados += "Lembrete(" + cbLembrete.Text + ")";
                else
                    filtrosAplicados += ", " + "Lembrete(" + cbLembrete.Text + ")";
            }

            if(tbTitulo.Text != "")
            {
                count++;
                if (filtrosAplicados == "")
                    filtrosAplicados += "Título(" + tbTitulo.Text + ")";
                else
                    filtrosAplicados += ", " + "Título(" + tbTitulo.Text + ")";
            }

            if(dpFiltroAte.Text != "" || dpFiltroDe.Text != "")
            {
                count++;
                if (filtrosAplicados == "")
                    filtrosAplicados += dpFiltroDe.Text + dpFiltroAte.Text;
                else
                    filtrosAplicados += ", " + dpFiltroDe.Text + dpFiltroAte.Text;
            }

            tbFiltros.Text = "Filtros Aplicados(" + count + "): " + filtrosAplicados;

            // app.model.Filtrar(cbImportancia.Text, cbEstado.Text, cbLembrete.Text, tbTitulo.Text, dpFiltroDe.Text, dpFiltroAte.Text);

            sidePanel.Visibility = Visibility.Collapsed;

            if(count > 0)
            {
                btnRemoverFiltros.Visibility = Visibility.Visible;
            }
        }

        private void btnRemoverFiltros_Click(object sender, RoutedEventArgs e)
        {
            cbImportancia.SelectedIndex = 4;
            cbEstado.SelectedIndex = 3;
            cbLembrete.SelectedIndex = 2;
            tbTitulo.Text = "";
            dpFiltroDe.Text = "";
            dpFiltroAte.Text = "";
            Button_Click(sender, e);
        }

        private void btnFiltros_Click(object sender, RoutedEventArgs e)
        {
            if(sidePanel.Visibility == Visibility.Collapsed)
                // Mostrar o painel lateral
                sidePanel.Visibility = Visibility.Visible;
            else
                // Ocultar o painel lateral
                sidePanel.Visibility = Visibility.Collapsed;
        }
    }
}
