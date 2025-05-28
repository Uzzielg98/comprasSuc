using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.Modals
{
    public class VW_CompraHdr
    {
        public string ID { get; set; }
        public string Sucursal { get; set; }
        public string Proveedor_cve { get; set; }
        public string Proveedor_des { get; set; }
        public string Suc_competencia { get; set; }
        public string Forma_pago { get; set; }
        public string Fecha { get; set; }
        public string Usuario { get; set; }
        public string NombreArchivo { get; set; }
        public string NoComprobante { get; set; }
        public string Estatus { get; set; }
        public string Orden { get; set; }
        public string Consec_orig { get; set; }

        public decimal Total_Compra { get; set; }

    }
}
