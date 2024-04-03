using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_LAB.Models
{
    public class Perfil
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Fotografiapath { get; set; }    //usar apenas caso nao se consiga usar o metodo a baixo
        public Image Fotografia { get; set; }     //usar este metodo se possivel
        public string Nacionalidade { get; set; } //Adicionamos pode ser para apagar 
        public DateTime nascimento { get; set; }  //Adicionamos pode ser para apagar 

        public Perfil() { }
    }
}
