using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Trabalho_LAB
{
    public class Model
    {
        public event MetodosSemParametros cancelar;
        public event MetodosComBrush AtualizarImagemPerfil;
        public event MetodosCom2Strings AtualizarDados;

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
    }
}
