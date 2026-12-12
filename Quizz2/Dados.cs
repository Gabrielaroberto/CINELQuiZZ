using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Quizz2
{
    public class Highscore
    {
        public string Nome { get; set; }
        public string Tema { get; set; }
        public int Certas { get; set; }
        public int Segundos { get; set; }
        public DateTime Data { get; set; }
    }

    // Perguntas XML
    public static class PerguntasRepositorio
    {
        public static List<Pergunta> Carregar(string caminho)
        {
            List<Pergunta> lista = new List<Pergunta>();
            XDocument doc = XDocument.Load(caminho);

            foreach (XElement p in doc.Root.Elements("pergunta"))
            {
                Pergunta pergunta = new Pergunta();
                pergunta.Tema = (string)p.Attribute("tema");
                pergunta.Nivel = (int)p.Attribute("nivel");
                pergunta.Texto = (string)p.Element("texto");
                pergunta.IndiceCorreto = (int)p.Attribute("correta") - 1;   // no XML é 1-based
                pergunta.Respostas = p.Elements("resposta").Select(r => r.Value).ToList();

                // validação: 2 a 4 respostas e índice válido
                if (pergunta.Respostas.Count < 2 || pergunta.Respostas.Count > 4) continue;
                if (pergunta.IndiceCorreto < 0 || pergunta.IndiceCorreto >= pergunta.Respostas.Count) continue;

                lista.Add(pergunta);
            }
            return lista;
        }
    }

    // Highscores XML
    public class HighscoreRepositorio
    {
        private readonly string _caminho;
        private static readonly XmlSerializer _ser = new XmlSerializer(typeof(List<Highscore>));

        public HighscoreRepositorio(string caminho)
        {
            _caminho = caminho;
        }

        public List<Highscore> Carregar()
        {
            if (!File.Exists(_caminho)) return new List<Highscore>();
            try
            {
                using (FileStream fs = File.OpenRead(_caminho))
                {
                    return (List<Highscore>)_ser.Deserialize(fs);
                }
            }
            catch
            {
                return new List<Highscore>();   // ficheiro corrompido, recomeça
            }
        }

        public void Adicionar(Highscore h)
        {
            List<Highscore> lista = Carregar();
            lista.Add(h);
            lista = Ordenar(lista).Take(100).ToList();
            using (FileStream fs = File.Create(_caminho))
            {
                _ser.Serialize(fs, lista);
            }
        }

        // mais respostas certas primeiro; em caso de empate, menor tempo
        public static IEnumerable<Highscore> Ordenar(IEnumerable<Highscore> lista)
        {
            return lista.OrderByDescending(h => h.Certas).ThenBy(h => h.Segundos);
        }
    }
}
