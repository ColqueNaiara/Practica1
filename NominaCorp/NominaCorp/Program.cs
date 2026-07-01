using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static NominaCorp.nominacorp;

namespace NominaCorp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Empleado> nomina = new List<Empleado>();
            nomina.Add(new Programador("DEV-001", "C#"));
            nomina.Add(new Disenador("UX-042", "Figma"));
            nomina.Add(new Programador("", "JavaScript"));
            nomina.Add(new Disenador("UI-099", "Adobe Illustrator"));

            string reporteJornada = ProcesarJornadaLaboral(nomina);

            Environment.FailFast(reporteJornada);
        }
        static string ProcesarJornadaLaboral(List<Empleado> lista)
        {
            string jornada = "=== REPORTE DE ACTIVIDAD (NOMINACORP) ===\n\n";

            foreach (Empleado emp in lista)
            {
                jornada += emp.Trabajar() + "\n";
            }

            return jornada;
        }
    }
    
}
