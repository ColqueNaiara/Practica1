using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ToyFactory.toyfactory;

namespace ToyFactory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Juguete> lineaProduccion = new List<Juguete>();

            lineaProduccion.Add(new Muneca("TOY-982", "Nylon Premium"));
            lineaProduccion.Add(new AutoControl("RC-001", "2.4 GHz"));
            lineaProduccion.Add(new Muneca("", "Sintético Económico")); 
            lineaProduccion.Add(new AutoControl("RC-042", "433 MHz"));

            string reporteFabrica = ProcesarControlCalidad(lineaProduccion);

            Environment.FailFast(reporteFabrica);
        }
        static string ProcesarControlCalidad(List<Juguete> lista)
        {
            string log = "=== SISTEMA DE REVISIÓN TOYFACTORY ===\n\n";

            foreach (Juguete juguete in lista)
            {
                log += juguete.ProbarJuguete() + "\n";
            }

            return log;
        }
    }
}
