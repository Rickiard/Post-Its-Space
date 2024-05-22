using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Xml;
using System.Xml.Serialization;
using System.Windows.Markup;
using System.Windows.Controls;
using System.Windows;
using System.Diagnostics;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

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
        public event MetodosSemParametros AtualizarCores;
        public event MetodosCom6Strings AplicarFiltro;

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

        public void Adicionar(PostItData data)
        {
            Post_It post_It = new Post_It(data);

            if (AdicionarPostIt != null)
                AdicionarPostIt(post_It);

            if(cancelar != null)
                cancelar();

            if (AtualizarCores != null)
                AtualizarCores();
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

        public void SaveListToFile(List<Post_It> list, string filename)
        {
            string dataPath = Directory.GetCurrentDirectory();
            string tempPath3 = string.Empty;

            // Encontrar o diretório Data
            while (!Directory.Exists(tempPath3))
            {
                dataPath = Directory.GetParent(dataPath).ToString();
                tempPath3 = Path.Combine(dataPath, "Data");
            }

            // Caminho completo do arquivo
            string filePath = Path.Combine(tempPath3, filename);

            // Serializar a lista para XAML e salvar no arquivo
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                XmlWriterSettings settings = new XmlWriterSettings { Indent = true };
                using (XmlWriter writer = XmlWriter.Create(fs, settings))
                {
                    foreach(Post_It post_It in list)
                    {
                        XamlWriter.Save(post_It.data, writer);
                    }
                }
            }
        }

        public void SaveButtonBackgroundToFile(Button btn, string filename)
        {
            string filePath = GetFilePath(filename);
            if (filePath == null)
                return;

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                XmlWriterSettings settings = new XmlWriterSettings { Indent = true };
                using (XmlWriter writer = XmlWriter.Create(fs, settings))
                {
                    XamlWriter.Save(btn.Background, writer);
                }
            }
        }

        public void SaveStringToFile(string dados, string filename)
        {
            string dataPath = Directory.GetCurrentDirectory();
            string tempPath3 = string.Empty;

            // Encontrar o diretório Data
            while (!Directory.Exists(tempPath3))
            {
                dataPath = Directory.GetParent(dataPath).ToString();
                tempPath3 = Path.Combine(dataPath, "Data");
            }

            // Caminho completo do arquivo
            string filePath = Path.Combine(tempPath3, filename);

            // Serializar a lista para XAML e salvar no arquivo
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                XmlWriterSettings settings = new XmlWriterSettings { Indent = true };
                using (XmlWriter writer = XmlWriter.Create(fs, settings))
                {
                        XamlWriter.Save(dados, writer);
                }
            }
        }

        public List<Post_It> LoadListFromFile(string filename)
        {
            string filePath = GetFilePath(filename);
            if (filePath == null || !File.Exists(filePath))
            {
                Debug.WriteLine("Arquivo não encontrado ou caminho inválido.");
                return null;
            }

            FileInfo fileInfo = new FileInfo(filePath);
            if (fileInfo.Length == 0)
            {
                Debug.WriteLine("Arquivo vazio.");
                return new List<Post_It>(); // Retorna uma lista vazia se o arquivo estiver vazio
            }

            List<Post_It> postIts = new List<Post_It>();

            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    XmlReaderSettings settings = new XmlReaderSettings
                    {
                        IgnoreWhitespace = true // Ignora espaços em branco entre elementos
                    };
                    using (XmlReader reader = XmlReader.Create(fs, settings))
                    {
                        reader.MoveToContent(); // Move para o conteúdo do documento
                        Debug.WriteLine("Movido para o conteúdo do documento XML.");

                        // Define o namespace
                        string namespaceURI = "clr-namespace:Trabalho_LAB;assembly=Trabalho LAB";

                        // Loop através dos elementos até o final do documento
                        while (reader.Read())
                        {
                            // Verifica se o elemento atual é um elemento de PostItData dentro do namespace
                            if (reader.NodeType == XmlNodeType.Element && reader.Name == "PostItData" && reader.NamespaceURI == namespaceURI)
                            {
                                try
                                {
                                    // Lê os atributos do elemento PostItData
                                    string titulo = reader.GetAttribute("Titulo");
                                    string nota = reader.GetAttribute("Nota");
                                    string estadoStr = reader.GetAttribute("Estado");
                                    bool estadoParsed = int.TryParse(estadoStr, out int estado);
                                    string favorito = reader.GetAttribute("Favorito");
                                    string dataHoraInicio = reader.GetAttribute("DataHoraInicio");
                                    string dataHoraFim = reader.GetAttribute("DataHoraFim");
                                    string periodicidadeImportancia = reader.GetAttribute("PeriodicidadeImportancia");
                                    string notificacao = reader.GetAttribute("Notificacao");

                                    // Verifica se os atributos são nulos ou inválidos
                                    if (titulo == null || nota == null || !estadoParsed || favorito == null || dataHoraInicio == null || dataHoraFim == null || periodicidadeImportancia == null || notificacao == null)
                                    {
                                        Debug.WriteLine("Atributo inválido encontrado no elemento PostItData.");
                                        continue;
                                    }

                                    // Cria um objeto PostItData com os atributos lidos
                                    PostItData data = new PostItData(titulo, nota, estado, favorito, dataHoraInicio, dataHoraFim, periodicidadeImportancia, notificacao);

                                    // Adiciona o objeto Post_It à lista
                                    postIts.Add(new Post_It(data));
                                    Debug.WriteLine("Post_It adicionado: " + titulo);
                                }
                                catch (Exception ex)
                                {
                                    // Log de erro ou tratamento específico, se necessário
                                    Debug.WriteLine($"Erro ao ler elemento PostItData: {ex.Message}");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log de erro ou tratamento específico, se necessário
                Debug.WriteLine($"Erro ao ler o arquivo XML: {ex.Message}");
                return new List<Post_It>();
            }

            return postIts;
        }


        public string LoadStringFromFile(string filename)
        {
            string filePath = GetFilePath(filename);
            if (filePath == null || !File.Exists(filePath))
                return null;

            FileInfo fileInfo = new FileInfo(filePath);
            if (fileInfo.Length == 0)
                return null; // Retorna null se o arquivo estiver vazio

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                XmlReaderSettings settings = new XmlReaderSettings();
                using (XmlReader reader = XmlReader.Create(fs, settings))
                {
                    return (string)XamlReader.Load(reader);
                }
            }
        }

        public Brush LoadButtonBackgroundFromFile(string filename)
        {
            string filePath = GetFilePath(filename);
            if (filePath == null || !File.Exists(filePath))
                return null;

            FileInfo fileInfo = new FileInfo(filePath);
            if (fileInfo.Length == 0)
                return null; // Retorna null se o arquivo estiver vazio

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                XmlReaderSettings settings = new XmlReaderSettings();
                using (XmlReader reader = XmlReader.Create(fs, settings))
                {
                    return (Brush)XamlReader.Load(reader);
                }
            }
        }

        private string GetFilePath(string filename)
        {
            string dataPath = Directory.GetCurrentDirectory();
            string tempPath3 = string.Empty;

            while (!Directory.Exists(tempPath3))
            {
                dataPath = Directory.GetParent(dataPath).ToString();
                tempPath3 = Path.Combine(dataPath, "Data");
                if (dataPath == Directory.GetDirectoryRoot(dataPath))
                    return null; // If we reached the root and didn't find the "Data" directory, return null.
            }

            return Path.Combine(tempPath3, filename);
        }

        public void Filtrar(string importancia, string estado, string lembrete, string titulo, string dataDe, string dataAte)
        {
            if(AplicarFiltro != null)
                AplicarFiltro(importancia, estado, lembrete, titulo, dataDe, dataAte);
        }
    }
}
