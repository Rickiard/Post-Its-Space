using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace Trabalho_LAB
{
    public delegate void MetodosSemParametros();
    public delegate void MetodosComBrush(Brush brush);
    public delegate void MetodosCom2Strings(string str1,string str2);
    public delegate void MetodosComIList(IList selecionados);
    public delegate void MetodosComPostIt(Post_It post_It);
    public delegate void MetodosCom6Strings(string str1, string str2, string str3, string str4, string str5, string str6);
    public delegate bool MetodosComRetorno(Grid grid);
    public delegate void MetodosComListPostIt(List<Post_It> post_Its);
    public delegate void MetodosComViewVer(View_Ver ver);
    public delegate void MetodosComViewArquivados(View_Arquivados arquivados);
    public delegate void MetodosComViewFavoritos(View_Favoritos favoritos);
}
