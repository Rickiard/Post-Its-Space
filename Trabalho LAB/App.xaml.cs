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
        public Model model { get; private set; }
        public View_Remover remover { get; private set; }
        public View_Arquivados arquivo { get; private set; }
        public View_Favoritos favoritos { get; private set; }
        public View_Novo novo { get; private set; }
        public View_Perfil perfil { get; private set; }
        public View_Ver ver {  get; private set; }
        public View_Editar editar { get; private set; }

        public App()
        {
            model = new Model();
            remover = new View_Remover();
            arquivo = new View_Arquivados();
            favoritos = new View_Favoritos();
            novo = new View_Novo();
            perfil = new View_Perfil();
            ver = new View_Ver();
            editar = new View_Editar();
        }
    }
}
