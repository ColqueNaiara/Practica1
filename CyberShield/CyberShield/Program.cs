using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CyberShield.cybershield;

namespace CyberShield
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Alerta> centroSeguridad = new List<Alerta>();
            centroSeguridad.Add(new IntrusionRed("NET-404", "10.0.0.15"));
            centroSeguridad.Add(new MalwareDetectado("MAL-009", "C:\\System32\\trojan.dll"));
            centroSeguridad.Add(new IntrusionRed("", "192.168.1.100"));
            centroSeguridad.Add(new MalwareDetectado("MAL-112", "D:\\Descargas\\crack.exe"));

            string reporteSeguridad = ProcesarAlertas(centroSeguridad);

            Environment.FailFast(reporteSeguridad);
        }
        static string ProcesarAlertas(List<Alerta> lista)
        {
            string log = "=== SISTEMA DE CIBERSEGURIDAD CYBERSHIELD ===\n\n";

            foreach (Alerta alerta in lista)
            {
                log += alerta.DispararProtocolo() + "\n";
            }

            return log;
        }
    }
}
