using System.Collections.Generic;

namespace Quizz2
{
    public class Pergunta
    {
        public string Tema { get; set; }
        public int Nivel { get; set; }
        public string Texto { get; set; }
        public List<string> Respostas { get; set; } = new List<string>();
        public int IndiceCorreto { get; set; }          // 0-based

        public string RespostaCorreta
        {
            get { return Respostas[IndiceCorreto]; }
        }
    }
}
