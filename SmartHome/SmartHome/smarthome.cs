using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHome
{
    internal class smarthome
    {
        public class Dispositivo
        {
            private string _habitacion;

            public string Habitacion
            {
                get => _habitacion;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _habitacion = "Principal";
                    }
                    else
                    {
                        _habitacion = value;
                    }
                }
            }
            public Dispositivo(string habitacion)
            {
                Habitacion = habitacion;
            }

            public virtual string EjecutarFuncion()
            {
                return $"Dispositivo en {Habitacion} realizando una tarea base.";
            }
        }
        public class AspiradoraRobot : Dispositivo
        {
            public double CapacidadTanque { get; set; } 

            public AspiradoraRobot(string habitacion, double capacidadTanque) : base(habitacion)
            {
                CapacidadTanque = capacidadTanque;
            }

            public override string EjecutarFuncion()
            {
                return $" El robot en la {Habitacion} está limpiando el suelo. Tanque: {CapacidadTanque}L.";
            }
        }
        public class LamparaInteligente : Dispositivo
        {
            public string ColorLed { get; set; }

            public LamparaInteligente(string habitacion, string colorLed) : base(habitacion)
            {
                ColorLed = colorLed;
            }

            public override string EjecutarFuncion()
            {
                return $"La lámpara de la {Habitacion} se iluminó en color {ColorLed}.";
            }
        }

    }
}
