using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DigitalKitchen.digitalkitchen;

namespace DigitalKitchen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Plato> comanda = new List<Plato>();

            comanda.Add(new Pizza("Margarita", "A la Piedra"));
            comanda.Add(new Ensalada("César Clásica", "César"));
            comanda.Add(new Pizza("", "Pan Frito"));
            comanda.Add(new Ensalada("Mediterránea", "Oliva y Limón"));

            string ordenesCocina = DespacharCocina(comanda);

            Environment.FailFast(ordenesCocina);
        }

        static string DespacharCocina(List<Plato> lista)
        {
            string ordenes = "=== ORDENES DE COCINA (DIGITALKITCHEN) ===\n\n";

            foreach (Plato p in lista)
            {
                ordenes += p.Preparar() + "\n";
            }

            return ordenes;
        }
    }
}
    
