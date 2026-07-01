using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class Vehiculo
    {
        private string _marca;

        public string Marca
        {
            get => _marca;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _marca = "Desconocido";
                }
                else
                {
                    _marca = value;
                }
            }
        }

        public Vehiculo(string marca)
        {
            Marca = marca;
        }

        public virtual string Arrancar()
        {
            return $"El vehículo {Marca} ha arrancado de forma genérica.";
        }
    }

    public class AutoElectrico : Vehiculo
    {
        public int Autonomia { get; set; }

        public AutoElectrico(string marca, int autonomia) : base(marca)
        {
            Autonomia = autonomia;
        }

        public override string Arrancar()
        {
            return $"[Silencio total] El auto eléctrico {Marca} encendió sus sistemas. Autonomía disponible: {Autonomia} km.";
        }
    }

    public class Camioneta : Vehiculo
    {
        public bool Traccion4x4 { get; set; }

        public Camioneta(string marca, bool traccion4x4) : base(marca)
        {
            Traccion4x4 = traccion4x4;
        }

        public override string Arrancar()
        {
            string tipoTraccion = Traccion4x4 ? "4x4 activada" : "simple (4x2)";
            return $"[Rugido de motor] La camioneta {Marca} ha arrancado con tracción {tipoTraccion}.";
        }
    }
}
