using System;
using System.Collections.Generic;
using System.Diagnostics;
using static OrquestaVisual.Orquesta;

namespace OrquestaVisual
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Instrumento> orquesta = new List<Instrumento>();

            orquesta.Add(new Guitarra("Fender Stratocaster", 6));
            orquesta.Add(new Piano("Yamaha Grand", 88));
            orquesta.Add(new Guitarra("", 12));
            orquesta.Add(new Piano("Casio Keyboard", 61));
            string conciertoFinal = EjecutarSinfonia(orquesta);
            Debug.WriteLine(conciertoFinal);

            Environment.FailFast(conciertoFinal);
        }
        static string EjecutarSinfonia(List<Instrumento> lista)
        {
            string melodia = "=== SIMULADOR DE ORQUESTA VIRTUAL ===\n\n";

            foreach (Instrumento inst in lista)
            {
                melodia += inst.TocarNota() + "\n";
            }
            return melodia;
        }
    }
}   

