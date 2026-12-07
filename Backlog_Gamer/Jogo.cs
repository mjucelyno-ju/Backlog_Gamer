using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backlog_Gamer
{
    public enum Plataforma { PC, PlayStation, Xbox, Switch, Mobile }
    public enum Genero { Acao, Aventura, RPG, FPS, Estrategia, Esporte, Outro }

    public class Jogo
    {
        public const int TituloMaximo = 100;

        public int Codigo { get; set; }
        public string Titulo { get; set; }
        public Plataforma Plataforma { get; set; }
        public Genero Genero { get; set; }
        public decimal Nota { get; set; }
        public bool Zerado { get; set; }
        public DateTime DataAquisicao { get; set; }
        public int HorasJogadas { get; set; }

        /// <summary>Devolve a mensagem do primeiro problema encontrado, 
        /// ou null se está tudo certo.</summary>
        public string Validar()
        {
            if (Codigo <= 0)
                return "O código deve ser maior que 0.";
            if (string.IsNullOrWhiteSpace(Titulo))
                return "Informe o título do jogo.";
            if (Titulo.Trim().Length > TituloMaximo)
                return "O título pode ter no máximo " + TituloMaximo + " caracteres.";
            if (Nota < 0 || Nota > 10)
                return "A nota deve estar entre 0 e 10.";
            if (HorasJogadas < 0)
                return "As horas jogadas não podem ser negativas.";
            if (DataAquisicao.Date > DateTime.Today)
                return "A data de aquisição não pode ser no futuro.";
            return null;
        }
    }
}
