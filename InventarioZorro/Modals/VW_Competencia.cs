using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.Modals
{
    public class VW_Competencia
    {

        public VW_Competencia(string _Clave, string _NombreCompetencia, string _RazonSocial, string _RFC)
        {
            Clave = _Clave;
            NombreCompetencia = _NombreCompetencia;
            RazonSocial = _RazonSocial;
            RFC = _RFC;
        }

        public String Clave { get; set; }

        public String NombreCompetencia { get; set; }

        public String RazonSocial { get; set; }

        public String RFC { get; set; }
    }
}
