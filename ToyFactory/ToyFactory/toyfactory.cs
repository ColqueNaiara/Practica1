using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToyFactory
{
    internal class toyfactory
    {
        public class Juguete
        {
            private string _numeroSerie;

            public string NumeroSerie
            {
                get => _numeroSerie;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _numeroSerie = "SERIE-GENERICA";
                    }
                    else
                    {
                        _numeroSerie = value;
                    }
                }
            }

            public Juguete(string numeroSerie)
            {
                NumeroSerie = numeroSerie;
            }

            public virtual string ProbarJuguete()
            {
                return $"Juguete N° Serie {NumeroSerie}: Realizando pruebas básicas de resistencia.";
            }
        }
        public class Muneca : Juguete
        {
            public string MaterialCabello { get; set; }

            public Muneca(string numeroSerie, string materialCabello) : base(numeroSerie)
            {
                MaterialCabello = materialCabello;
            }

            public override string ProbarJuguete()
            {
                return $"[Control de Peinado] Muñeca N° Serie {NumeroSerie}: Verificando resistencia del cabello de {MaterialCabello}. ¡Aprobado!";
            }
        }
        public class AutoControl : Juguete
        {
            public string Frecuencia { get; set; } 

            public AutoControl(string numeroSerie, string frecuencia) : base(numeroSerie)
            {
                Frecuencia = frecuencia;
            }

            public override string ProbarJuguete()
            {
                return $"[Prueba de Señal] Auto N° Serie {NumeroSerie}: Testeo de motor y dirección en la frecuencia {Frecuencia}. ¡Listo para empacar!";
            }
        }
    }
}
