using System.Configuration;
using System.Data;
using System.Windows;

namespace Trabalho_LAB
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public Model model;
        public View_Remover remover;

        public App()
        {
            model = new Model();
            remover = new View_Remover();
        }
    }
}
