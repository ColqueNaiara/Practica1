using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NominaCorp
{
    internal class nominacorp
    {
        public class Empleado
        {
            private string _idEmpleado;

            public string IdEmpleado
            {
                get => _idEmpleado;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _idEmpleado = "ID-GENERICO";
                    }
                    else
                    {
                        _idEmpleado = value;
                    }
                }
            }
            public Empleado(string idEmpleado)
            {
                IdEmpleado = idEmpleado;
            }

            public virtual string Trabajar()
            {
                return $"El empleado con ID {IdEmpleado} está realizando tareas generales.";
            }
        }
        public class Programador : Empleado
        {
            public string LenguajePrincipal { get; set; }

            public Programador(string idEmpleado, string lenguajePrincipal) : base(idEmpleado)
            {
                LenguajePrincipal = lenguajePrincipal;
            }

            public override string Trabajar()
            {
                return $"[Tecleando...] El Programador {IdEmpleado} está escribiendo código en {LenguajePrincipal}.";
            }
        }

        public class Disenador : Empleado
        {
            public string HerramientaFavorita { get; set; } 

            public Disenador(string idEmpleado, string herramientaFavorita) : base(idEmpleado)
            {
                HerramientaFavorita = herramientaFavorita;
            }

            public override string Trabajar()
            {
                return $"[Dibujando...] El Diseñador {IdEmpleado} está creando mockups en {HerramientaFavorita}.";
            }
        }
    }
}
