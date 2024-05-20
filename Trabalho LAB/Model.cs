using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;

namespace Trabalho_LAB
{
    public class Model
    {
        public event MetodosSemParametros cancelar;
        public event MetodosComBrush AtualizarImagemPerfil;
        public event MetodosCom2Strings AtualizarDados;
        public event MetodosComIList RemoverFromList;
        public event MetodosComPostIt AdicionarFavorito;
        public event MetodosComPostIt RemoverFavorito;
        public event MetodosComPostIt ArquivarPostIt;
        public event MetodosComPostIt AdicionarPostIt;
        public event MetodosComPostIt EditarPostIt;

        public string stringEmail()
        {
            string email = string.Empty;

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\IdentityCRL\UserExtendedProperties"))
            {
                if (key != null)
                {
                    // Obtendo os nomes das subchaves (pastas) dentro de UserExtendedProperties
                    string[] subKeyNames = key.GetSubKeyNames();

                    // Iterando sobre as subchaves para encontrar o nome da pasta que representa o endereço de e-mail
                    foreach (string subKeyName in subKeyNames)
                    {
                        if (subKeyName.Contains("@")) // Verificando se o nome da subchave contém um "@" (supondo que seja um endereço de e-mail)
                        {
                            email = subKeyName;
                            break; // Saindo do loop assim que encontramos o endereço de e-mail
                        }
                    }
                }
            }

            return email;
        }

        public void Cancelar()
        {
            if (cancelar != null)
                cancelar();
        }

        public void AlterarDados(Brush newImage, string newNome, string newEmail)
        {
            if (AtualizarImagemPerfil != null)
                AtualizarImagemPerfil(newImage);
            if (AtualizarDados != null)
                AtualizarDados(newNome, newEmail);
            if (cancelar != null)
                cancelar();
        }

        public void Adicionar(Post_It post_It)
        {
            post_It.RenderTransform = null;
            post_It.CbPostItVisibility = System.Windows.Visibility.Visible;
            post_It.BtnEditarVisibility = System.Windows.Visibility.Visible;

            if (post_It.btnFavorito.Content == "★")
                AdicionarFavorito(post_It);

            if (AdicionarPostIt != null)
                AdicionarPostIt(post_It);

            if(cancelar != null)
                cancelar();
        }

        public void RemoverPostIts(IList selecionados)
        {
            if (RemoverFromList != null)
                RemoverFromList(selecionados);
        }

        public void favoritar(Post_It post_It)
        {
            if (AdicionarFavorito != null)
                AdicionarFavorito(post_It);
        }

        public void desfavoritar(Post_It post_It)
        {
            if (RemoverFavorito != null)
                RemoverFavorito(post_It);
        }

        public void arquivar(Post_It post_It)
        {
            if (ArquivarPostIt != null)
                ArquivarPostIt(post_It);
        }

        public void Editar(Post_It post_It)
        {
            post_It.RenderTransform = null;
            post_It.CbPostItVisibility = System.Windows.Visibility.Visible;
            post_It.BtnEditarVisibility = System.Windows.Visibility.Visible;

            if (post_It.btnFavorito.Content == "★")
                AdicionarFavorito(post_It);

            if (EditarPostIt != null)
                EditarPostIt(post_It);

            if (cancelar != null)
                cancelar();
        }
    }
}
