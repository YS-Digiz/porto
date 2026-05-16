using System;
using System.Collections.Generic;
using System.Text;

namespace porto
{
    public class porto
    {
        public Dictionary<int, barca> barche;
        public int partenzeTotali;
        public int idCorrente;
        public Random rnd;

        public porto()
        {
            barche = new Dictionary<int, barca>();
            partenzeTotali = 0;
            idCorrente = 1;
            rnd = new Random();
        }

        public void RegistraBarcheIniziali()
        {
            for (int i = 0; i < 5; i++)
            {
                string nome = $"Barca{idCorrente}";
                string capitano = $"Capitano{idCorrente}";
                int equipaggio = rnd.Next(2, 20);
                int carico = rnd.Next(1, 11);
                barche.Add(idCorrente, new barca(nome, capitano, equipaggio, carico));
                idCorrente++;
            }
        }

        public void AggiungiBarca(string nome, string capitano, int equipaggio, int carico)
        {
            barche.Add(idCorrente, new barca(nome, capitano, equipaggio, carico));
            Console.WriteLine($"Barca \"{nome}\" aggiunta con ID {idCorrente}.");
            idCorrente++;
        }

        public int GetNumeroBarche() { return barche.Count; }
        public int GetPartenzeTotali() { return partenzeTotali; }

        public void StampaBarche()
        {
            Console.WriteLine("\nBARCHE NEL PORTO");
            if (barche.Count == 0)
            {
                Console.WriteLine("Nessuna barca presente.");
                return;
            }
            foreach (var b in barche)
                Console.WriteLine($"ID: {b.Key} | {b.Value.ToStringBarca()}");
        }

        public void GestisciPartenze(int carico)
        {
            List<int> daRimuovere = new List<int>();

            foreach (var b in barche)
                if (b.Value.Carico == carico)
                    daRimuovere.Add(b.Key);

            int partenze = daRimuovere.Count;

            if (partenze == 0)
            {
                Console.WriteLine("Nessuna barca con questo carico.");
                return;
            }

            for (int i = 0; i < daRimuovere.Count; i++)
            {
                int id = daRimuovere[i];
                Console.WriteLine($"Barca ID {id} nome \"{barche[id].Nome}\" con carico {carico} è partita");
                barche.Remove(id);
            }

            partenzeTotali += partenze;

            if (partenze > 5)
                Console.WriteLine("Il porto si sta svuotando rapidamente! Più di 5 barche sono partite in un solo turno!");
        }
    }
}