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
        public View_Arquivados arquivo;
        public View_Favoritos favoritos;
        public View_Novo novo;

        public App()
        {
            model = new Model();
            remover = new View_Remover();
            arquivo = new View_Arquivados();
            favoritos = new View_Favoritos();
            novo = new View_Novo();
        }
    }
}
