using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza
{
    internal class clsAPI
    {
    }

    public class RecepcionCompetencia
    {
        public string NombreCompetencia { get; set; }
        public string RazonSocialCompetencia { get; set; }
        public string Tipo { get; set; }
        public string Formato { get; set; }
        public string Clave { get; set; }
        public string FechaRegistro { get; set; }
        public string Id_UsuarioRegistro { get; set; }
        public string Estatus { get; set; }
        public string RFC { get; set; }
        public string Suc { get; set; }
        public string SucSolicita { get; set; }
        public string strValidacion { get; set; }
    }

    public class RespuestaCompetencia
    {
        public string Estatus { get; set; }
        public string MensajeError { get; set; }
        public string id_Competencia { get; set; }
    }
}
