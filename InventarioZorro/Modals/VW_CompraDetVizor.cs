using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.Modals
{
    public class VW_CompraDetVizor
    {
        public string ID { get; set; }
        public string Sucursal { get; set; }
        public string Codigo { get; set; }
        public string Art_cve { get; set; }
        public string Art_des { get; set; }
        public string Empaque { get; set; }
        public string TipoCompra { get; set; }
        public string Comprado { get; set; }
        public decimal PrecioUniSin { get; set; }
        public decimal Ieps { get; set; }
        public decimal Iva { get; set; }
        public decimal PrecioUniCon { get; set; }
        public decimal Total { get; set; }
        public string Estatus { get; set; }
    }
}
