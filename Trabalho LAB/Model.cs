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

        //public void GuardarDados(Brush newImage, string newNome, string newEmail)
        //{
        //    string tempPath = string.Empty;
        //    string iconPath = Directory.GetCurrentDirectory();

        //    while (!Directory.Exists(tempPath))
        //    {
        //        iconPath = Directory.GetParent(iconPath).ToString();
        //        tempPath = Path.Combine(iconPath, "Assets");
        //    }

        //    // Verificar se o diretório existe, se não, criar
        //    if (!Directory.Exists(tempPath))
        //    {
        //        Directory.CreateDirectory(tempPath);
        //    }

        //    // Gerar o caminho completo do arquivo
        //    string filePath = Path.Combine(tempPath, "dados.txt");

        //    // Convertendo a Brush em BitmapSource
        //    var renderTargetBitmap = new RenderTargetBitmap(
        //        100, // largura da imagem
        //        100, // altura da imagem
        //        96,  // dpi horizontal
        //        96,  // dpi vertical
        //        PixelFormats.Pbgra32);

        //    renderTargetBitmap.Render(newImage);

        //    // Codificando a imagem em PNG e salvando no arquivo
        //    var pngEncoder = new PngBitmapEncoder();
        //    pngEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));

        //    using (var fileStream = new FileStream(Path.ChangeExtension(filePath, "png"), FileMode.Create))
        //    {
        //        pngEncoder.Save(fileStream);
        //    }

        //    // Escrever os dados adicionais no arquivo de texto
        //    using (StreamWriter writer = new StreamWriter(filePath, true))
        //    {
        //        writer.WriteLine($"Nome: {newNome}");
        //        writer.WriteLine($"Email: {newEmail}");
        //        writer.WriteLine($"Caminho da imagem: {Path.ChangeExtension(filePath, "png")}");
        //    }
        //}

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
    }
}
