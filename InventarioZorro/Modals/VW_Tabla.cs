using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.Modals
{
    public class VW_Tabla
    {
        public VW_Tabla()
        {
        }

        public VW_Tabla(string codigo,string clave, string descripcion, string empaque, string tipoCompra, decimal comprado, decimal precioUniSin, decimal ieps, decimal iva, decimal precioUniCon, decimal total)
        {
            Codigo = codigo;
            Clave = clave;
            Descripcion = descripcion;
            Empaque = empaque;
            TipoCompra = tipoCompra;
            Comprado = comprado;
            PrecioUniSin = precioUniSin;
            Ieps = ieps;
            Iva = iva;
            PrecioUniCon = precioUniCon;
            Total = total;
        }

        public string Codigo { get; set; }
        public string Clave { get; set; }
        public string Descripcion { get; set; }
        public string Empaque { get; set; }
        public string TipoCompra { get; set; }
        public decimal Comprado { get; set; }
        public decimal PrecioUniSin { get; set; }
        public decimal Ieps { get; set; }
        public decimal Iva { get; set; }
        public decimal PrecioUniCon { get; set; }
        public decimal Total { get; set; }
        public string TipoImpuesto { get; set; }
        public decimal p_des_pro_adi0 { get; set; }
        public decimal p_des_pro_adi1 { get; set; }
        public decimal p_des_pro_adi2 { get; set; }
        public decimal p_des_pro_adi3 { get; set; }

    }
}
