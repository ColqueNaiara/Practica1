using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalKitchen
{
    public class digitalkitchen
    {
        public class Plato
        {
            private string _nombrePlato;

            public string NombrePlato
            {
                get => _nombrePlato;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _nombrePlato = "Especial del Día";
                    }
                    else
                    {
                        _nombrePlato = value;
                    }
                }
            }
            public Plato(string nombrePlato)
            {
                NombrePlato = nombrePlato;
            }

            public virtual string Preparar()
            {
                return $"El plato {NombrePlato} se está cocinando de forma básica.";
            }
        }
        public class Pizza : Plato
        {
            public string TipoMasa { get; set; }

            public Pizza(string nombrePlato, string tipoMasa) : base(nombrePlato)
            {
                TipoMasa = tipoMasa;
            }

            public override string Preparar()
            {
                return $"[Horneando...] La Pizza {NombrePlato} se está cocinando con masa '{TipoMasa}' a 250°C.";
            }
        }
        public class Ensalada : Plato
        {
            public string TipoAderezo { get; set; }

            public Ensalada(string nombrePlato, string tipoAderezo) : base(nombrePlato)
            {
                TipoAderezo = tipoAderezo;
            }

            public override string Preparar()
            {
                return $"[Emplatando...] La Ensalada {NombrePlato} está lista. Se le agregó aderezo '{TipoAderezo}'.";
            }
        }

    }
}
