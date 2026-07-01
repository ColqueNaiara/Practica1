using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrquestaVisual
{
    internal class Orquesta
    {
        public class Instrumento
        {
            private string _modelo;

            public string Modelo
            {
                get { return _modelo; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modelo = "Estándar";
                    }
                    else
                    {
                        _modelo = value;
                    }
                }
            }
            public Instrumento(string modelo)
            {
                Modelo = modelo;
            }
            public virtual string TocarNota()
            {
                return $"El instrumento modelo {Modelo} emite un sonido base.";
            }
        }
        public class Guitarra : Instrumento
        {
            public int NumeroCuerdas { get; set; }

            public Guitarra(string modelo, int numeroCuerdas) : base(modelo)
            {
                NumeroCuerdas = numeroCuerdas;
            }

            public override string TocarNota()
            {
                return $"[Pluck!] La guitarra {Modelo} de {NumeroCuerdas} cuerdas hace vibrar un acorde brillante.";
            }
        }
        public class Piano : Instrumento
        {
            public int NumeroTeclas { get; set; }

            public Piano(string modelo, int numeroTeclas) : base(modelo)
            {
                NumeroTeclas = numeroTeclas;
            }

            public override string TocarNota()
            {
                return $"[¡Do Mayor!] El piano {Modelo} percute sus {NumeroTeclas} teclas con un sonido profundo.";
            }
        }

    }
}
