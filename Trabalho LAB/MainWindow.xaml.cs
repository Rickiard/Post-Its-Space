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
        public string Nacionalidade { get; set; }
        public DateTime nascimento { get; set; }

        public Perfil() {}
    }

    public class Tarefa
    {
        public int id {  get; set; }
        public string titulo { get; set; }
        public string descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public string NivelImportancia {  get; set; }
        public string estado { get; set; }
        public Periodicidade periodicidade { get; set; }
        public Alerta alertaAtencipacao { get; set; }
        public Alerta alertaExecucao { get; set; }

        
        public Tarefa() { }
    }
    public class Periodicidade
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public DateTime DiasSemana { get; set; }
        
        public Periodicidade() { }
    }
    public class Alerta
    {
        public int Id { get; set; }
        public string Mensagem { get; set; }
        public DateTime DataHora { get; set; }
        public string Tipo { get; set; } // nao faço ideia do que é o tipo ou a que se refere
        public bool desligado { get; set; }

        public Alerta() { }

    }
}