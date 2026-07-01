using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SmartHome.smarthome;

namespace SmartHome
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dispositivo> hogar = new List<Dispositivo>();
            hogar.Add(new AspiradoraRobot("Sala", 0.6));
            hogar.Add(new LamparaInteligente("Habitacion Gamer", "Morado"));
            hogar.Add(new LamparaInteligente("", "Rojo")); 
            hogar.Add(new AspiradoraRobot("Cocina", 0.4));

            string reporteDispositivos = ControlarHogar(hogar);

            Environment.FailFast(reporteDispositivos);
        }

        static string ControlarHogar(List<Dispositivo> lista)
        {
            string estado = "=== SISTEMA SMARTHOME ACTIVO ===\n\n";

            foreach (Dispositivo disp in lista)
            {
                estado += disp.EjecutarFuncion() + "\n";
            }

            return estado;
        }
    }
}
    

