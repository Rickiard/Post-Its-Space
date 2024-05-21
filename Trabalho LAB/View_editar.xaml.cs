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
    /// Interaction logic for View_editar.xaml
    /// </summary>
    public partial class View_editar : Window
    {
        private App app;

        public View_editar()
        {
            app = App.Current as App;
            
            InitializeComponent();
            
        }
    }
}
