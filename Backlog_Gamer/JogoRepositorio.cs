using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Backlog_Gamer
{
    public class JogoRepositorio
    {
        private readonly string caminho = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BacklogGamer", "jogos.json");

        public List<Jogo> Carregar()
        {
            if (!File.Exists(caminho)) return new List<Jogo>();
            try
            {
                var lista = JsonConvert.DeserializeObject<List<Jogo>>(File.ReadAllText(caminho));
                return lista ?? new List<Jogo>();
            }
            catch (JsonException)
            {
                // Guarda o arquivo ruim antes que o próximo
                // Salvar o sobrescreva.
                GuardarCopiaDoArquivoCorrompido();
                MessageBox.Show("O arquivo de jogos está corrompido. Uma cópia dele foi guardada na pasta BacklogGamer.");
                return new List<Jogo>();
            }
        }

        /// <summary>Devolve true se salvou; false se deu erro
        /// (o aviso já foi mostrado).</summary>
        public bool Salvar(List<Jogo> lista)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(caminho));
                string json = JsonConvert.SerializeObject(
                    lista, Formatting.Indented, new StringEnumConverter());

                //  escreve num arquivo temporário:
                //  se algo falhar aqui, o original fica intacto
                string temporario = caminho + ".tmp";
                File.WriteAllText(temporario, json);

                //  troca o original pelo novo e guarda o anterior como jogos.json.bak
                if (File.Exists(caminho))
                    File.Replace(temporario, caminho, caminho + ".bak");
                else
                    File.Move(temporario, caminho);

                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Não foi possível salvar os jogos:\n" + ex.Message);
                return false;
            }
        }

        private void GuardarCopiaDoArquivoCorrompido()
        {
            try
            {
                string copia = caminho + ".corrompido-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                File.Copy(caminho, copia, true);
            }
            catch (IOException) { }
        }
    }
}