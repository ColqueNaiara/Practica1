using System;
using System.Collections.Generic;
using System.Diagnostics; 
namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Vehiculo> inventario = new List<Vehiculo>
            {
             new AutoElectrico("Tesla Model 3", 438),
             new Camioneta("Toyota Hilux", true),
             new AutoElectrico("", 500),
             new Camioneta("Ford Ranger", false)        
            };

            string reporteFinal = "=== REPORTE DE ARRANQUES (AUTODRIVE) ===\n";

            foreach (Vehiculo v in inventario)
            {
                reporteFinal += v.Arrancar() + "\n";
            }
            Debug.WriteLine(reporteFinal);
        }
    }
}