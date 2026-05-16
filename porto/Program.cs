using porto;
using System;

namespace porto
{
    class Program
    {
        static void Main(string[] args)
        {
            porto porto = new porto();
            porto.RegistraBarcheIniziali();

            Console.WriteLine("Porto di Capo Mare");
            porto.StampaBarche();

            int scelta = -1;
            while (scelta != 0)
            {
                Console.WriteLine("1. Aggiungi barca");
                Console.WriteLine("2. Gestisci partenze");
                Console.WriteLine("3. Stampa barche");
                Console.WriteLine("0. Esci");
                Console.Write("Scelta: ");

                if (!int.TryParse(Console.ReadLine(), out scelta))
                {
                    Console.WriteLine("Inserire un numero valido.");
                    continue;
                }

                switch (scelta)
                {
                    case 1:
                        Console.Write("Nome barca: ");
                        string nome = Console.ReadLine().Trim();
                        Console.Write("Nome capitano: ");
                        string capitano = Console.ReadLine().Trim();
                        Console.Write("Numero equipaggio: ");
                        int equipaggio;
                        if (!int.TryParse(Console.ReadLine(), out equipaggio) || equipaggio <= 0)
                        {
                            Console.WriteLine("Equipaggio non valido.");
                            break;
                        }
                        Console.Write("Carico (1-10): ");
                        int carico;
                        if (!int.TryParse(Console.ReadLine(), out carico) || carico < 1 || carico > 10)
                        {
                            Console.WriteLine("Carico non valido: inserire un valore da 1 a 10.");
                            break;
                        }
                        porto.AggiungiBarca(nome, capitano, equipaggio, carico);
                        break;

                    case 2:
                        Console.Write("Inserisci numero di carico da far partire (1-10): ");
                        int numero;
                        if (!int.TryParse(Console.ReadLine(), out numero) || numero < 1 || numero > 10)
                        {
                            Console.WriteLine("Numero non valido: inserire un valore da 1 a 10.");
                            break;
                        }
                        porto.GestisciPartenze(numero);
                        Console.WriteLine($"Barche rimaste: {porto.GetNumeroBarche()}");
                        Console.WriteLine($"Partenze totali: {porto.GetPartenzeTotali()}");
                        break;

                    case 3:
                        porto.StampaBarche();
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Scelta non valida.");
                        break;
                }
            }

            Console.WriteLine($"Barche rimaste nel porto: {porto.GetNumeroBarche()}");
            Console.WriteLine($"Totale barche partite: {porto.GetPartenzeTotali()}");
            Console.ReadLine();
        }
    }
}