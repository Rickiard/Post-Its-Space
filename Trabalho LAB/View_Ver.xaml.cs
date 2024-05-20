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
using System.Xml;
using Microsoft.Toolkit.Uwp.Notifications; // Namespace para notificações de toast

namespace Trabalho_LAB
{
    /// <summary>
    /// Lógica interna para View_Ver.xaml
    /// </summary>
    public partial class View_Ver : Window
    {
        private App app;
        public List<Post_It> post_Its;

        public View_Ver()
        {
            InitializeComponent();

            app = App.Current as App;
            post_Its = new List<Post_It>();

            app.model.AdicionarPostIt += Model_AdicionarPostIt;
        }

        private void Model_AdicionarPostIt(Post_It post_It)
        {
            post_Its.Add(post_It);

            lbPostIts.ItemsSource = null;
            lbPostIts.ItemsSource = post_Its;
        }
    }
}
