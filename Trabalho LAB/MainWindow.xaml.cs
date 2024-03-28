using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Trabalho_LAB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
    
    public class Perfil
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Fotografiapath { get; set; }    //usar apenas caso nao se consiga usar o metodo a baixo
        public Image Fotografia { get; set; }     //usar este metodo se possivel

        public Perfil() {}
    }

    public class Tarefa
    {
        public int id {  get; set; }
        public string titulo { get; set; }
        public string descricao { get; set; }
        //Falta data Inicia 
        //Falta data Termino 
        //Falta Nivel de importancia
        public string estado { get; set; }
        public string periodicidade { get; set; }
        public string alertaAtencipacao { get; set; }
        public string alertaExecucao { get; set; }

        
        public Tarefa() { }
    }
    public class Periodicidade
    {
        public int id { get; set; }
        public +
    }

}