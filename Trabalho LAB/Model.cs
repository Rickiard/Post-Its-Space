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
using System.Security.Cryptography.X509Certificates;
using System.Net.Mail;
using System.Net;

namespace Trabalho_LAB
{
    public class Model
    {
        public event MetodosSemParametros cancelar;
        public event MetodosComBrush AtualizarImagemPerfil;
        public event MetodosCom2Strings AtualizarDados;
        public event MetodosComListPostIt RemoverFromList;
        public event MetodosComPostIt AdicionarFavorito;
        public event MetodosComPostIt RemoverFavorito;
        public event MetodosComPostIt ArquivarPostIt;
        public event MetodosComPostIt AdicionarPostIt;
        public event MetodosSemParametros AtualizarCores;
        public event MetodosCom6Strings AplicarFiltro;
        public event MetodosCom6Strings AplicarFiltroFavoritos;
        public event MetodosCom6Strings AplicarFiltroArquivados;
        public event MetodosComRetorno QualCCWindow;
        public event MetodosComListPostIt AtualizarCalendario;
        public event MetodosComListPostIt AtualizarCalendarioFavoritos;
        public event MetodosComListPostIt AtualizarCalendarioArquivados;
        public event MetodosComPostIt EditarPostIt;
        public event MetodosComPostIt EditarPostItFavoritos;
        public event MetodosSemParametros MudarCC;
        public event MetodosComViewFavoritos MudarCCFavoritos;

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
        
        public void SendMail(string email)
        {
            string fromMail = "glcpon87@gmail.com";
            string fromPassword = "cqaswqldjhrgaqyd";

            MailMessage message = new MailMessage();
            message.From = new MailAddress(fromMail);
            message.Subject = "Teste De Mail";
            message.To.Add(new MailAddress("glcpon87@gmail.com"));
            message.Body = "<html><body> Teste Body </body></html>";
            message.IsBodyHtml= true;

            using (var smtpClient = new SmtpClient("smtp.gmail.com", 587))
            {
               /* Port = 587,
                Credentials = new NetworkCredential(fromMail, fromPassword),
                EnableSsl = true,*/ 

                smtpClient.Credentials = new NetworkCredential(fromMail, fromPassword);
                smtpClient.EnableSsl = true;
                smtpClient.Send(message);
            };

           /* SmtpClient.Send(message);*/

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

            if (AtualizarCores != null)
                AtualizarCores();

            if(cancelar != null)
                cancelar();
        }

        public void RemoverPostIts(List<Post_It> selecionados)
        {
            if (RemoverFromList != null)
                RemoverFromList(selecionados);
        }

        public void favoritar(Post_It post_It)
        {
            post_It.data.Favorito = "★";

            if (AdicionarFavorito != null)
                AdicionarFavorito(post_It);
        }

        public void desfavoritar(Post_It post_It)
        {
            post_It.data.Favorito = "☆";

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

            // Find the Data directory
            while (!Directory.Exists(tempPath3))
            {
                dataPath = Directory.GetParent(dataPath).ToString();
                tempPath3 = Path.Combine(dataPath, "Data");
            }

            // Full file path
            string filePath = Path.Combine(tempPath3, filename);

            // Serialize the list to XML and save to file
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                XmlWriterSettings settings = new XmlWriterSettings { Indent = true };
                using (XmlWriter writer = XmlWriter.Create(fs, settings))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("PostIts");

                    foreach (Post_It post_It in list)
                    {
                        writer.WriteStartElement("PostItData", "clr-namespace:Trabalho_LAB;assembly=Trabalho LAB");

                        writer.WriteAttributeString("Id", post_It.data.Id.ToString());
                        writer.WriteAttributeString("Titulo", post_It.data.Titulo);
                        writer.WriteAttributeString("Nota", post_It.data.Nota);
                        writer.WriteAttributeString("Estado", post_It.data.Estado.ToString());
                        writer.WriteAttributeString("Favorito", post_It.data.Favorito);
                        writer.WriteAttributeString("DataHoraInicio", post_It.data.DataHoraInicio);
                        writer.WriteAttributeString("DataHoraAtual", post_It.data.DataHoraAtual);
                        writer.WriteAttributeString("DataHoraFim", post_It.data.DataHoraFim);
                        writer.WriteAttributeString("PeriodicidadeImportancia", post_It.data.PeriodicidadeImportancia);
                        writer.WriteAttributeString("Notificacao", post_It.data.Notificacao);

                        writer.WriteEndElement();
                    }

                    writer.WriteEndElement();
                    writer.WriteEndDocument();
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
            List<Post_It> postIts = new List<Post_It>();

            string filePath = GetFilePath(filename);
            if (filePath == null || !File.Exists(filePath))
            {
                // MessageBox.Show("Arquivo não encontrado ou caminho inválido."); // Debug
                return postIts;
            }

            FileInfo fileInfo = new FileInfo(filePath);
            if (fileInfo.Length == 0)
            {
                // MessageBox.Show("Arquivo vazio."); // Debug
                return postIts;
            }

            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    XmlReaderSettings settings = new XmlReaderSettings
                    {
                        IgnoreWhitespace = true
                    };

                    using (XmlReader reader = XmlReader.Create(fs, settings))
                    {
                        reader.MoveToContent();
                        // MessageBox.Show("Movido para o conteúdo do documento XML."); // Debug

                        // Checar se o Root Element é <PostIts>
                        if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "PostIts")
                        {
                            string namespaceURI = "clr-namespace:Trabalho_LAB;assembly=Trabalho LAB";

                            while (reader.Read())
                            {
                                if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "PostItData" && reader.NamespaceURI == namespaceURI)
                                {
                                    // Ler os atributos
                                    string id = reader.GetAttribute("Id");
                                    string titulo = reader.GetAttribute("Titulo");
                                    string nota = reader.GetAttribute("Nota");
                                    string estadoStr = reader.GetAttribute("Estado");
                                    string favorito = reader.GetAttribute("Favorito");
                                    string dataHoraInicio = reader.GetAttribute("DataHoraInicio");
                                    string dataHoraAtual = reader.GetAttribute("DataHoraAtual");
                                    string dataHoraFim = reader.GetAttribute("DataHoraFim");
                                    string periodicidadeImportancia = reader.GetAttribute("PeriodicidadeImportancia");
                                    string notificacao = reader.GetAttribute("Notificacao");

                                    // Validar os atributos
                                    if (id == null || titulo == null || nota == null || !int.TryParse(estadoStr, out int estado) ||
                                        favorito == null || dataHoraInicio == null || dataHoraAtual == null || dataHoraFim == null ||
                                        periodicidadeImportancia == null || notificacao == null)
                                    {
                                        MessageBox.Show("Atributo inválido encontrado no elemento PostItData."); // Debug
                                        continue;
                                    }

                                    // Carregar Post-Its
                                    PostItData data = new PostItData(id, titulo, nota, estado, favorito, dataHoraInicio, dataHoraAtual, dataHoraFim, periodicidadeImportancia, notificacao);
                                    postIts.Add(new Post_It(data));
                                    // MessageBox.Show("Post_It adicionado: " + titulo); // Debug
                                }
                            }
                        }
                        else
                        {
                            // MessageBox.Show("Elemento raiz não encontrado ou incorreto."); // Debug
                        }
                    }
                }
            }
            catch (XmlException xmlEx)
            {
               // MessageBox.Show($"Erro de XML: {xmlEx.Message}\nLinha: {xmlEx.LineNumber}, Posição: {xmlEx.LinePosition}"); // Debug
            }
            catch (Exception ex)
            {
               // MessageBox.Show($"Erro ao ler o arquivo XML: {ex.Message}\n{ex.StackTrace}"); // Debug
               // if (ex.InnerException != null)
               // {
               //    MessageBox.Show($"Inner exception: {ex.InnerException.Message}"); // Debug
               // }
            }

            if (AtualizarCores != null)
                AtualizarCores();

            if(filename == "lista.xml")
            {
                if (AtualizarCalendario != null)
                    AtualizarCalendario(postIts);
            }
            else if (filename == "favoritos.xml")
            {
                if (AtualizarCalendarioFavoritos != null)
                    AtualizarCalendarioFavoritos(postIts);
            }
            else if (filename == "arquivados.xml")
            {
                if (AtualizarCalendarioArquivados != null)
                    AtualizarCalendarioArquivados(postIts);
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

        public void FiltrarFavoritos(string importancia, string estado, string lembrete, string titulo, string dataDe, string dataAte)
        {
            if (AplicarFiltroFavoritos != null)
                AplicarFiltroFavoritos(importancia, estado, lembrete, titulo, dataDe, dataAte);
        }

        public void FiltrarArquivados(string importancia, string estado, string lembrete, string titulo, string dataDe, string dataAte)
        {
            if (AplicarFiltroArquivados != null)
                AplicarFiltroArquivados(importancia, estado, lembrete, titulo, dataDe, dataAte);
        }

        // Ordenação dos Post-Its
         
        private string ExtrairImportancia(string periodicidadeImportancia)
        {
            var partes = periodicidadeImportancia.Split(" - ");
            return partes.Length > 1 ? partes[1] : string.Empty;
        }

        private Dictionary<string, int> importanciaMap = new Dictionary<string, int>
        {
            { "Prioritária", 1 },
            { "Importante", 2 },
            { "Normal", 3 },
            { "Pouco Importante", 4}
        };

        private int ObterValorImportancia(string importancia)
        {
            if (importanciaMap.TryGetValue(importancia, out int valor))
            {
                return valor;
            }
            return int.MaxValue; // Valor alto para importâncias desconhecidas
        }

        private Dictionary<string, int> favoritoMap = new Dictionary<string, int>
        {
            { "★", 1 },
            { "☆", 2 },
        };

        private int ObterValorFavorito(string favorito)
        {
            if (favoritoMap.TryGetValue(favorito, out int valor))
            {
                return valor;
            }
            return int.MaxValue; // Valor alto para importâncias desconhecidas
        }

        public List<Post_It> OrdenarPostIts(List<Post_It> postIts)
        {
            return postIts.OrderBy(p => ObterValorImportancia(ExtrairImportancia(p.data.PeriodicidadeImportancia)))
                          .ThenBy(p => DateTime.Parse(p.data.DataHoraFim))
                          .ThenBy(p => ObterValorFavorito(p.data.Favorito))
                          .ThenBy(p => p.data.Titulo)
                          .ToList();
        }

        public bool GetccWindow(Grid cc)
        {
            if (QualCCWindow != null)
                return QualCCWindow(cc);

            return false;
        }

        // Editar Post-Its

        public View_Ver ver = null;
        public View_Favoritos favoritos = null;
        public Post_It it;

        public void Editar(Post_It postIt, View_Favoritos view)
        {
            if (MudarCC != null)
                MudarCC();

            it = postIt;
            favoritos = view;
        }

        public void Editar(Post_It postIt, View_Ver view)
        {
            if (MudarCC != null)
                MudarCC();

            it = postIt;
            ver = view;
        }

        public void Alterar()
        {
            if (favoritos != null)
            {
                if (EditarPostIt != null)
                    EditarPostItFavoritos(it);
                if (MudarCCFavoritos != null)
                    MudarCCFavoritos(favoritos);
            }
            else if (ver != null)
            {
                if (EditarPostIt != null)
                    EditarPostIt(it);
                if (cancelar != null)
                    cancelar();
            }

            if (AtualizarCores != null)
                AtualizarCores();

            it = null;
            ver = null;
            favoritos = null;
        }
    }

    /*public void Mail()
    {
        
        
    }*/
}
