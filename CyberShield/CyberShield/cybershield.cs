using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberShield
{
    internal class cybershield
    {
        public class Alerta
        {
            private string _codigo;

            public string Codigo
            {
                get => _codigo;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _codigo = "ALERT-GENERICA";
                    }
                    else
                    {
                        _codigo = value;
                    }
                }
            }

            public Alerta(string codigo)
            {
                Codigo = codigo;
            }

            public virtual string DispararProtocolo()
            {
                return $"Alerta {Codigo}: Iniciando protocolo de revisión estándar.";
            }
        }
        public class IntrusionRed : Alerta
        {
            public string IpOrigen { get; set; }

            public IntrusionRed(string codigo, string ipOrigen) : base(codigo)
            {
                IpOrigen = ipOrigen;
            }

            public override string DispararProtocolo()
            {
                return $"[BLOQUEANDO IP] Alerta {Codigo}: Intrusión detectada desde la IP {IpOrigen}. Se ha denegado el acceso al firewall.";
            }
        }

        public class MalwareDetectado : Alerta
        {
            public string RutaArchivo { get; set; }

            public MalwareDetectado(string codigo, string rutaArchivo) : base(codigo)
            {
                RutaArchivo = rutaArchivo;
            }

            public override string DispararProtocolo()
            {
                return $"[CUARENTENA] Alerta {Codigo}: Malware detectado en '{RutaArchivo}'. El archivo ha sido aislado y eliminado.";
            }
        }
    }
}

