using System;
using System.Collections.Generic;
using System.Text;

namespace porto
{
    public class barca
    {
        public string Nome { get; set; }
        public string Capitano { get; set; }
        public int Equipaggio { get; set; }
        public int Carico { get; set; }

        public barca (string nome, string capitano, int equipaggio, int carico)
        {
            this.Nome = nome;
            this.Capitano = capitano;
            this.Equipaggio = equipaggio;
            this.Carico = carico;
        }

        public string ToStringBarca()
        {
            return $"Nome: {Nome} | Capitano: {Capitano} | Equipaggio: {Equipaggio} | Carico: {Carico}";
        }
    }
}
